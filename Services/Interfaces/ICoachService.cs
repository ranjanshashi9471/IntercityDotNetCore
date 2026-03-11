public interface ICoachService
{
    Task<List<CoachDetail>> GetAllCoachesAsync();

    Task<List<CoachDetail>> GetAllActiveCoachesAsync();

    Task AddCoach(CoachDetail coachDetail);

    Task UpdateCoach(CoachDetail coachDetail);

    Task DeleteCoach(CoachDetail coachId);
}