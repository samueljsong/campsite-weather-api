using System.Data;
using Microsoft.Data.SqlClient;

public class HistoricalWeatherDatabase
{
    private readonly string _connectionString = "";
    private readonly ILogger<HistoricalWeatherDatabase> _logger;

    public HistoricalWeatherDatabase(ILogger<HistoricalWeatherDatabase> logger)
    {
        _logger = logger;
    }

    //TODO: 1. create database connection string and create database table.
    //TODO: 2. format histroicalWeatherList into correct format to insert into database.
    public async void InsertHistoricalWeatherRecords(List<HistoricalWeather> historicalWeatherList, string serviceName, CancellationToken cancellationToken)
    {
        string query = $"INSERT";

        var dataTable = new DataTable();
        dataTable.Columns.Add( "Time"                  , typeof(DateTime) );
        dataTable.Columns.Add( "Temperature2m"         , typeof(decimal)  );
        dataTable.Columns.Add( "RelativeHumidity2m"    , typeof(int)      );
        dataTable.Columns.Add( "DewPoint2m"            , typeof(decimal)  );
        dataTable.Columns.Add( "ApparentTemperature"   , typeof(decimal)  );
        dataTable.Columns.Add( "Precipitation"         , typeof(decimal)  );
        dataTable.Columns.Add( "Rain"                  , typeof(decimal)  );
        dataTable.Columns.Add( "Snowfall"              , typeof(decimal)  );
        dataTable.Columns.Add( "SnowDepth"             , typeof(decimal)  );
        dataTable.Columns.Add( "WeatherCode"           , typeof(int)      );
        dataTable.Columns.Add( "CloudCover"            , typeof(int)      );
        dataTable.Columns.Add( "SoilTemperature0To7cm" , typeof(decimal)  );
        dataTable.Columns.Add( "SoilMoisture0to7cm"    , typeof(decimal)  );
        dataTable.Columns.Add( "WindSpeed10m"          , typeof(decimal)  );
        dataTable.Columns.Add( "WindDirection10m"      , typeof(int)      );
        dataTable.Columns.Add( "WindGusts10m"          , typeof(double)   );

        foreach(HistoricalWeather record in historicalWeatherList)
        {
            dataTable.Rows.Add(
                record.ApparentTemperature,
                record.Temperature2m,
                record.DewPoint2m,
                record.ApparentTemperature,
                record.Precipitation,
                record.Rain,
                record.Snowfall,
                record.SnowDepth,
                record.WeatherCode,
                record.CloudCover,
                record.SoilTemperature0To7cm,
                record.SoilMoisture0to7cm,
                record.WindSpeed10m,
                record.WindDirection10m,
                record.WindGusts10m
            );
        }

        
        try
        {    
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            var command         = connection.CreateCommand();
            command.CommandText = query;
            command.CommandType = CommandType.Text;
            
            using var bulkCopy = new SqlBulkCopy(connection);
            bulkCopy.DestinationTableName = "dto.HistoricalWeather";
            await bulkCopy.WriteToServerAsync(dataTable);
        }
        catch (SqlException exception)
        {
            _logger.LogError($"[{serviceName}] Error has been caught: {exception}");
        }
    }
}