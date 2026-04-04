using TrainBooking.Api.DTOs.Station;

namespace TrainBooking.Api.Services.Interfaces;

public interface IStationService : IDisposable
{
    public Task<List<StationDetail>> GetAllStations();

    public Task<StationDetail> GetStationByCode(string stationCode);

    public Task AddStation(StationDetail stationDetails);

    public Task UpdateStation(StationDetail stationDetails);

    public Task DeleteStation(string stationCode);

    public Task<List<StationDetail>> GetStationsByState(string state);
}