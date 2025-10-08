using BookRental.Domain.Entities.Identity;
using BookRental.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace BookRental.Infrastructure.Seed;

public class CreateTestUserSeed(IServiceProvider serviceProvider)
{
    public async Task CreateTestUser()
    {
        // var roleManager = serviceProvider.GetRequiredService<BaseIdentityRole<Role>>();
        // var userManager = serviceProvider.GetRequiredService<BaseIdentityUser<User>>();
        // 
        // string[] roleNames = ["Admin", "User"];
        // foreach (var roleName in roleNames)
        // {
        //     if (!await roleManager.RoleExistsAsync(roleName))
        //     {
        //         await roleManager.CreateAsync(new Role(roleName));
        //     }
        // }
        // 
        // const string adminEmail = "admin@example.com";
        // const string adminPassword = "mypassword";
        // 
        // if (await userManager.FindByEmailAsync(adminEmail) == null)
        // {
        //     var adminUser = new User
        //     {
        //         UserName = adminEmail,
        //         Email = adminEmail
        //     };
        // 
        //     var result = await userManager.CreateAsync(adminUser, adminPassword);
        //     if (result.Succeeded)
        //     {
        //         await userManager.AddToRoleAsync(adminUser, "Admin");
        //     }
        // }
    }
}