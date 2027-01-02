using System.Data;
using System.Transactions;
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
            _logger.LogError("Was not able to retrieve camping location list: {Exception}", exception);
            throw;
        }
    }

    public async void InsertHistoricalWeatherRecords(
        List<HistoricalWeather> historicalWeatherList, 
        int campingLocationId,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        try
        {    

            await using var createCommand = connection.CreateCommand();
            createCommand.Transaction = transaction;

            createCommand.CommandText = 
            """
            CREATE TEMP TABLE historical_weather_staging
            (LIKE historical_weather)
            ON COMMIT DROP;

            ALTER TABLE historical_weather_staging
            DROP COLUMN id;
            """;

            await createCommand.ExecuteNonQueryAsync(cancellationToken);

            await using var writer = await connection.BeginBinaryImportAsync(
                """
                COPY historical_weather_staging (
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

            await writer.CompleteAsync(cancellationToken); // without calling this
            await writer.DisposeAsync(); // cancels the COPY operation which can leave my transaction in an aborted state

            await using var upsertCommand = connection.CreateCommand();

            upsertCommand.CommandText = 
                """
                INSERT INTO historical_weather (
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
                SELECT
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
                FROM historical_weather_staging
                ON CONFLICT (camping_location_id, weather_time)
                DO UPDATE SET
                    temperature_2m            = EXCLUDED.temperature_2m,
                    relative_humidity_2m      = EXCLUDED.relative_humidity_2m,
                    dew_point_2m              = EXCLUDED.dew_point_2m,
                    apparent_temperature      = EXCLUDED.apparent_temperature,
                    precipitation             = EXCLUDED.precipitation,
                    rain                      = EXCLUDED.rain,
                    snowfall                  = EXCLUDED.snowfall,
                    snow_depth                = EXCLUDED.snow_depth,
                    weather_code              = EXCLUDED.weather_code,
                    cloud_cover               = EXCLUDED.cloud_cover,
                    soil_temperature_0_to_7cm = EXCLUDED.soil_temperature_0_to_7cm,
                    soil_moisture_0_to_7cm    = EXCLUDED.soil_moisture_0_to_7cm,
                    wind_speed_10m            = EXCLUDED.wind_speed_10m,
                    wind_direction_10m        = EXCLUDED.wind_direction_10m,
                    wind_gusts_10m            = EXCLUDED.wind_gusts_10m;
                """;

            var affectedRows = await upsertCommand.ExecuteNonQueryAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            _logger.LogInformation("Successfully inserted / updated {AffectedRows} number of records.", affectedRows);
        }
        catch (NpgsqlException exception)
        {
            _logger.LogError("Error has been caught: {Exception}", exception);
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}