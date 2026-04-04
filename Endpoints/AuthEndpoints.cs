using TrainBooking.Api.Abstractions;
using TrainBooking.Api.DTOs.Auth;
using TrainBooking.Api.Services.Interfaces;

namespace TrainBooking.Api.Endpoints;

public class AuthEndpoints : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth");

        group.MapPost("/login", Login)
             .AllowAnonymous();

        group.MapPost("/register", Register)
             .AllowAnonymous();
    }

    private async Task<IResult> Login(
        LoginRequest request,
        IAuthService authService)
    {
        try
        {
            var result = await authService.LoginAsync(request);
            return Results.Ok(result);
        }
        catch
        {
            return Results.Problem(
                "Error Occured while processing request.",
                statusCode: 500);
        }
    }

    private async Task<IResult> Register(
        RegisterRequest request,
        IAuthService authService)
    {
        try
        {
            await authService.RegisterAsync(request);
            return Results.Ok("User registered");
        }
        catch
        {
            return Results.Problem(
                "Error Occured while processing request.",
                statusCode: 500);
        }
    }
}