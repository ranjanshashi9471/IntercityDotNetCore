using TrainBooking.Api.DTOs.Train;
using TrainBooking.Api.DTOs.Coach;
using TrainBooking.Api.Services.Interfaces;
using TrainBooking.Api.Data.Repositories.Interfaces;

namespace TrainBooking.Api.Services.Implementations;

public class TrainService : ITrainService
{
    private readonly ITrainRepository _trainRepository;

    private readonly ILogger<TrainService> _logger;

    public TrainService(ITrainRepository trainRepository, ILogger<TrainService> logger)
    {
        _trainRepository = trainRepository;
        _logger = logger;
    }

    public Task AddTrain(ImportTrainDetails importTrainDetails)
    {
        throw new NotImplementedException();
    }

    public Task DeleteTrain(int trainNo)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        _trainRepository.Dispose();
        GC.SuppressFinalize(this);
    }

    public Task<List<CoachDetail>> GetCoachDetails(int trainNo)
    {
        throw new NotImplementedException();
    }

    public Task<ExportTrainDetails> GetTrainDetails(int trainNo)
    {
        throw new NotImplementedException();
    }

    public Task UpdateTrain(int trainNo, ImportTrainDetails importTrainDetails)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ExportTrainDetails>> GetTrainsBetweenStations(SearchTrainInput searchTrainInput)
    {
        this._logger.LogInformation("InfoService.GetTrainsBetweenStations called");

        try
        {
            var trainDetails = await this._trainRepository.GetTrainBetweeenStations(searchTrainInput);
            return trainDetails;
        }
        catch (Exception ex)
        {
            _logger.LogCritical(eventId: 1001, ex, "Critical error in InfoService.GetTrainsBetweenStations");
            throw;
        }
    }

    public async Task<List<ExportTrainDetails>> GetAllTrains()
    {
        this._logger.LogInformation("InfoService.GetAllTrains called");

        return await this._trainRepository.GetAllTrains();
    }

    public async Task<List<SeatDTO>> GetSeatsAvailableOnDatesClasswise(int trainId, DateOnly date)
    {
        var totalSeats = await this._trainRepository.GetTotalSeatCountAsync(trainId);

        var bookedSeats = await this._trainRepository.GetBookedSeatCountAsync(trainId, date);

        foreach (var seatClass in totalSeats)
        {
            if (bookedSeats.Any(b => b.ClassType == seatClass.ClassType) == true)
            {
                seatClass.Count -= bookedSeats.First(b => b.ClassType == seatClass.ClassType).Count;
            }
        }
        return totalSeats;
    }
}