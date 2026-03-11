using Microsoft.EntityFrameworkCore;
using TrainBooking.Api.Data;
using TrainBooking.Api.Data.Models;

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
        return (from t in _dbContext.Trains.AsNoTracking()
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

    public async Task<List<ExportTrainDetails>> GetTrainBetweeenStations(SearchTrainInput input)
    {
        try
        {
            var trainDetails = await (from tsStart in _dbContext.Set<TrainSchedule>().AsNoTracking()
                                      join tsEnd in _dbContext.Set<TrainSchedule>().AsNoTracking()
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
            return trainDetails;
        }
        catch (Exception ec)
        {
            _logger.LogCritical(eventId: 1002, ec, "Critical error in InfoRepository.GetTrainBetweeenStations");
            throw;
        }
    }

    public async Task<ExportTrainDetails?> GetTrainByNumber(int trainNumber)
    {
        return await (from t in _dbContext.Trains.AsNoTracking()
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