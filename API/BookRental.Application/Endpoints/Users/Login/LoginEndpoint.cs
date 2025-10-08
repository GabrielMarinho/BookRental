using BookRental.Domain.Interfaces.Services;
using FastEndpoints;
using FastEndpoints.Security;
using Microsoft.Extensions.Configuration;

namespace BookRental.Application.Endpoints.Users.Login;

public class LoginEndpoint(
    IUserService userService,
    IConfiguration configuration) : Endpoint<LoginRequest, LoginResponse>
{
    public override void Configure()
    {
        Post("/login");
        AllowAnonymous();
    }

    public override async Task HandleAsync(LoginRequest req, CancellationToken ct)
    {
        var isUserValid = await userService.ValidateUserAsync(req.Email, req.Password);
        if (!isUserValid)
            AddError("User not found or invalid password.");

        ThrowIfAnyErrors();

        var jwtToken = JwtBearer.CreateToken(
            o =>
            {
                o.SigningKey = configuration["Jwt:Key"]!;
                o.ExpireAt = DateTime.UtcNow.AddHours(1);
                o.User.Claims.Add(( "Email", req.Email));
            });

        await Send.OkAsync(new LoginResponse(req.Email, jwtToken), ct);
    }
    
}