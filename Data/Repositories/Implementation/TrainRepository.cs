using Microsoft.EntityFrameworkCore;
using TrainBooking.Api.Data;
using TrainBooking.Api.Data.Models;
using TrainBooking.Api.DTOs.Train;
using TrainBooking.Api.Data.Repositories.Interfaces;

public class TrainRepository : ITrainRepository
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<TrainRepository> _logger;

    public TrainRepository(AppDbContext dbContext, ILogger<TrainRepository> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task AddTrain(ImportTrainDetails trainDetails)
    {
        await this._dbContext.Trains.AddAsync(new Train
        {
            TrainNo = trainDetails.TrainNo,
            TrainName = trainDetails.TrainName,
            RouteNo = trainDetails.RouteNo,
            JourneyTime = trainDetails.JourneyTime,
        });

        await this._dbContext.SaveChangesAsync();
    }

    public async Task DeleteTrain(int trainNumber)
    {
        await _dbContext.Trains.Where(t => t.TrainNo == trainNumber).ExecuteDeleteAsync();
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        GC.SuppressFinalize(this);
    }

    public Task<List<ExportTrainDetails>> GetAllTrains()
    {
        return (from t in _dbContext.Trains
                select new ExportTrainDetails
                {
                    TrainNo = t.TrainNo,
                    TrainName = t.TrainName,
                    RouteNo = t.RouteNo,
                    JourneyTime = t.JourneyTime,
                    StartStation = t.Route.StartStation.StationCode + " - " + t.Route.StartStation.StationName,
                    EndStation = t.Route.EndStation.StationCode + " - " + t.Route.EndStation.StationName
                })
                .ToListAsync();
    }

    public async Task<List<SeatDTO>> GetBookedSeatCountAsync(int trainId, DateOnly date)
    {
        return await _dbContext.Tickets
            .Where(t => t.TrainNo == trainId
                && t.DateOfJourney == date
                && t.Status == TrainBooking.Api.Data.Enums.TicketStatus.Confirmed
                && t.CoachNo != null)
            .GroupBy(t => t.Coach.ClassType.ClassTypeCode)
            .Select(t => new SeatDTO
            {
                ClassType = t.Key,
                Count = t.Count()
            })
            .ToListAsync();
    }

    public async Task<List<SeatDTO>> GetTotalSeatCountAsync(int trainId)
    {
        return await _dbContext.Coaches
            .Where(c => c.IsActive == true && c.TrainNo == trainId)
            .GroupBy(c => c.ClassType.ClassTypeCode)
            .Select(c => new SeatDTO
            {
                ClassType = c.Key,
                Count = c.Sum(g => g.TotalSeats)
            })
            .ToListAsync();
    }

    public async Task<List<ExportTrainDetails>> GetTrainBetweeenStations(SearchTrainInput input)
    {
        return await (from tsStart in _dbContext.Set<TrainSchedule>()
                      join tsEnd in _dbContext.Set<TrainSchedule>()
                        on tsStart.TrainNo equals tsEnd.TrainNo
                      where tsStart.StationCode == input.FromStation
                        && tsEnd.StationCode == input.ToStation
                        && tsStart.StopNo < tsEnd.StopNo
                      select new ExportTrainDetails
                      {
                          TrainNo = tsStart.TrainNo,
                          TrainName = tsStart.Train.TrainName,
                          StartStation = tsStart.StationCode,
                          EndStation = tsEnd.StationCode,
                          DepartureTime = tsStart.ADT,
                          ArrivalTime = tsEnd.AAT
                      }).ToListAsync();
    }

    public async Task<ExportTrainDetails?> GetTrainByNumber(int trainNumber)
    {
        return await (from t in _dbContext.Trains
                      where t.TrainNo == trainNumber
                      select new ExportTrainDetails
                      {
                          TrainNo = t.TrainNo,
                          TrainName = t.TrainName,
                          RouteNo = t.RouteNo,
                          JourneyTime = t.JourneyTime,
                          StartStation = t.Route.StartStation.StationCode + " - " + t.Route.StartStation.StationName,
                          EndStation = t.Route.EndStation.StationCode + " - " + t.Route.EndStation.StationName
                      }).FirstOrDefaultAsync();
    }

    public async Task UpdateTrain(ImportTrainDetails trainDetails)
    {
        await _dbContext.Trains.Where(t => t.TrainNo == trainDetails.TrainNo)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.TrainName, trainDetails.TrainName)
                .SetProperty(t => t.RouteNo, trainDetails.RouteNo)
                .SetProperty(t => t.JourneyTime, trainDetails.JourneyTime));
    }
}