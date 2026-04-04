using TrainBooking.Api.Data.Repositories.Interfaces;
using TrainBooking.Api.DTOs.Coach;

namespace TrainBooking.Api.Services.Interfaces;

public sealed partial class CoachService : ICoachService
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
        await _coachRepository.AddCoach(coachDetail);
    }

    public async Task DeleteCoach(CoachDetail coachDetail)
    {
        if (coachDetail == null || string.IsNullOrEmpty(coachDetail.CoachNumber))
        {
            throw new ArgumentException("Invalid coach details provided.");
        }

        await _coachRepository.DeleteCoach(coachDetail.CoachNumber);
    }

    public async Task<List<CoachDetail>> GetAllActiveCoachesAsync()
    {
        return await _coachRepository.GetAllActiveCoachesAsync();
    }

    public async Task<List<CoachDetail>> GetAllCoachesAsync()
    {
        return await _coachRepository.GetAllCoachesAsync();
    }

    public Task UpdateCoach(CoachDetail coachDetail)
    {
        if (coachDetail == null || string.IsNullOrEmpty(coachDetail.CoachNumber))
        {
            throw new ArgumentException("Invalid coach details provided.");
        }

        return _coachRepository.UpdateCoach(coachDetail);
    }
}