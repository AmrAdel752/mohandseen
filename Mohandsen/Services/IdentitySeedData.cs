using Microsoft.AspNetCore.Identity;

namespace Mohandsen.Services
{
    public static class IdentitySeedData
    {
        public static async Task SeedAsync(IServiceProvider services, IWebHostEnvironment environment, IConfiguration configuration)
        {
            var seedEnabled = environment.IsDevelopment() || configuration.GetValue<bool>("SeedDemoData");
            if (!seedEnabled)
            {
                return;
            }

            using var scope = services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeedData");

            await EnsureRoleAsync(roleManager, ApplicationRoles.Admin, logger);
            await EnsureRoleAsync(roleManager, ApplicationRoles.Customer, logger);

            await EnsureDemoUserAsync(
                userManager,
                configuration,
                "DemoAccounts:Admin",
                ApplicationRoles.Admin,
                logger);

            await EnsureDemoUserAsync(
                userManager,
                configuration,
                "DemoAccounts:Customer",
                ApplicationRoles.Customer,
                logger);
        }

        private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName, ILogger logger)
        {
            if (await roleManager.RoleExistsAsync(roleName))
            {
                return;
            }

            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                logger.LogWarning("Could not create role {Role}. Errors: {Errors}", roleName, string.Join("; ", result.Errors.Select(error => error.Description)));
            }
        }

        private static async Task EnsureDemoUserAsync(
            UserManager<IdentityUser> userManager,
            IConfiguration configuration,
            string sectionName,
            string roleName,
            ILogger logger)
        {
            var email = configuration[$"{sectionName}:Email"];
            var password = configuration[$"{sectionName}:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                logger.LogInformation("Skipping {Role} demo user seed because email or password configuration is missing.", roleName);
                return;
            }

            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user, password);
                if (!createResult.Succeeded)
                {
                    logger.LogWarning("Could not create {Role} demo user {Email}. Errors: {Errors}", roleName, email, string.Join("; ", createResult.Errors.Select(error => error.Description)));
                    return;
                }
            }
            else if (!user.EmailConfirmed)
            {
                user.EmailConfirmed = true;
                await userManager.UpdateAsync(user);
            }

            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var addRoleResult = await userManager.AddToRoleAsync(user, roleName);
                if (!addRoleResult.Succeeded)
                {
                    logger.LogWarning("Could not add {Email} to role {Role}. Errors: {Errors}", email, roleName, string.Join("; ", addRoleResult.Errors.Select(error => error.Description)));
                }
            }
        }
    }
}
