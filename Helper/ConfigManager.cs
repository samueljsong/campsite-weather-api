public class ConfigManager
{
    public string HistoricalWeatherWorkerApi {get;} = string.Empty;

    public ConfigManager(IConfiguration configuration)
    {
        HistoricalWeatherWorkerApi = configuration.GetValue<string>("HistoricalWeatherWorker:Api") 
                                   ?? throw new InvalidOperationException("Missing Api URL"); 
    }
}