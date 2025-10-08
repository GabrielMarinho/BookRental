using BookRental.Api.Middleware;
using BookRental.Application.IoC;
using BookRental.Infrastructure.IoC;
using FastEndpoints;
using FastEndpoints.Security;
using FastEndpoints.Swagger;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Application services
builder.Services.RegisterApplicationDependecy();
builder.Services.RegisterInfrastructureDependecy(builder.Configuration);

var jwtSection = builder.Configuration.GetSection("Jwt");

builder.Services
    .AddAuthenticationJwtBearer(s => s.SigningKey = jwtSection["Key"], s =>
    {
        s.Audience = jwtSection["Audience"];
    })
    .AddAuthorization()
    .AddFastEndpoints()
    .SwaggerDocument();

builder.Services.AddExceptionHandler<GlobalHandlingMiddleware>();
builder.Services.AddProblemDetails();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

await InfrastructureDependency.ExecuteDataBaseMigration(app.Services);

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication()
    .UseAuthorization()
    .UseFastEndpoints(c =>
    {
        // To create a new user, POST to /user, comment this line
        c.Endpoints.Filter = ep => !ep.Verbs.Contains("POST") || !ep.Routes.Contains("/user");
    })
    .UseSwaggerGen();

await app.RunAsync();