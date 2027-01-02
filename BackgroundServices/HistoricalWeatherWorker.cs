public class HistoricalWeatherWorker : BackgroundService // BackgroundService are registered as singleton. created once and stays alive until shut down.
{
    private readonly ILogger<HistoricalWeatherWorker> _logger;
    private readonly HttpHelper                       _httpHelper;
    //I first tried to inject HistoricalWeatherDatabase itself but ran into System.AggregateException error.
    private readonly IServiceScopeFactory             _scopeFactory; // Using this because I cannot inject a scoped service into a singleton.
    private readonly string                           _serviceName        = ConfigManager.HistoricalWeatherWorkerServiceName;
    private readonly DateOnly                         _backfillStartDate  = ConfigManager.HistoricalWeatherWorkerStartDate;
    private readonly DateOnly                         _backfillEndDate    = ConfigManager.HistoricalWeatheWorkerEndDate;
    private readonly int                              _downloadInterval   = ConfigManager.HistoricalWeatherWorkerDownloadInterval;
    private readonly int                              _apiInterval        = ConfigManager.ApiRateLimitIntervalInSeconds;
    private readonly bool                             _isBackfill         = ConfigManager.IsBackfill;

    public HistoricalWeatherWorker(ILogger<HistoricalWeatherWorker> logger, HttpHelper httpHelper, IServiceScopeFactory scopeFactory)
    {
        _logger       = logger;
        _httpHelper   = httpHelper;
        _scopeFactory = scopeFactory;
    }
    // BackgroundService has an implemented version of StartAsync() which arranges for ExecuteAsync() to run.
    // That is why we are overriding only the ExecuteAsync here.
    protected override async Task ExecuteAsync(CancellationToken cancellationToken) // The token is provided by the BackgroundService f12 to see
    {
        while (!cancellationToken.IsCancellationRequested) // Prevents starting an entire iteration when the cancellation has been requested.
        {
            try
            {
                _logger.LogInformation("Starting Service");

                using var scoped   = _scopeFactory.CreateScope();
                var       database = scoped.ServiceProvider.GetRequiredService<HistoricalWeatherDatabase>();

                DateOnly startDateTime;
                DateOnly endDateTime;
                int apiIntervalInSeconds;

                var campingLocationList = await database.GetCampingLocations(cancellationToken, _serviceName);

                if (campingLocationList.Count == 0)
                {
                    _logger.LogInformation("Was not able to find any camping locations in the database.");
                }
                else
                {
                    if (_isBackfill)
                    {
                        startDateTime        = _backfillStartDate;
                        endDateTime          = _backfillEndDate;
                        apiIntervalInSeconds = _apiInterval;
                    }
                    else
                    {
                        startDateTime        = DateOnly.FromDateTime(DateTime.Now).AddDays(-7);
                        endDateTime          = DateOnly.FromDateTime(DateTime.Now).AddDays(-7);
                        apiIntervalInSeconds = 60;
                    }

                    foreach (CampingLocation campingLocation in campingLocationList)
                    {
                        _logger.LogInformation("[{Name}] Getting Historical Weather.", campingLocation.Name);

                        HistoricalWeatherResponse? historicalWeatherResponse;

                        try
                        {
                            historicalWeatherResponse = await _httpHelper.GetHistoricalWeatherAsync
                            (
                                startDateTime, 
                                endDateTime, 
                                campingLocation.Longitude, 
                                campingLocation.Latitude
                            );                            
                        }
                        catch (Exception exception)
                        {
                            _logger.LogWarning(exception, "[{Name}] Could not get historical weather.", campingLocation.Name);
                            continue;
                        }

                        if (historicalWeatherResponse == null)
                        {
                            _logger.LogInformation("There was no historical weather record from startdate: {StartDate} - enddate: {EndDate}", startDateTime, endDateTime);
                        }
                        else
                        {
                            int count = historicalWeatherResponse.HourlyWeatherInformation.ApparentTemperature.Count;
                            _logger.LogInformation("{Count} Records found for historical weather from {StartDate} - {EndDate}", count, startDateTime, endDateTime);
                            
                            var historicalWeatherLists = new List<HistoricalWeather>();
                            ParseHistoricalWeatherJsonResponse(historicalWeatherLists, historicalWeatherResponse, count);
                            _logger.LogInformation("Completed parsing json response.");

                            // Using the C# 8.0 syntax. Disposable() called after the database variable ends
                            database.InsertHistoricalWeatherRecords(historicalWeatherLists, campingLocation.Id, cancellationToken);
                        }

                        //Rate limit here
                        var nextApiCallDateTime = DateTime.Now.AddSeconds(apiIntervalInSeconds);
                        _logger.LogInformation("Next API call will happen on {NextApiCall}", nextApiCallDateTime);
                        await Task.Delay(TimeSpan.FromSeconds(apiIntervalInSeconds), cancellationToken);    
                    }
                }
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Processing Failed.");
            }

            var nextServiceRunDateTime = DateTime.Now.AddHours(_downloadInterval);
            _logger.LogInformation("The next service will run on {NextServiceRunDateTime}", nextServiceRunDateTime);
            await Task.Delay(
                TimeSpan.FromHours(_downloadInterval),
                cancellationToken // Allows the current delay to be cancelled.
            );
        }
    }

    //This method can be static becuase it does not rely or call on instance data.
    //If the HistoricalWeatherWorker class produced 2 objects, then each object would require information about the instance data the object holds.
    //This is because if the method uses it, the method needs to know which object its operating on.
    //But if it does not use instance data, it does not need to know which object its operating on.
    //Static keyword makes a member belong to the CLASS not OBJECT
    private static void ParseHistoricalWeatherJsonResponse(List<HistoricalWeather> historicalWeatherLists, HistoricalWeatherResponse historicalWeatherResponse, int count)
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
}