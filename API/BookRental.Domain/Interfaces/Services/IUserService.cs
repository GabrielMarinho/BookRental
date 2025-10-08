namespace BookRental.Domain.Interfaces.Services;

public interface IUserService
{
    Task<bool> ValidateUserAsync(string email, string password);
    Task CreateUserAsync(string userName, string password);
}