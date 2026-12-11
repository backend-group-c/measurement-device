
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Endpoints; //hämtar endpoints för IndoorHumidityModule
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories; //hämtar repository för IndoorHumidityModule som hanterar datalagring och hämtning av mätningar
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Services; //hämtar service för IndoorHumidityModule som innehåller affärslogik och validering av mätningar
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Endpoints;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();
builder.Services.AddOpenApi();
builder.Services.AddScoped<OutdoorTemperatureService>();
builder.Services.AddSingleton<OutsideTemperatureRepository>();

builder.Services.AddCors(x =>
{
    x.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin();
        policy.AllowAnyMethod();
        policy.AllowAnyHeader();
    });
});

builder.Services.AddSingleton<InsideTemperatureRepository>();
builder.Services.AddSingleton<InsideTemperatureService>();
builder.Services.AddSingleton<IndoorHumidityRepository>(); //Skapar en gemensam instans av repository under applikationens livstid
builder.Services.AddSingleton<IndoorHumidityService>(); //Skapar en gemensam instans av service under applikationens livstid, som använder repository för att hantera mätningar

var app = builder.Build(); //Bygger applikationen baserat på konfigurationen i builder

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseCors();
app.MapOpenApi();

app.MapIndoorHumidityEndpoints(); //Registrerar API:ets endpoints för IndoorHumidityModule
app.MapInsideTemperatureEndpoints();
// Register the outdoor temperature endpoints
app.MapOutsideTemperatureEndpoints();

app.Run();
