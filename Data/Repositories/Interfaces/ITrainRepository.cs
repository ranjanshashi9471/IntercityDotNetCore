using TrainBooking.Api.DTOs.Train;

namespace TrainBooking.Api.Data.Repositories.Interfaces;

public interface ITrainRepository : IDisposable
{
    Task<List<ExportTrainDetails>> GetTrainBetweeenStations(SearchTrainInput input);

    Task<ExportTrainDetails?> GetTrainByNumber(int trainNumber);

    Task AddTrain(ImportTrainDetails trainDetails);

    Task UpdateTrain(ImportTrainDetails trainDetails);

    Task DeleteTrain(int trainNumber);

    Task<List<ExportTrainDetails>> GetAllTrains();

    Task<List<SeatDTO>> GetBookedSeatCountAsync(int trainId, DateOnly date);

    Task<List<SeatDTO>> GetTotalSeatCountAsync(int trainId);

}