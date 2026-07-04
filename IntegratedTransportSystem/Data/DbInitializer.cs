using IntegratedTransportSystem.Models.Entities;
using IntegratedTransportSystem.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace IntegratedTransportSystem.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            IServiceProvider serviceProvider)
        {
            var roleManager =
                serviceProvider
                .GetRequiredService<
                    RoleManager<IdentityRole>>();

            var userManager =
                serviceProvider
                .GetRequiredService<
                    UserManager<ApplicationUser>>();

            //-------------------------------------------------
            // CREATE ROLES
            //-------------------------------------------------

            foreach (var roleName in Enum.GetNames<UserRole>())
            {
                var roleExists =
                    await roleManager
                        .RoleExistsAsync(roleName);

                if (!roleExists)
                {
                    await roleManager
                        .CreateAsync(
                            new IdentityRole(roleName));
                }
            }

            //-------------------------------------------------
            // CREATE DEFAULT ADMIN
            //-------------------------------------------------

            const string adminEmail =
                "admin@iptms.com";

            const string adminPassword =
                "Admin@123";

            var admin =
                await userManager
                    .FindByEmailAsync(adminEmail);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName =
                        "System Administrator",
                    EmailConfirmed = true,
                    IsActive = true,
                    CreatedAt =
                        DateTime.UtcNow
                };

                var result =
                    await userManager
                        .CreateAsync(
                            admin,
                            adminPassword);

                if (result.Succeeded)
                {
                    await userManager
                        .AddToRoleAsync(
                            admin,
                            UserRole.Admin
                                .ToString());
                }
            }
        }
    }
}