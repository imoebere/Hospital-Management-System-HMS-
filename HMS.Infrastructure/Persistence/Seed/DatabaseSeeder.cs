using HMS.Domain.Constants;
using HMS.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HMS.Infrastructure.Persistence.Seed
{
    public static class DatabaseSeeder
    {
        /// <summary>
        /// Applies pending migrations, creates every role in <see cref="Roles"/>,
        /// and creates the first Admin account from configuration (SeedAdmin:Email / SeedAdmin:Password).
        /// Safe to run on every startup: it only adds what is missing.
        /// </summary>
        public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;

            var db = provider.GetRequiredService<ApplicationDbContext>();
            await db.Database.MigrateAsync(cancellationToken);

            await SeedRolesAsync(provider.GetRequiredService<RoleManager<ApplicationRole>>());

            await SeedAdminAsync(
                provider.GetRequiredService<UserManager<ApplicationUser>>(),
                provider.GetRequiredService<IConfiguration>());
        }

        private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
        {
            foreach (var roleName in Roles.All)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                var result = await roleManager.CreateAsync(new ApplicationRole(roleName));
                EnsureSucceeded(result, $"create role '{roleName}'");
            }
        }

        private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            var email = configuration["SeedAdmin:Email"];
            var password = configuration["SeedAdmin:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            if (await userManager.FindByEmailAsync(email) is not null)
            {
                return;
            }

            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "System",
                LastName = "Administrator"
            };

            EnsureSucceeded(await userManager.CreateAsync(admin, password), "create admin user");
            EnsureSucceeded(await userManager.AddToRoleAsync(admin, Roles.Admin), "assign Admin role");
        }

        private static void EnsureSucceeded(IdentityResult result, string action)
        {
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Seeding failed to {action}: {errors}");
            }
        }
    }
}
