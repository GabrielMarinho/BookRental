using BookRental.Application.Services;
using BookRental.Domain.Interfaces.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BookRental.Application.IoC;

public static class ApplicationDependency
{
    public static void RegisterApplicationDependecy(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
    }
}