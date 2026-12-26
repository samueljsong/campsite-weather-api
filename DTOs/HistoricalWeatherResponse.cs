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

    // [JsonPropertyName("hourly_units")]
    // public HourlyUnits? HourlyUnitsList {get; set;}

    [JsonPropertyName("hourly")]
    public required HourlyWeather HourlyWeatherInformation {get; set;}
}

// public class HourlyUnits
// {
//     [JsonPropertyName("time")]
//     public string Time {get; set;} = string.Empty;

//     [JsonPropertyName("temperature_2m")]
//     public string Temperature_2m {get; set;} = string.Empty;

//     [JsonPropertyName("relative_humidity_2m")]
//     public string relative_humidity_2m {get; set;} = string.Empty;

//     [JsonPropertyName("dew_point_2m")]
//     public string dew_point_2m {get; set;} = string.Empty;

//     [JsonPropertyName("apparent_temperature")]
//     public string apparent_temperature {get; set;} = string.Empty;

//     [JsonPropertyName("precipitation")]
//     public string precipitation {get; set;} = string.Empty;

//     [JsonPropertyName("rain")]
//     public string rain {get; set;} = string.Empty;

//     [JsonPropertyName("snowfall")]
//     public string snowfall {get; set;} = string.Empty;

//     [JsonPropertyName("snow_depth")]
//     public string snow_depth {get; set;} = string.Empty;

//     [JsonPropertyName("weather_code")]
//     public string weather_code {get; set;} = string.Empty;

//     [JsonPropertyName("cloud_cover")]
//     public string cloud_cover {get; set;} = string.Empty;

//     [JsonPropertyName("soil_temperature_0_to_7cm")]
//     public string soil_temperature_0_to_7cm {get; set;} = string.Empty;

//     [JsonPropertyName("soil_moisture_0_to_7cm")]
//     public string soil_moisture_0_to_7cm {get; set;} = string.Empty;

//     [JsonPropertyName("wind_speed_10m")]
//     public string wind_speed_10m {get; set;} = string.Empty;

//     [JsonPropertyName("wind_direction_10m")]
//     public string wind_direction_10m {get; set;} = string.Empty;

//     [JsonPropertyName("wind_gusts_10m")]
//     public string wind_gusts_10m {get; set;} = string.Empty;
// }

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