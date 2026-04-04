using TrainBooking.Api.Data;
using TrainBooking.Api.Data.Repositories.Interfaces;

namespace TrainBooking.Api.Data.Repositories.Implementations;

public class InfoRepository : IInfoRepository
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
        _dbContext.Dispose();
        GC.SuppressFinalize(this);
    }
}