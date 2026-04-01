
using api.data.Entities;
using Microsoft.AspNetCore.Identity;

namespace api.data
{
    public class SeedData
    {
        private const string DefaultPassword = "Pa$$w0rd";
        public static async Task SaveSeedData(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager, ApplicationContext context)
        {
            Console.WriteLine("Starting data seeding process...");

            // Seed roles
            await SeedRoles(roleManager);

            // // Seed groups
            // var groups = await SeedGroups(context);

            // // Seed users
            await SeedUsers(userManager);

            Console.WriteLine("Data seeding completed.");
        }
        private static async Task SeedRoles(RoleManager<AppRole> roleManager)
        {
            var roles = Enum.GetNames<UserRole>();

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new AppRole { Name = roleName });
                    Console.WriteLine($"Created role: {roleName}");
                }
            }
        }

        private static async Task SeedUsers(UserManager<AppUser> userManager)
        {

            if (userManager.Users.Any())
            {
                Console.WriteLine("Users already exist. Skipping seed.");
                return;

            }
            
            foreach (UserRole role in Enum.GetValues(typeof(UserRole)))
            {
                var roleName = role.ToString().ToLower();
                var email = $"{roleName}@{roleName}.com";

                // 🔎 Check if user already exists
                var existingUser = await userManager.FindByEmailAsync(email);
                if (existingUser != null)
                {
                    Console.WriteLine($"{roleName} already exists.");
                    continue;
                }

                var user = new AppUser
                {
                    UserName = roleName,
                    Email = email,
                    EmailConfirmed = true,
                    PhoneNumber = "1234567890",
                    PhoneNumberConfirmed = true,
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                var result = await userManager.CreateAsync(user, DefaultPassword);

                if (!result.Succeeded)
                {
                    throw new Exception($"Failed to create {roleName} user.");
                }

                await userManager.AddToRoleAsync(user, role.ToString());

                Console.WriteLine($"Created {roleName} user.");
            }
        }
    }

}