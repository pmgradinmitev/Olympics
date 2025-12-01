using Microsoft.AspNetCore.Identity;
using Olympics.Data.Entities;

namespace Olympics.Data.Seed
{
    public static class InitialSeeder
    {
        public static void Seed(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Seed Roles
            SeedRoles(roleManager);

            // Seed Admin User
            SeedAdmin(userManager);
        }

        private static void SeedRoles(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { Roles.Admin, Roles.Athlete, Roles.Coache, Roles.User };

            foreach (var roleName in roleNames)
            {
                if (!roleManager.RoleExistsAsync(roleName).GetAwaiter().GetResult())
                    roleManager.CreateAsync(new IdentityRole(roleName)).GetAwaiter().GetResult();
            }
        }

        private static void SeedAdmin(UserManager<ApplicationUser> userManager)
        {
            var adminEmail = "admin@ubm.com";
            var password = "Password123!";
            var adminUser = userManager.FindByEmailAsync(adminEmail).GetAwaiter().GetResult();

            if (adminUser == null)
            {
                var user = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = userManager.CreateAsync(user, password).GetAwaiter().GetResult();

                if (result.Succeeded)
                    userManager.AddToRoleAsync(user, Roles.Admin).GetAwaiter().GetResult();
            }
        }
    }
}
