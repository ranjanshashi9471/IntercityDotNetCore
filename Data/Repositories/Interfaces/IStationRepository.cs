using TrainBooking.Api.DTOs.Station;

namespace TrainBooking.Api.Data.Repositories.Interfaces;

public interface IStationRepository : IDisposable
{
    // Define methods related to station operations here
    public Task<List<StationDetail>> GetAllStations();

    public Task<StationDetail?> GetStationByCode(string stationCode);

    public Task AddStation(StationDetail stationDetails);

    public Task UpdateStation(StationDetail stationDetails);

    public Task DeleteStation(string stationCode);

    public Task<List<StationDetail>> GetStationsByState(string state);
}