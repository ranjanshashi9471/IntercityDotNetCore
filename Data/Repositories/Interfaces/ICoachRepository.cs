using TrainBooking.Api.DTOs.Coach;

namespace TrainBooking.Api.Data.Repositories.Interfaces;

public interface ICoachRepository : IDisposable
{
    public Task<List<CoachDetail>> GetCoachesByTrainNumber(int trainNumber);

    public Task<List<CoachDetail>> GetAllCoachesAsync();

    public Task<CoachDetail?> GetCoachByNumber(string coachNumber);

    public Task AddCoach(CoachDetail coachDetails);

    public Task UpdateCoach(CoachDetail coachDetails);

    public Task DeleteCoach(string coachNumber);

    public Task<List<CoachDetail>> GetAllActiveCoachesAsync();

    public Task<List<CoachDetail>> GetActiveCoachesByTrainNumber(int trainNumber);

    public Task<CoachDetail?> GetActiveCoachByNumber(string coachNumber);
}