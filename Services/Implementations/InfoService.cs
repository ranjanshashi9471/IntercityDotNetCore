using TrainBooking.Api.Data.Repositories.Interfaces;

namespace TrainBooking.Api.Services.Interfaces;

public class InfoService : IInfoService
{
    private readonly IInfoRepository _infoRepository;
    private readonly ILogger<InfoService> _logger;

    public InfoService(IInfoRepository infoRepository, ILogger<InfoService> logger)
    {
        _infoRepository = infoRepository;
        _logger = logger;
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}