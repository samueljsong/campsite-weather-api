using System.Data;
using Npgsql;
using NpgsqlTypes;

public class HistoricalWeatherDatabase
{
    private readonly string _connectionString = ConfigManager.DatabaseConnectionString;
    private readonly ILogger<HistoricalWeatherDatabase> _logger;

    public HistoricalWeatherDatabase(ILogger<HistoricalWeatherDatabase> logger)
    {
        _logger = logger;
    }

    public async Task<List<CampingLocation>> GetCampingLocations(CancellationToken cancellationToken, string serviceName)
    {
        var campingLocationList = new List<CampingLocation>();

        string query = 
        """
        SELECT id, name, longitude, latitude
        FROM camping_location;
        """;

        try
        {
            using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var command = connection.CreateCommand();
            command.CommandText = query;

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync())
            {
                campingLocationList.Add(new CampingLocation
                {
                    Id        = reader.GetInt32(0),
                    Name      = reader.GetString(1),
                    Longitude = reader.GetDouble(2),
                    Latitude  = reader.GetDouble(3)
                });
            }    

            return campingLocationList;
        }
        catch (NpgsqlException exception)
        {
            _logger.LogError($"[{serviceName}] Was not able to retrieve camping location list: {exception}");
            throw;
        }
    }

    public async void InsertHistoricalWeatherRecords(
        List<HistoricalWeather> historicalWeatherList, 
        int campingLocationId,
        string serviceName, 
        CancellationToken cancellationToken)
    {
        try
        {    
            using var connection = new NpgsqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            await using var writer = await connection.BeginBinaryImportAsync(
                """
                COPY historical_weather (
                    camping_location_id,
                    weather_time,
                    temperature_2m,
                    relative_humidity_2m,
                    dew_point_2m,
                    apparent_temperature,
                    precipitation,
                    rain,
                    snowfall,
                    snow_depth,
                    weather_code,
                    cloud_cover,
                    soil_temperature_0_to_7cm,
                    soil_moisture_0_to_7cm,
                    wind_speed_10m,
                    wind_direction_10m,
                    wind_gusts_10m
                )
                FROM STDIN (FORMAT BINARY)
                """
            , cancellationToken);

            foreach(HistoricalWeather weather in historicalWeatherList)
            {
                await writer.StartRowAsync(cancellationToken);

                await writer.WriteAsync( campingLocationId             , NpgsqlDbType.Integer   , cancellationToken );
                await writer.WriteAsync( weather.Time                  , NpgsqlDbType.Timestamp , cancellationToken );
                await writer.WriteAsync( weather.Temperature2m         , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.RelativeHumidity2m    , NpgsqlDbType.Integer   , cancellationToken );
                await writer.WriteAsync( weather.DewPoint2m            , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.ApparentTemperature   , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.Precipitation         , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.Rain                  , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.Snowfall              , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.SnowDepth             , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.WeatherCode           , NpgsqlDbType.Integer   , cancellationToken );
                await writer.WriteAsync( weather.CloudCover            , NpgsqlDbType.Integer   , cancellationToken );
                await writer.WriteAsync( weather.SoilTemperature0To7cm , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.SoilMoisture0to7cm    , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.WindSpeed10m          , NpgsqlDbType.Numeric   , cancellationToken );
                await writer.WriteAsync( weather.WindDirection10m      , NpgsqlDbType.Integer   , cancellationToken );
                await writer.WriteAsync( weather.WindGusts10m          , NpgsqlDbType.Double    , cancellationToken );
            }

            var count = await writer.CompleteAsync(cancellationToken);

            _logger.LogInformation("[{ServiceName}] Successfully inserted {Count} number of records.", serviceName, count);
        }
        catch (NpgsqlException exception)
        {
            _logger.LogError($"[{serviceName}] Error has been caught: {exception}");
        }
    }
}