public class HistoricalWeatherWorker : BackgroundService
{
    private readonly ILogger<HistoricalWeatherWorker> _logger;
    private readonly HttpHelper                       _httpHelper;
    private readonly string                           _serviceName = "HistoricalWeatherWorker";

    public HistoricalWeatherWorker(ILogger<HistoricalWeatherWorker> logger, HttpHelper httpHelper)
    {
        _logger     = logger;
        _httpHelper = httpHelper;
    }
    // BackgroundService has an implemented version of StartAsync() which arranges for ExecuteAsync() to run.
    // That is why we are overriding only the ExecuteAsync here.
    protected override async Task ExecuteAsync(CancellationToken cancellationToken) // The token is provided by the BackgroundService f12 to see
    {
        while (!cancellationToken.IsCancellationRequested) // Prevents starting an entire iteration when the cancellation has been requested.
        {
            _logger.LogInformation($"[{_serviceName}] Starting Service");

            HistoricalWeatherResponse historicalWeatherResponse = await _httpHelper.GetHistoricalWeatherAsync();

            Console.WriteLine("Hello");
        
            await Task.Delay(
                TimeSpan.FromSeconds(10000),
                cancellationToken // Allows the current delay to be cancelled.
            );
        }
    }

    private void ParseHistoricalWeatherJsonResponse()
    {
        
    }
}