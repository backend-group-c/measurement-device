
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddScoped<OutdoorTemperatureService>();
builder.Services.AddSingleton<OutsideTemperatureRepository>();

var app = builder.Build();

app.MapOpenApi();

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();

// Register the outdoor temperature endpoints
app.MapOutsideTemperatureEndpoints();

app.Run();
