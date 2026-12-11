
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Endpoints; //hämtar endpoints för IndoorHumidityModule
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories; //hämtar repository för IndoorHumidityModule som hanterar datalagring och hämtning av mätningar
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Services; //hämtar service för IndoorHumidityModule som innehåller affärslogik och validering av mätningar


var builder = WebApplication.CreateBuilder(args); //Skapar en builder som konfigurerar och bygger en webapplikation (APIn)

builder.Services.AddValidation(); //Aktiverar validering av inkommande data
builder.Services.AddOpenApi(); //Aktiverar generering av OpenAPI-dokumentation för API:et

builder.Services.AddCors(x => //Konfigurerar CORS så att API:et kan ta emot anrop från olika ursprung
{
    x.AddDefaultPolicy(policy => //Skapar standard CORS-policy som tillåter alla ursprung, metoder och headers
    {
        policy.AllowAnyOrigin(); //Tillåter anrop från olika domäner (ursprung)
        policy.AllowAnyMethod(); //Tillåter alla HTTP-metoder (GET, POST, PUT, DELETE, etc.)
        policy.AllowAnyHeader(); //Tillåter alla HTTP-headers
    });
});

builder.Services.AddSingleton<IndoorHumidityRepository>(); //Skapar en gemensam instans av repository under applikationens livstid
builder.Services.AddSingleton<IndoorHumidityService>(); //Skapar en gemensam instans av service under applikationens livstid, som använder repository för att hantera mätningar

var app = builder.Build(); //Bygger applikationen baserat på konfigurationen i builder

app.UseHttpsRedirection(); //Omredigerar HTTP-förfrågningar till HTTPS för att säkerställa säker kommunikation
app.UseCors(); //Aktiverar den konfigurerade CORS-policyn
app.MapOpenApi(); //Gör API:ets OpenAPI-dokumentation tillgänglig via en URL

app.MapIndoorHumidityEndpoints(); //Registrerar API:ets endpoints för IndoorHumidityModule

app.Run(); //Startar API:et