using Microsoft.EntityFrameworkCore;
using TrainBooking.Api.Data.Models;
using TrainBooking.Api.DTOs.Station;
using TrainBooking.Api.Data.Repositories.Interfaces;
namespace TrainBooking.Api.Data.Repositories.Implementations;

public class StationRepository : IStationRepository
{
    private readonly AppDbContext _context;

    public StationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddStation(StationDetail stationDetails)
    {
        await _context.Stations.AddAsync(new Station
        {
            StationCode = stationDetails.StationCode ?? string.Empty,
            StationName = stationDetails.StationName ?? string.Empty,
            NoOfPlatform = stationDetails.NoOfPlatform ?? 0,
            State = stationDetails.State ?? string.Empty
        });
    }

    public async Task DeleteStation(string stationCode)
    {
        await _context.Stations.Where(s => s.StationCode == stationCode)
            .ExecuteDeleteAsync();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public async Task<List<StationDetail>> GetAllStations()
    {
        return await _context.Stations
            .AsNoTracking()
            .Select(s => new StationDetail
            {
                StationCode = s.StationCode,
                StationName = s.StationName,
                NoOfPlatform = s.NoOfPlatform,
                State = s.State
            })
            .ToListAsync();
    }

    public async Task<StationDetail?> GetStationByCode(string stationCode)
    {
        return await _context.Stations
            .AsNoTracking()
            .Where(s => s.StationCode == stationCode)
            .Select(s => new StationDetail
            {
                StationCode = s.StationCode,
                StationName = s.StationName,
                NoOfPlatform = s.NoOfPlatform,
                State = s.State
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<StationDetail>> GetStationsByState(string state)
    {
        return await _context.Stations
            .AsNoTracking()
            .Where(s => s.State == state)
            .Select(s => new StationDetail
            {
                StationCode = s.StationCode,
                StationName = s.StationName,
                NoOfPlatform = s.NoOfPlatform,
                State = s.State
            })
            .ToListAsync();
    }

    public async Task UpdateStation(StationDetail stationDetails)
    {
        var existingStation = await _context.Stations
            .Where(s => s.StationCode == stationDetails.StationCode)
            .FirstOrDefaultAsync();

        if (existingStation != null)
        {
            existingStation.StationName = stationDetails.StationName ?? existingStation.StationName;
            existingStation.NoOfPlatform = stationDetails.NoOfPlatform ?? existingStation.NoOfPlatform;
            existingStation.State = stationDetails.State ?? existingStation.State;

            _context.Entry(existingStation).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
    }
}