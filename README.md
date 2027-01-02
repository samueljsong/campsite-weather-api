# Campsite Weather API Documentation

Campsite Weather API is a collection of different background services and HTTP endpoints for {frontend application name} to use to provide information on weather for specific campsites.

This documentation will not only have information on what each service does but things that I have learned along the way.

AI has been used only as a search engine for specific portions. The code, design process originates from myself.

## General Information
### API
The application is using OpenMeteo's API to download historical data and forecasts.
- The application is using the free tier

|Period|Limit|
|---|---|
|Minute|600|
|Hour|5 000|
|Day|10 000|
|Month|300 000|

A request with these parameters selected will cost 1 API call.
- 10 variables
- Time length = 14 Days
- 1 Model
- 1 Location

## HistoricalWeatherWorker.cs

### 1.1 General Infromation
|Name|HistoricalWeatherWorker.cs|
|---|---|
|Type|BackgroundService|
|Location|`./BackgroundService`|
|Purpose|To download historical weather and store into the database. Data will be used for generating predictions to future weather and determining the accuracy / precision of the weather forecast. The information is represented in an hourly format starting from 0:00 - 24:00|
|Database|neondb.HistoricalWeather|
|Configs|Found in `./appsettings.json` under HistoricalWeatherWorker|

__This service can be used as both a backfill service and as a normal historical weather downloader__

### 1.2 Service Configurations
|Configs|Purpose|
|---|---|
|StartDateTime|The date you want information from|
|EndDateTime|The date you want the information to stop from|
|DownloadInterval|integer representing the download interval in hours|
|Api|The url used for getting data|
|ServiceName|String that represents the name of the background service. Used for logging purposes|

__[IMPORTANT]: To get a single day's worth of historical records, use the target date for BOTH `StartDateTime` and `EndDateTime`__

### 1.3 UML Diagram

### 1.4 Things I have learned
- What a BackgroundService is.
- What Dependency Injection is.
- What Program.cs is doing.
- LifeCycle of a singleton vs a scoped service.
- How to use a scoped service inside a singleton.
- What a CancellationToken is.
- How to parse JSON


## ForecastWeatherWorker.cs

### 2.1 General Information
|Name|ForecastWeatherWorker.cs|
|---|---|
|Type|BackgroundService|
|Location|`./BackgroundService`|
|Purpose|To download weather forecast and store into the database. These weather records will only be used for people wanting information on nearby dates.|
|Database|neondb.ForecastWeather|
|Configs|Found in `./appsettings.json` under ForecastWeatherWorker|