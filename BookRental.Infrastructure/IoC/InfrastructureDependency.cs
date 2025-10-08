using BookRental.Domain.Entities.Identity;
using BookRental.Domain.Interfaces.Repository;
using BookRental.Infrastructure.Context;
using BookRental.Infrastructure.Repositories;
using BookRental.Infrastructure.Seed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookRental.Infrastructure.IoC;

public static class InfrastructureDependency
{
    public static void RegisterInfrastructureDependecy(this IServiceCollection services, IConfiguration configuration)
    {
        // Database and Identity configuration (MySQL via DB_CONNECTION)
        services.AddDbContext<BookRentalContext>(options =>
        {
            var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION") ?? configuration.GetConnectionString("DefaultConnection");

            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
            else
            {
                throw new InvalidOperationException("Environment variable 'DB_CONNECTION' is not set. Please set it to a valid MySQL connection string.");
            }
        });

        services
            .AddIdentity<User, Role>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;
            })
            .AddEntityFrameworkStores<BookRentalContext>()
            .AddSignInManager();

        services.AddScoped<IBookRepository, BookRepository>();
    }
    
    public static async Task ExecuteSeedData(IServiceProvider serviceProvider)
    {
        // using var scope = serviceProvider.CreateScope();
        // 
        // var dbContext = scope.ServiceProvider.GetRequiredService<BookRentalContext>();
        // await dbContext.Database.MigrateAsync();
        // 
        // var seedData = new CreateTestUserSeed(serviceProvider);
        // await seedData.CreateTestUser();
    }
}