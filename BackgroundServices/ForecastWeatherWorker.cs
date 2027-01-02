public class ForecastWeatherWorker : BackgroundService
{
    private readonly HttpHelper                     _httpHelper;
    private readonly ILogger<ForecastWeatherWorker> _logger;

    public ForecastWeatherWorker(HttpHelper httpHelper, ILogger<ForecastWeatherWorker> logger)
    {
        _httpHelper = httpHelper;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        
    }
}