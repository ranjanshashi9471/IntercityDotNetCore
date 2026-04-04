using TrainBooking.Api.Abstractions;
using TrainBooking.Api.DTOs.Station;
using TrainBooking.Api.Services.Interfaces;

namespace TrainBooking.Api.Endpoints;

public class StationEndpoints : IEndpoint
{
    public void MapEndpoints(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/station")
                       .WithTags("Station");

        group.MapGet("/", GetAllStations);

        group.MapGet("/{stationCode}", GetStationByCode);

        group.MapGet("/state/{state}", GetStationsByState);

        group.MapPost("/", AddStation)
             .RequireAuthorization();

        group.MapPut("/{stationCode}", UpdateStation)
             .RequireAuthorization();

        group.MapDelete("/{stationCode}", DeleteStation)
             .RequireAuthorization();
    }

    private static async Task<IResult> GetAllStations(
        IStationService stationService)
    {
        var stations = await stationService.GetAllStations();
        return Results.Ok(stations);
    }

    private static async Task<IResult> GetStationByCode(
        string stationCode,
        IStationService stationService)
    {
        var station = await stationService.GetStationByCode(stationCode);
        return Results.Ok(station);
    }

    private static async Task<IResult> GetStationsByState(
        string state,
        IStationService stationService)
    {
        var stations = await stationService.GetStationsByState(state);
        return Results.Ok(stations);
    }

    private static async Task<IResult> AddStation(
        StationDetail stationDetails,
        IStationService stationService)
    {
        await stationService.AddStation(stationDetails);

        return Results.Created(
            $"/api/station/{stationDetails.StationCode}",
            stationDetails);
    }

    private static async Task<IResult> UpdateStation(
        string stationCode,
        StationDetail stationDetails,
        IStationService stationService)
    {
        if (stationDetails.StationCode != stationCode)
        {
            return Results.BadRequest("Station code mismatch.");
        }

        await stationService.UpdateStation(stationDetails);

        return Results.Ok("Station updated successfully.");
    }

    private static async Task<IResult> DeleteStation(
        string stationCode,
        IStationService stationService)
    {
        await stationService.DeleteStation(stationCode);

        return Results.Ok("Station deleted successfully.");
    }


}