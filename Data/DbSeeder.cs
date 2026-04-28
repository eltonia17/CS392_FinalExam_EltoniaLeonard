using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using CS392Midterm.Constants;

namespace CS392Midterm.Data
{
    public class DbSeeder
    {
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            // Seed Roles
            var userManager = service.GetService<UserManager<IdentityUser>>();
            var roleManager = service.GetService<RoleManager<IdentityRole>>();

            // Only create roles if they do not exist
            if (!await roleManager.RoleExistsAsync(MyRoles.Admin))
                await roleManager.CreateAsync(new IdentityRole(MyRoles.Admin));

            if (!await roleManager.RoleExistsAsync(MyRoles.User))
                await roleManager.CreateAsync(new IdentityRole(MyRoles.User));

            // Creating admin
            var user = new IdentityUser
            {
                UserName = "admin@gmail.com",
                Email = "admin@gmail.com",
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            var userInDb = await userManager.FindByEmailAsync(user.Email);

            if (userInDb == null)
            {
                await userManager.CreateAsync(user, "Admin@123");
                await userManager.AddToRoleAsync(user, MyRoles.Admin);
            }
        }
    }
}