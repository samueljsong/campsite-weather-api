DotNetEnv.Env.Load();
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddHttpClient<HttpHelper>(client =>
{
    client.Timeout = TimeSpan.FromMinutes(5);
});

builder.Services.AddScoped<HistoricalWeatherDatabase>();


// builder.Services.AddScoped<HistoricalWeatherDatabase>();

// This is where we register a Hosted Service
// when the application host starts, it will call the StartAsync() for each Hosted Service.
builder.Services.AddHostedService<HistoricalWeatherWorker>();
builder.Services.AddHostedService<ForecastWeatherWorker>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
