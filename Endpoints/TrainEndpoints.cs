using TrainBooking.Api.Abstractions;

namespace TrainBooking.Api.Endpoints;

public sealed class TrainEndpoints : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/train");

        group.MapGet("/", GetAllTrains);
        group.MapPost("/search", GetTrainsBetweenStations);
    }

    private static async Task<IResult> GetTrainsBetweenStations(
        SearchTrainInput input,
        ITrainService trainService)
    {
        var result = await trainService.GetTrainsBetweenStations(input);

        return Results.Ok(result);
    }

    private static async Task<IResult> GetAllTrains(ITrainService trainService)
    {
        var result = await trainService.GetAllTrains();

        return Results.Ok(result);
    }
}