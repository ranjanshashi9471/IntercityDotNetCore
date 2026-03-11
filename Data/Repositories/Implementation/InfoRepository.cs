using Microsoft.EntityFrameworkCore;
using TrainBooking.Api.Data;
using TrainBooking.Api.Data.Models;

public class InfoRepository : IDisposable, IInfoRepository
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<InfoRepository> _logger;

    public InfoRepository(AppDbContext appContext, ILogger<InfoRepository> logger)
    {
        this._dbContext = appContext;
        this._logger = logger;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}