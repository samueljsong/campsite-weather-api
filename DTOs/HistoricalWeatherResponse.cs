using System.Text.Json.Serialization;
public class HistoricalWeatherResponse
{
    [JsonPropertyName("latitude")]
    public decimal Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public decimal Longitutde { get; set; }

    [JsonPropertyName("timezone")]
    public string? TimeZone { get; set; }

    [JsonPropertyName("elevation")]
    public decimal Elevation { get; set; }

    [JsonPropertyName("hourly")]
    public required HourlyWeather HourlyWeatherInformation {get; set;}
}

public class HourlyWeather
{
    [JsonPropertyName("time")]
    public required List<DateTime> Time                 { get; set; }
    
    [JsonPropertyName("temperature_2m")]
    public required List<decimal> Temperature2m         { get; set; }
    
    [JsonPropertyName("relative_humidity_2m")]
    public required List<int>     RelativeHumidity2m    { get; set; }
    
    [JsonPropertyName("dew_point_2m")]
    public required List<decimal> DewPoint2m            { get; set; }
    
    [JsonPropertyName("apparent_temperature")]
    public required List<decimal> ApparentTemperature   { get; set; }
    
    [JsonPropertyName("precipitation")]
    public required List<decimal> Precipitation         { get; set; }
    
    [JsonPropertyName("rain")]
    public required List<decimal> Rain                  { get; set; }
    
    [JsonPropertyName("snowfall")]
    public required List<decimal> Snowfall              { get; set; }
    
    [JsonPropertyName("snow_depth")]
    public required List<decimal> SnowDepth             { get; set; }
    
    [JsonPropertyName("weather_code")]
    public required List<int>     WeatherCode           { get; set; }
    
    [JsonPropertyName("cloud_cover")]
    public required List<int>     CloudCover            { get; set; }
    
    [JsonPropertyName("soil_temperature_0_to_7cm")]
    public required List<decimal> SoilTemperature0To7cm { get; set; }
    
    [JsonPropertyName("soil_moisture_0_to_7cm")]
    public required List<decimal> SoilMoisture0To7cm    { get; set; }
    
    [JsonPropertyName("wind_speed_10m")]
    public required List<decimal> WindSpeed10m          { get; set; }
    
    [JsonPropertyName("wind_direction_10m")]
    public required List<int>     WindDirection10m      { get; set; }
    
    [JsonPropertyName("wind_gusts_10m")]
    public required List <double> WindGusts10m          { get; set; }
}