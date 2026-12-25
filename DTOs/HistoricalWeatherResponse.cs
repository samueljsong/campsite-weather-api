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
    public HourlyWeather? HourlyWeatherInformation {get; set;}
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
    public List<DateTime>? Time {get; set;}
    
    [JsonPropertyName("temperature_2m")]
    public List<decimal>? Temperature2m {get; set;}
    
    [JsonPropertyName("relative_humidity_2m")]
    public List<int>? RelativeHumidity2m {get; set;}
    
    [JsonPropertyName("dew_point_2m")]
    public List<decimal>? DewPoint2m {get; set;}
    
    [JsonPropertyName("apparent_temperature")]
    public List<decimal>? ApparentTemperature {get; set;}
    
    [JsonPropertyName("precipitation")]
    public List<decimal>? Precipitation {get; set;}
    
    [JsonPropertyName("rain")]
    public List<decimal>? Rain {get; set;}
    
    [JsonPropertyName("snowfall")]
    public List<decimal>? Snowfall {get; set;}
    
    [JsonPropertyName("snow_depth")]
    public List<decimal>? SnowDepth {get; set;}
    
    [JsonPropertyName("weather_code")]
    public List<int>? WeatherCode {get; set;}
    
    [JsonPropertyName("cloud_cover")]
    public List<int>? CloudCover {get; set;}
    
    [JsonPropertyName("soil_temperature_0_to_7cm")]
    public List<decimal>? SoilTemperature0To7cm {get; set;}
    
    [JsonPropertyName("soil_moisture_0_to_7cm")]
    public List<decimal>? SoilMoisture0To7cm {get; set;}
    
    [JsonPropertyName("wind_speed_10m")]
    public List<decimal>? WindSpeed10m {get; set;}
    
    [JsonPropertyName("wind_direction_10m")]
    public List<int>? WindDirection10m {get; set;}
    
    [JsonPropertyName("wind_gusts_10m")]
    public List <double>? WindGusts10m {get; set;}
}