using BookRental.Domain.Entities.Identity;
using BookRental.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace BookRental.Application.Services;

public class UserService(
    UserManager<User> userManager,
    SignInManager<User> signInManager,
    ILogger<UserService> logger)
    : IUserService
{
    public async Task<bool> ValidateUserAsync(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return false;

        var user = await userManager.FindByEmailAsync(email);
        switch (user)
        {
            case null:
            // If the domain uses an IsActive flag, ensure inactive users cannot sign in
            case { Active: false }:
                return false;
            default:
            {
                var result = await signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: false);
                return result.Succeeded;
            }
        }
    }

    public async Task CreateUserAsync(string userName, string password)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            return;

        // Check if the user already exists by username or email
        var existingByName = await userManager.FindByNameAsync(userName);
        if (existingByName != null)
            return;

        var existingByEmail = await userManager.FindByEmailAsync(userName);
        if (existingByEmail != null)
            return;

        var user = new User
        {
            Identifier = Guid.NewGuid(),
            UserName = userName,
            Email = userName,
            Active = true,
        };

        var result = await userManager.CreateAsync(user, password);
        logger.LogWarning("Create user response {Error}", result.Errors.FirstOrDefault()?.Description);
        // if (result.Succeeded)
        // {
        //     await userManager.AddToRoleAsync(user, "Admin");
        // }
    }
}