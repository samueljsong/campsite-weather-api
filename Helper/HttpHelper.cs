using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

public class HttpHelper
{
    private readonly string _historicalWeatherWorkerApi = ConfigManager.HistoricalWeatherWorkerApi;
    private readonly HttpClient    _httpClient;

    public HttpHelper(HttpClient httpClient)
    {
        _httpClient    = httpClient;
    }

    public async Task<HistoricalWeatherResponse?> GetHistoricalWeatherAsync(DateOnly startDate, DateOnly endDate, double longitude, double latitude)
    {
        StringBuilder stringBuilder = new StringBuilder();
        
        string temporaryApi = _historicalWeatherWorkerApi;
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