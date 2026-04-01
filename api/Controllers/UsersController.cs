using api.data.Entities;
using api.data.Repositories;
using api.DTOs.request;
using api.DTOs.response;
using api.Extensions;
using api.Helper;
using api.services.EmailService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Authorize]
    public class UsersController(
        IRepositoryWrapper repo,
        IEmailService emailService,
        IConfiguration config) : BaseApiController
    {
        private readonly UserManager<AppUser> _userManager = repo.UserManager;
        private readonly IEmailService _emailService = emailService;
        private readonly IConfiguration _config = config;

        // ── Roles permitted for each caller role ──────────────────────────────
        private static readonly string[] AdminAllowedRoles = ["Admin", "CompanyAdmin", "Formateur", "Condidat"];
        private static readonly string[] LimitedAllowedRoles = ["Formateur", "Condidat"];

        // GET /api/users
        [HttpGet]
        [Authorize(Roles = "Admin,CompanyAdmin,Formateur")]
        public async Task<ActionResult<IReadOnlyList<UserDto>>> GetUsers(
            [FromQuery] UserSearchParams p)
        {
            var query = _userManager.Users.AsQueryable();

            if (p.IncludeCompany)
                query = query.Include(u => u.Company);

            if (User.IsInRole("CompanyAdmin") || User.IsInRole("Formateur"))
            {
                var userId = User.GetUserId();
                var currentUser = await _userManager.FindByIdAsync(userId.ToString());
                if (currentUser != null && currentUser.CompanyId.HasValue)
                    query = query.Where(u => u.CompanyId == currentUser.CompanyId);
                else
                    return Ok(new List<UserDto>());
            }

            if (!string.IsNullOrWhiteSpace(p.Role))
            {
                var usersInRole = await _userManager.GetUsersInRoleAsync(p.Role);
                var ids = usersInRole.Select(u => u.Id).ToHashSet();
                query = query.Where(u => ids.Contains(u.Id));
            }

            if (!string.IsNullOrWhiteSpace(p.Search))
            {
                var term = $"%{p.Search.Trim().ToLower()}%";
                query = query.Where(u =>
                    (u.UserName != null && EF.Functions.ILike(u.UserName, term)) ||
                    (u.Email != null && EF.Functions.ILike(u.Email, term)));
            }

            query = p.OrderBy switch
            {
                "email" => query.OrderBy(u => u.Email),
                "email_desc" => query.OrderByDescending(u => u.Email),
                "username_desc" => query.OrderByDescending(u => u.UserName),
                _ => query.OrderBy(u => u.UserName),
            };

            var result = await PaginationHelper.CreateAsync(query, p.PageNumber, p.PageSize);

            var dtos = new List<UserDto>(result.Items.Count);
            foreach (var user in result.Items)
            {
                var roles = await _userManager.GetRolesAsync(user);
                dtos.Add(ToDto(user, roles.FirstOrDefault() ?? string.Empty));
            }

            AddPaginationHeaders(result.Metadata);
            return Ok(dtos);
        }

        // POST /api/users/invite
        [HttpPost("invite")]
        [Authorize(Roles = "Admin,CompanyAdmin,Formateur")]
        public async Task<IActionResult> InviteUser([FromBody] InviteUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // ── Resolve caller ────────────────────────────────────────────────
            var callerUserId = User.GetUserId();
            var callerUser = await _userManager.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == callerUserId);

            var callerRole = User.IsInRole("Admin") ? "Admin"
                           : User.IsInRole("CompanyAdmin") ? "CompanyAdmin"
                           : "Formateur";

            // ── Validate assigned role ────────────────────────────────────────
            var allowedRoles = callerRole == "Admin" ? AdminAllowedRoles : LimitedAllowedRoles;
            if (!allowedRoles.Contains(dto.Role))
                return BadRequest($"You are not allowed to assign the '{dto.Role}' role.");

            // ── Resolve company ───────────────────────────────────────────────
            int? companyId = callerRole == "Admin"
                ? dto.CompanyId
                : callerUser?.CompanyId;

            // ── Uniqueness checks ─────────────────────────────────────────────
            if (await _userManager.FindByEmailAsync(dto.Email) != null)
                return BadRequest("An account with this email already exists.");
            if (await _userManager.FindByNameAsync(dto.UserName) != null)
                return BadRequest("An account with this username already exists.");

            // ── Create user ───────────────────────────────────────────────────
            var tempPassword = GenerateSecurePassword();
            var appUser = new AppUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                CompanyId = companyId,
            };

            var createResult = await _userManager.CreateAsync(appUser, tempPassword);
            if (!createResult.Succeeded)
                return BadRequest(createResult.Errors.Select(e => e.Description));

            await _userManager.AddToRoleAsync(appUser, dto.Role);

            // ── Send welcome email ────────────────────────────────────────────
            var frontendUrl = _config["AppSettings:FrontendUrl"] ?? "http://localhost:5173";
            var companyName = callerUser?.Company?.Name ?? "the platform";

            try
            {
                await _emailService.SendWithTemplate(new SendTemplatedEmailRequest
                {
                    ToEmail = dto.Email,
                    Subject = "Welcome to CandidatApp — Your account is ready",
                    TemplatePath = "templates/WelcomeEmail.html",
                    Variables = new Dictionary<string, string>
                    {
                        { "firstname",   dto.UserName },
                        { "email",       dto.Email },
                        { "username",    dto.UserName },
                        { "password",    tempPassword },
                        { "role",        dto.Role },
                        { "companyName", companyName },
                        { "setupUrl",    $"{frontendUrl}/login" },
                        { "supportUrl",  $"{frontendUrl}/support" },
                    }
                });
            }
            catch
            {
                // Email failure is non-fatal — user is created, log and continue
            }

            // ── Return ────────────────────────────────────────────────────────
            var createdUser = await _userManager.Users
                .Include(u => u.Company)
                .FirstOrDefaultAsync(u => u.Id == appUser.Id);

            var assignedRoles = await _userManager.GetRolesAsync(appUser);
            return Ok(ToDto(createdUser ?? appUser, assignedRoles.FirstOrDefault() ?? dto.Role));
        }

        // PATCH /api/users/me/profile
        [HttpPatch("me/profile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return NotFound();

            // Username uniqueness (exclude self)
            var existingName = await _userManager.FindByNameAsync(dto.UserName);
            if (existingName != null && existingName.Id != userId)
                return BadRequest("Username is already taken.");

            // Email uniqueness (exclude self)
            var existingEmail = await _userManager.FindByEmailAsync(dto.Email);
            if (existingEmail != null && existingEmail.Id != userId)
                return BadRequest("Email is already in use.");

            user.UserName = dto.UserName;
            user.Email = dto.Email;
            user.NormalizedUserName = _userManager.NormalizeName(dto.UserName);
            user.NormalizedEmail = _userManager.NormalizeEmail(dto.Email);

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(ToDto(user, roles.FirstOrDefault() ?? string.Empty));
        }

        // PATCH /api/users/me/avatar
        [HttpPatch("me/avatar")]
        public async Task<IActionResult> UpdateMyAvatar([FromBody] UpdateAvatarDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return NotFound();

            user.ImageUrl = dto.ImageUrl;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description));

            return Ok(new { imageUrl = user.ImageUrl });
        }

        // PATCH /api/users/me/password
        [HttpPatch("me/password")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangePasswordDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
                return BadRequest(result.Errors.Select(e => e.Description).FirstOrDefault()
                                  ?? "Password change failed.");

            return Ok(new { message = "Password updated successfully." });
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        private static UserDto ToDto(AppUser u, string role) => new()
        {
            Id = u.Id,
            UserName = u.UserName ?? string.Empty,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber,
            ImageUrl = u.ImageUrl,
            Role = role,
            IsActive = !u.LockoutEnd.HasValue || u.LockoutEnd <= DateTimeOffset.UtcNow,
            CompanyId = u.CompanyId,
            CompanyName = u.Company?.Name,
            CompanyLogo = u.Company?.Logo,
        };

        private static string GenerateSecurePassword()
        {
            const string lower = "abcdefghijkmnpqrstuvwxyz";
            const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
            const string digits = "23456789";
            const string special = "!@#$";
            const string all = lower + upper + digits + special;

            Span<byte> bytes = stackalloc byte[16];
            System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);

            var chars = new char[12];
            chars[0] = lower[bytes[0] % lower.Length];
            chars[1] = upper[bytes[1] % upper.Length];
            chars[2] = digits[bytes[2] % digits.Length];
            chars[3] = special[bytes[3] % special.Length];
            for (int i = 4; i < 12; i++)
                chars[i] = all[bytes[i] % all.Length];

            // Fisher-Yates shuffle
            System.Security.Cryptography.RandomNumberGenerator.Fill(bytes);
            for (int i = 11; i > 0; i--)
            {
                int j = bytes[i] % (i + 1);
                (chars[i], chars[j]) = (chars[j], chars[i]);
            }

            return new string(chars);
        }
    }
}
