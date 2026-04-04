using Microsoft.EntityFrameworkCore;
using TrainBooking.Api.Data.Models;
using TrainBooking.Api.Data.Repositories.Interfaces;
using TrainBooking.Api.DTOs.Coach;

namespace TrainBooking.Api.Data.Repositories.Implementations;

public class CoachRepository : ICoachRepository
{
    private readonly AppDbContext _context;

    public CoachRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddCoach(CoachDetail coachDetails)
    {
        var classTypeId = await _context.ClassTypes
            .Where(ct => ct.ClassTypeName == coachDetails.ClassType.ToString())
            .Select(ct => ct.ClassTypeId)
            .FirstOrDefaultAsync();

        await _context.Coaches.AddAsync(new Coach()
        {
            CoachNo = coachDetails.CoachNumber,
            ClassTypeId = classTypeId,
            TotalSeats = coachDetails.TotalSeats,
            DateFrom = coachDetails.DateFrom,
            DateTo = coachDetails.DateTo,
            IsActive = coachDetails.IsActive ?? false,
            TrainNo = null,
        });

        await _context.SaveChangesAsync();
    }

    public async Task DeleteCoach(string coachNumber)
    {
        await _context.Coaches
            .Where(c => c.CoachNo == coachNumber)
            .ExecuteDeleteAsync();

    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }

    public async Task<CoachDetail?> GetActiveCoachByNumber(string coachNumber)
    {
        return await _context.Coaches.AsNoTracking()
            .Where(c => c.CoachNo == coachNumber
                    && c.IsActive)
            .Select(c => new CoachDetail()
            {
                CoachNumber = c.CoachNo,
                ClassType = c.ClassType.ClassTypeCode,
                TotalSeats = c.TotalSeats,
                DateFrom = c.DateFrom,
                DateTo = c.DateTo,
                IsActive = c.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<CoachDetail>> GetActiveCoachesByTrainNumber(int trainNumber)
    {
        return await _context.Coaches.AsNoTracking()
            .Where(c => c.TrainNo == trainNumber
                && c.IsActive)
            .Select(c => new CoachDetail()
            {
                CoachNumber = c.CoachNo,
                ClassType = c.ClassType.ClassTypeCode,
                TotalSeats = c.TotalSeats,
                DateFrom = c.DateFrom,
                DateTo = c.DateTo,
                IsActive = c.IsActive
            })
            .ToListAsync();
    }

    public async Task<List<CoachDetail>> GetAllActiveCoachesAsync()
    {
        return await _context.Coaches.AsNoTracking()
            .Where(c => c.IsActive == true)
            .Select(c => new CoachDetail()
            {
                CoachNumber = c.CoachNo,
                ClassType = c.ClassType.ClassTypeCode,
                TotalSeats = c.TotalSeats,
                DateFrom = c.DateFrom,
                DateTo = c.DateTo,
                IsActive = c.IsActive
            }).ToListAsync();
    }

    public async Task<List<CoachDetail>> GetAllCoachesAsync()
    {
        return await _context.Coaches.AsNoTracking()
            .Select(coaches => new CoachDetail()
            {
                CoachNumber = coaches.CoachNo,
                ClassType = coaches.ClassType.ClassTypeCode,
                TotalSeats = coaches.TotalSeats,

            })
            .ToListAsync();

    }

    public async Task<CoachDetail?> GetCoachByNumber(string coachNumber)
    {
        return await _context.Coaches.AsNoTracking()
            .Where(c => c.CoachNo == coachNumber)
            .Select(c => new CoachDetail()
            {
                CoachNumber = c.CoachNo,
                ClassType = c.ClassType.ClassTypeCode,
                TotalSeats = c.TotalSeats,
                DateFrom = c.DateFrom,
                DateTo = c.DateTo,
                IsActive = c.IsActive
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<CoachDetail>> GetCoachesByTrainNumber(int trainNumber)
    {

        return await _context.Coaches.AsNoTracking()
            .Where(c => c.TrainNo == trainNumber)
            .Select(c => new CoachDetail()
            {
                CoachNumber = c.CoachNo,
                ClassType = c.ClassType.ClassTypeCode,
                TotalSeats = c.TotalSeats,
                DateFrom = c.DateFrom,
                DateTo = c.DateTo,
                IsActive = c.IsActive
            })
            .ToListAsync();

    }

    public async Task UpdateCoach(CoachDetail coachDetails)
    {

        var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.CoachNo == coachDetails.CoachNumber);

        if (coach != null)
        {
            int classTypeId = await _context.ClassTypes
                .Where(c => c.ClassTypeCode == coachDetails.ClassType)
                .Select(c => c.ClassTypeId)
                .FirstAsync();

            coach.ClassTypeId = classTypeId;
            coach.TotalSeats = coachDetails.TotalSeats;
            coach.DateFrom = coachDetails.DateFrom;
            coach.DateTo = coachDetails.DateTo;
            coach.IsActive = coachDetails.IsActive ?? false;

            _context.Coaches.Update(coach);
            await _context.SaveChangesAsync();
        }

    }
}