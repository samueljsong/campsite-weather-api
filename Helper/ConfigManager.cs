public static class ConfigManager
{
    private static readonly IConfiguration _configuration = 
        new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .AddEnvironmentVariables()
            .Build();

    public static string DatabaseConnectionString 
        => _configuration["DATABASE_CONNECTION_STRING"];
    public static string HistoricalWeatherWorkerApi 
        => _configuration.GetValue<string>("HistoricalWeatherWorker:Api");
    public static string HistoricalWeatherWorkerServiceName 
        => _configuration.GetValue<string>("HistoricalWeatherWorkerServiceName");
    public static DateOnly HistoricalWeatherWorkerStartDate
        => DateOnly.Parse(_configuration.GetValue<string>("HistoricalWeatherWorker:StartDate"));
    public static DateOnly HistoricalWeatheWorkerEndDate
        => DateOnly.Parse(_configuration.GetValue<string>("HistoricalWeatherWorker:EndDate"));
    public static int HistoricalWeatherWorkerDownloadInterval
        => _configuration.GetValue<int>("HistoricalWeatherWorker:DownloadIntervalInHours");
    public static int ApiRateLimitIntervalInSeconds
        => _configuration.GetValue<int>("HistoricalWeatherWorker:ApiRateLimitIntervalInSeconds");
    public static bool IsBackfill
        => _configuration.GetValue<bool>("HistoricalWeatherWorker:IsBackfill");
}