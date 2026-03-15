using TrainBooking.Api.DTOs.Coach;
using TrainBooking.Api.DTOs.Train;

namespace TrainBooking.Api.Services.Interfaces;

public interface ITrainService : IDisposable
{
    // Define methods related to train operations here
    public Task<List<ExportTrainDetails>> GetTrainsBetweenStations(SearchTrainInput searchTrainInput);

    public Task<ExportTrainDetails> GetTrainDetails(int trainNo);

    public Task<List<CoachDetail>> GetCoachDetails(int trainNo);

    public Task AddTrain(ImportTrainDetails importTrainDetails);

    public Task UpdateTrain(int trainNo, ImportTrainDetails importTrainDetails);

    public Task DeleteTrain(int trainNo);

    public Task<List<ExportTrainDetails>> GetAllTrains();

    public Task<List<SeatDTO>> GetSeatsAvailableOnDatesClasswise(int trainId, DateOnly date);

}