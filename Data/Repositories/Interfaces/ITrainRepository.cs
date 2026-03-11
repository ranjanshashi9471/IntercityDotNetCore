public interface ITrainRepository : IDisposable
{
    Task<List<ExportTrainDetails>> GetTrainBetweeenStations(SearchTrainInput input);

    Task<ExportTrainDetails?> GetTrainByNumber(int trainNumber);

    Task AddTrain(ImportTrainDetails trainDetails);

    Task UpdateTrain(ImportTrainDetails trainDetails);

    Task DeleteTrain(int trainNumber);

    Task<List<ExportTrainDetails>> GetAllTrains();

}