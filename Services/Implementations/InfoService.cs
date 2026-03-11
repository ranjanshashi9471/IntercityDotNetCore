public class InfoService : IDisposable, IInfoService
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