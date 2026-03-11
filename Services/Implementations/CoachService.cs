public sealed partial class CoachService : ICoachService, IDisposable
{
    private readonly ICoachRepository _coachRepository;

    public CoachService(ICoachRepository coachRepository)
    {
        _coachRepository = coachRepository;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }

    public async Task AddCoach(CoachDetail coachDetail)
    {
        try
        {
            await _coachRepository.AddCoach(coachDetail);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task DeleteCoach(CoachDetail coachDetail)
    {
        try
        {
            if (coachDetail == null || string.IsNullOrEmpty(coachDetail.CoachNumber))
            {
                throw new ArgumentException("Invalid coach details provided.");
            }

            await _coachRepository.DeleteCoach(coachDetail.CoachNumber);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<CoachDetail>> GetAllActiveCoachesAsync()
    {
        try
        {
            return await _coachRepository.GetAllActiveCoachesAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<CoachDetail>> GetAllCoachesAsync()
    {
        return await _coachRepository.GetAllCoachesAsync();
    }

    public Task UpdateCoach(CoachDetail coachDetail)
    {
        try
        {
            if (coachDetail == null || string.IsNullOrEmpty(coachDetail.CoachNumber))
            {
                throw new ArgumentException("Invalid coach details provided.");
            }

            return _coachRepository.UpdateCoach(coachDetail);
        }
        catch (Exception)
        {
            throw;
        }
    }
}