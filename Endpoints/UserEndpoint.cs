using TrainBooking.Api.Abstractions;

namespace TrainBooking.Api.Endpoints;

public class UserEndpoint : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users");

        group.MapGet("/", GetUsers);
        group.MapGet("/{id}", GetUserById);
    }

    private Task<IResult> GetUsers()
    {
        return Task.FromResult(Results.Ok(new List<string> { "User1", "User2", "User3" }));
    }

    private Task<IResult> GetUserById(int id)
    {
        var user = $"User{id}";
        return Task.FromResult(Results.Ok(user));
    }
}