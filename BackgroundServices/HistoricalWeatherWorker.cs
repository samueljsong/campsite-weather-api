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

            DateOnly startDate = DateOnly.FromDateTime(DateTime.Today);
            DateOnly endDate   = DateOnly.FromDateTime(DateTime.Today);

            decimal latitude  = 49.3197m;
            decimal longitude = 122.4595m;

            HistoricalWeatherResponse? historicalWeatherResponse = await _httpHelper.GetHistoricalWeatherAsync(startDate, endDate, longitude, latitude);

            if (historicalWeatherResponse == null)
            {
                _logger.LogInformation($"[{_serviceName}] There was no historical weather record from startdate: {startDate} - enddate: {endDate}");
            }
            else
            {
                int count = historicalWeatherResponse.HourlyWeatherInformation.ApparentTemperature.Count();
                _logger.LogInformation($"[{_serviceName}] {count} Records found for historical weather from {startDate} - {endDate}");
            }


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