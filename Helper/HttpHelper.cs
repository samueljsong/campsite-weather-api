using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

public class HttpHelper
{
    private readonly HttpClient _httpClient;
    private readonly string HistoricalWeatherWorkerApi = "https://archive-api.open-meteo.com/v1/archive?latitude=52.52&longitude=13.41&start_date=2026-12-09&end_date=2026-12-23&hourly=temperature_2m,relative_humidity_2m,dew_point_2m,apparent_temperature,precipitation,rain,snowfall,snow_depth,weather_code,cloud_cover,soil_temperature_0_to_7cm,soil_moisture_0_to_7cm,wind_speed_10m,wind_direction_10m,wind_gusts_10m";

    public HttpHelper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<HistoricalWeatherResponse>? GetHistoricalWeatherAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<JsonNode>(HistoricalWeatherWorkerApi);

        return response?.Deserialize<HistoricalWeatherResponse>(); 
    }
}