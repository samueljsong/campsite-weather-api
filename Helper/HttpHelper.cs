using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

public class HttpHelper
{
    private readonly HttpClient    _httpClient;
    private readonly ConfigManager _configManager;

    public HttpHelper(HttpClient httpClient, ConfigManager configManager)
    {
        _httpClient    = httpClient;
        _configManager = configManager;
    }

    public async Task<HistoricalWeatherResponse?> GetHistoricalWeatherAsync(DateOnly startDate, DateOnly endDate, decimal longitude, decimal latitude)
    {
        StringBuilder stringBuilder = new StringBuilder();
        
        string temporaryApi = _configManager.HistoricalWeatherWorkerApi;
        string Api = stringBuilder.AppendFormat
        (
            temporaryApi, 
            latitude, 
            longitude, 
            startDate, 
            endDate
        ).ToString();

        Console.WriteLine(Api);
        
        var response = await _httpClient.GetFromJsonAsync<JsonNode>(Api);

        return response?.Deserialize<HistoricalWeatherResponse>(); 
    }
}