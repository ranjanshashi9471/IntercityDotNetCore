using Microsoft.EntityFrameworkCore;
using TrainBooking.Api.Data;
using TrainBooking.Api.Data.Models;

public class CoachRepository : ICoachRepository
{
    private readonly AppDbContext _context;

    public CoachRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddCoach(CoachDetail coachDetails)
    {
        try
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
        catch (Exception)
        {
            throw;
        }
    }

    public async Task DeleteCoach(string coachNumber)
    {
        try
        {
            await _context.Coaches
                .Where(c => c.CoachNo == coachNumber)
                .ExecuteDeleteAsync();
        }
        catch (System.Exception)
        {
            throw;
        }
    }

    public async Task<CoachDetail?> GetActiveCoachByNumber(string coachNumber)
    {
        try
        {
            return await _context.Coaches.AsNoTracking()
                .Where(c => c.CoachNo == coachNumber
                    && c.IsActive)
                .Select(c => new CoachDetail()
                {
                    CoachNumber = c.CoachNo,
                    ClassType = c.ClassType!.ClassTypeCode,
                    TotalSeats = c.TotalSeats,
                    DateFrom = c.DateFrom,
                    DateTo = c.DateTo,
                    IsActive = c.IsActive
                })
                .FirstOrDefaultAsync();
        }
        catch (System.Exception)
        {
            throw;
        }
    }

    public async Task<List<CoachDetail>> GetActiveCoachesByTrainNumber(int trainNumber)
    {
        try
        {
            return await _context.Coaches.AsNoTracking()
                .Where(c => c.TrainNo == trainNumber
                    && c.IsActive)
                .Select(c => new CoachDetail()
                {
                    CoachNumber = c.CoachNo,
                    Type = c.CoachType,
                    TotalSeats = c.TotalSeats,
                    DateFrom = c.DateFrom,
                    DateTo = c.DateTo,
                    IsActive = c.IsActive
                })
                .ToListAsync();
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
            return await _context.Coaches.AsNoTracking()
                .Where(c => c.IsActive == true)
                .Select(c => new CoachDetail()
                {
                    CoachNumber = c.CoachNo,
                    Type = c.CoachType,
                    TotalSeats = c.TotalSeats,
                    DateFrom = c.DateFrom,
                    DateTo = c.DateTo,
                    IsActive = c.IsActive
                }).ToListAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<CoachDetail>> GetAllCoachesAsync()
    {
        try
        {
            return await _context.Coaches.AsNoTracking()
                .Select(coaches => new CoachDetail()
                {
                    CoachNumber = coaches.CoachNo,
                    Type = coaches.CoachType,
                    TotalSeats = coaches.TotalSeats,

                })
                .ToListAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<CoachDetail?> GetCoachByNumber(string coachNumber)
    {
        try
        {
            return await _context.Coaches.AsNoTracking()
                .Where(c => c.CoachNo == coachNumber)
                .Select(c => new CoachDetail()
                {
                    CoachNumber = c.CoachNo,
                    Type = c.CoachType,
                    TotalSeats = c.TotalSeats,
                    DateFrom = c.DateFrom,
                    DateTo = c.DateTo,
                    IsActive = c.IsActive
                })
                .FirstOrDefaultAsync();
        }
        catch (Exception)
        {
            throw;
        }
    }

    public async Task<List<CoachDetail>> GetCoachesByTrainNumber(int trainNumber)
    {
        try
        {
            return await _context.Coaches.AsNoTracking()
                .Where(c => c.TrainNo == trainNumber)
                .Select(c => new CoachDetail()
                {
                    CoachNumber = c.CoachNo,
                    Type = c.CoachType,
                    TotalSeats = c.TotalSeats,
                    DateFrom = c.DateFrom,
                    DateTo = c.DateTo,
                    IsActive = c.IsActive
                })
                .ToListAsync();
        }
        catch (System.Exception)
        {
            throw;
        }
    }

    public async Task UpdateCoach(CoachDetail coachDetails)
    {
        try
        {
            var coach = await _context.Coaches.FirstOrDefaultAsync(c => c.CoachNo == coachDetails.CoachNumber);

            if (coach != null)
            {
                coach.CoachType = coachDetails.Type;
                coach.TotalSeats = coachDetails.TotalSeats;
                coach.DateFrom = coachDetails.DateFrom;
                coach.DateTo = coachDetails.DateTo;
                coach.IsActive = coachDetails.IsActive ?? false;

                _context.Coaches.Update(coach);
                await _context.SaveChangesAsync();
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    // Other methods...
}