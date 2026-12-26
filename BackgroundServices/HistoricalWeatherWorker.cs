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

            HistoricalWeatherResponse? historicalWeatherResponse = await _httpHelper.GetHistoricalWeatherAsync
            (
                startDate, 
                endDate, 
                longitude, 
                latitude
            );

            if (historicalWeatherResponse == null)
            {
                _logger.LogInformation($"[{_serviceName}] There was no historical weather record from startdate: {startDate} - enddate: {endDate}");
            }
            else
            {
                int count = historicalWeatherResponse.HourlyWeatherInformation.ApparentTemperature.Count();
                _logger.LogInformation($"[{_serviceName}] {count} Records found for historical weather from {startDate} - {endDate}");
                
                var historicalWeatherLists = new List<HistoricalWeather>();
                ParseHistoricalWeatherJsonResponse(historicalWeatherLists, historicalWeatherResponse, count);
                _logger.LogInformation($"[{_serviceName}] Completed parsing json response.");
            }
        
            await Task.Delay(
                TimeSpan.FromHours(24),
                cancellationToken // Allows the current delay to be cancelled.
            );
        }
    }

    private void ParseHistoricalWeatherJsonResponse(List<HistoricalWeather> historicalWeatherLists, HistoricalWeatherResponse historicalWeatherResponse, int count)
    {
        var hourlyWeatherInformation = historicalWeatherResponse.HourlyWeatherInformation;

        for (int i = 0; i < count; i++)
        {
            var historicalWeatherRecord = new HistoricalWeather
            {
                Time                  = hourlyWeatherInformation.Time[i],
                Temperature2m         = hourlyWeatherInformation.Temperature2m[i],
                RelativeHumidity2m    = hourlyWeatherInformation.RelativeHumidity2m[i],
                DewPoint2m            = hourlyWeatherInformation.DewPoint2m[i],
                ApparentTemperature   = hourlyWeatherInformation.ApparentTemperature[i],
                Precipitation         = hourlyWeatherInformation.Precipitation[i],
                Rain                  = hourlyWeatherInformation.Rain[i],
                Snowfall              = hourlyWeatherInformation.Snowfall[i],
                SnowDepth             = hourlyWeatherInformation.SnowDepth[i],
                WeatherCode           = hourlyWeatherInformation.WeatherCode[i],
                CloudCover            = hourlyWeatherInformation.CloudCover[i],
                SoilTemperature0To7cm = hourlyWeatherInformation.SoilTemperature0To7cm[i],
                SoilMoisture0to7cm    = hourlyWeatherInformation.SoilMoisture0To7cm[i],
                WindSpeed10m          = hourlyWeatherInformation.WindSpeed10m[i],
                WindDirection10m      = hourlyWeatherInformation.WindDirection10m[i],
                WindGusts10m          = hourlyWeatherInformation.WindGusts10m[i]
            };

            historicalWeatherLists.Add(historicalWeatherRecord);
        }
    }

    private void InsertHistoricalWeatherRecordsToDatabase()
    {
        
    }
}