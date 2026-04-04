using TrainBooking.Api.DTOs.Coach;

namespace TrainBooking.Api.Services.Interfaces;

public interface ICoachService : IDisposable
{
    Task<List<CoachDetail>> GetAllCoachesAsync();

    Task<List<CoachDetail>> GetAllActiveCoachesAsync();

    Task AddCoach(CoachDetail coachDetail);

    Task UpdateCoach(CoachDetail coachDetail);

    Task DeleteCoach(CoachDetail coachId);
}