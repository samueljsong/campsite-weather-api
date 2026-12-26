public class HistoricalWeather
{
    public DateTime Time                  { get; set; }
    public decimal  Temperature2m         { get; set; }
    public int      RelativeHumidity2m    { get; set; }
    public decimal  DewPoint2m            { get; set; }
    public decimal  ApparentTemperature   { get; set; }
    public decimal  Precipitation         { get; set; }
    public decimal  Rain                  { get; set; }
    public decimal  Snowfall              { get; set; }
    public decimal  SnowDepth             { get; set; }
    public int      WeatherCode           { get; set; }
    public int      CloudCover            { get; set; }
    public decimal  SoilTemperature0To7cm { get; set; }
    public decimal  SoilMoisture0to7cm    { get; set; }
    public decimal  WindSpeed10m          { get; set; }
    public int      WindDirection10m      { get; set; }
    public double   WindGusts10m          { get; set; }
}