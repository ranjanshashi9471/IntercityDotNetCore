using TrainBooking.Api.Services.Interfaces;
using TrainBooking.Api.Data.Repositories.Interfaces;
using TrainBooking.Api.DTOs.Station;

namespace TrainBooking.Api.Services.Implementations;

public class StationService : IStationService
{
    private readonly IStationRepository _stationRepository;

    public StationService(IStationRepository stationRepository)
    {
        _stationRepository = stationRepository;
    }

    public async Task<List<StationDetail>> GetAllStations()
    {
        var stationList = await _stationRepository.GetAllStations();

        if (stationList == null || stationList.Count == 0)
            throw new InvalidOperationException("No stations found.");

        return stationList;
    }

    public async Task<StationDetail> GetStationByCode(string stationCode)
    {
        if (string.IsNullOrWhiteSpace(stationCode))
        {
            throw new ArgumentException("Station code cannot be null or empty.", nameof(stationCode));
        }

        var station = await _stationRepository.GetStationByCode(stationCode);

        if (station == null)
        {
            throw new InvalidOperationException($"Station with code '{stationCode}' does not exist.");
        }

        return station;
    }

    public async Task AddStation(StationDetail stationDetails)
    {
        this.ValidateStationDetails(stationDetails);

        if (string.IsNullOrWhiteSpace(stationDetails.StationCode))
        {
            throw new ArgumentException("Station code is required.", nameof(stationDetails.StationCode));
        }

        var existingStation = await _stationRepository.GetStationByCode(stationDetails.StationCode);

        if (existingStation != null)
        {
            throw new InvalidOperationException($"Station with code '{stationDetails.StationCode}' already exists.");
        }

        await _stationRepository.AddStation(stationDetails);
    }

    public async Task UpdateStation(StationDetail stationDetails)
    {
        if (string.IsNullOrWhiteSpace(stationDetails.StationCode))
        {
            throw new ArgumentException("Station code is required.", nameof(stationDetails.StationCode));
        }

        this.ValidateStationDetails(stationDetails);

        var existingStation = await _stationRepository.GetStationByCode(stationDetails.StationCode);

        if (existingStation == null)
        {
            throw new InvalidOperationException($"Station with code '{stationDetails.StationCode}' does not exist.");
        }

        await _stationRepository.UpdateStation(stationDetails);
    }

    public async Task DeleteStation(string stationCode)
    {
        if (string.IsNullOrWhiteSpace(stationCode))
        {
            throw new ArgumentException("Station code cannot be null or empty.", nameof(stationCode));
        }

        var existingStation = await _stationRepository.GetStationByCode(stationCode);

        if (existingStation == null)
        {
            throw new InvalidOperationException($"Station with code '{stationCode}' does not exist.");
        }

        await _stationRepository.DeleteStation(stationCode);
    }

    public async Task<List<StationDetail>> GetStationsByState(string state)
    {
        if (string.IsNullOrWhiteSpace(state))
        {
            throw new ArgumentException("State cannot be null or empty.", nameof(state));
        }

        return await _stationRepository.GetStationsByState(state);
    }

    private void ValidateStationDetails(StationDetail stationDetails)
    {
        if (stationDetails == null)
            throw new ArgumentNullException(nameof(stationDetails));

        if (string.IsNullOrWhiteSpace(stationDetails.StationName))
            throw new ArgumentException("Station name is required.", nameof(stationDetails.StationName));

        if (stationDetails.NoOfPlatform <= 0)
            throw new ArgumentException("Number of platforms must be greater than zero.", nameof(stationDetails.NoOfPlatform));

        if (string.IsNullOrWhiteSpace(stationDetails.State))
            throw new ArgumentException("State is required.", nameof(stationDetails.State));
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}