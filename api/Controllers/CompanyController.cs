using api.data.Entities;
using api.data.Repositories;
using api.DTOs.request;
using api.DTOs.response;
using api.Extensions;
using api.Helper;
using api.services.CloudinaryService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    public class CompanyController(
        IRepositoryWrapper repositoryWrapper,
        UserManager<AppUser> userManager,
        ICloudService cloudService) : BaseApiController
    {
        private readonly IRepositoryWrapper _repositoryWrapper = repositoryWrapper;
        private readonly UserManager<AppUser> _userManager = userManager;
        private readonly ICloudService _cloudService = cloudService;

        private static CompanyDto ToDto(Company c) => new()
        {
            Id          = c.Id,
            Name        = c.Name,
            Logo        = c.Logo,
            Description = c.Description,
            Address     = c.Address,
            Email       = c.Email,
            Phone       = c.Phone,
            Website     = c.Website,
            IsActive    = c.IsActive,
            CreatedAt   = c.CreatedAt,
            UpdatedAt   = c.UpdatedAt,
        };

        // GET /api/company
        [HttpGet]
        [Authorize(Roles = "Admin,CompanyAdmin")]
        public async Task<ActionResult<IReadOnlyList<CompanyDto>>> GetCompanies(
            [FromQuery] CompanySearchParams searchParams)
        {
            var result = await _repositoryWrapper.Company.GetCompaniesAsync(searchParams);
            AddPaginationHeaders(result.Metadata);
            return Ok(result.Items.Select(ToDto).ToList());
        }

        // GET /api/company/{id}
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,CompanyAdmin")]
        public async Task<IActionResult> GetCompany(int id)
        {
            var company = await _repositoryWrapper.Company.Get(id);
            if (company == null) return NotFound("Company not found");
            return Ok(ToDto(company));
        }

        // POST /api/company
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCompany([FromBody] CreateCompanyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var company = new Company
            {
                Name        = dto.Name,
                Description = dto.Description,
                Email       = dto.Email,
                Phone       = dto.Phone,
                Website     = dto.Website,
                Address     = dto.Address,
                Logo        = dto.Logo,
                CreatedAt   = DateTime.UtcNow,
            };

            await _repositoryWrapper.Company.Create(company);
            return Ok(ToDto(company));
        }

        // PUT /api/company/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "CompanyAdmin,Admin")]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] UpdateCompanyDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingCompany = await _repositoryWrapper.Company.Get(id);
            if (existingCompany == null)
                return NotFound("Company not found");

            if (User.IsInRole("CompanyAdmin"))
            {
                var userId = User.GetUserId();
                var appUser = await _userManager.FindByIdAsync(userId.ToString());
                if (appUser == null || appUser.CompanyId != id)
                    return Forbid("You can only edit your own company.");
            }

            existingCompany.Name        = dto.Name;
            existingCompany.Description = dto.Description;
            existingCompany.Email       = dto.Email;
            existingCompany.Phone       = dto.Phone;
            existingCompany.Website     = dto.Website;
            existingCompany.Address     = dto.Address;
            existingCompany.Logo        = dto.Logo;
            existingCompany.UpdatedAt   = DateTime.UtcNow;

            await _repositoryWrapper.Company.Update(existingCompany);
            return Ok(ToDto(existingCompany));
        }

        // PATCH /api/company/{id}/logo  — upload a new logo file for this company
        [HttpPatch("{id}/logo")]
        [Authorize(Roles = "Admin,CompanyAdmin")]
        public async Task<IActionResult> UpdateLogo(int id, IFormFile logo)
        {
            if (logo == null || logo.Length == 0)
                return BadRequest("No logo file provided.");

            if (!logo.ContentType.StartsWith("image/"))
                return BadRequest("Only image files are accepted.");

            if (logo.Length > 5 * 1024 * 1024)
                return BadRequest("File size must be under 5 MB.");

            var company = await _repositoryWrapper.Company.Get(id);
            if (company == null)
                return NotFound("Company not found");

            if (User.IsInRole("CompanyAdmin"))
            {
                var userId = User.GetUserId();
                var appUser = await _userManager.FindByIdAsync(userId.ToString());
                if (appUser == null || appUser.CompanyId != id)
                    return Forbid("You can only edit your own company.");
            }

            await using var stream = logo.OpenReadStream();
            var logoUrl = await _cloudService.UploadFileAsync(stream, logo.FileName, "candidatapp/logos");

            company.Logo      = logoUrl;
            company.UpdatedAt = DateTime.UtcNow;
            await _repositoryWrapper.Company.Update(company);

            return Ok(new { logoUrl });
        }

        // DELETE /api/company/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            var company = await _repositoryWrapper.Company.Get(id);
            if (company == null)
                return NotFound("Company not found");

            await _repositoryWrapper.Company.Delete(id);
            return NoContent();
        }
    }
}
