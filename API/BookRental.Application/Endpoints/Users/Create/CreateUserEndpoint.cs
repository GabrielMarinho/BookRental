using BookRental.Domain.Interfaces.Services;
using FastEndpoints;

namespace BookRental.Application.Endpoints.Users.Create;

public class CreateUserEndpoint(IUserService userService) : Endpoint<CreateUserRequest, CreateUserResponse>
{
    public override void Configure()
    {
        Post("/user");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateUserRequest req, CancellationToken ct)
    {
        await userService.CreateUserAsync(req.Username, req.Password);
        await Send.NoContentAsync(ct);
    }
}