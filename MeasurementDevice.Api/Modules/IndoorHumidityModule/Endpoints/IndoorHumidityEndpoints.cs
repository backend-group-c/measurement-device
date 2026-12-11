using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models; //Hämtar modellen som beskriver en luftfuktighetsmätning
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Services; //Hämtar service som innehåller affärslogik och validering av mätningar

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Endpoints; //Anger namnområdet för API:ets endpoints

public static class IndoorHumidityEndpoints //Samlar API:ets HTTP-endpoints för IndoorHumidityModule i en statisk klass
{
    public static IEndpointRouteBuilder MapIndoorHumidityEndpoints( //Registrerar API:ets endpoints på applikationensroute builder
        this IEndpointRouteBuilder endpoints) //Gör metoden till en extension method för endpoint-konfigurationen
    {
        var group = endpoints.MapGroup("/api/indoor-humidity"); //Skapar en gemensam grundadress för alla endpoints i IndoorHumidityModule

        // Get all humidity measurements
        group.MapGet("/", (IndoorHumidityService service) => //Hämtar alla lagrade luftfuktighetsmätningar från service
        {
            return Results.Ok(service.GetAllMeasurements()); //Returnerar en HTTP 200 OK med alla mätningar från service
        });

        // Get latest humidity measurement
        group.MapGet("/latest", (IndoorHumidityService service) => //Skapar en GET-endpoint som hämtar den senaste luftfuktighetsmätningen från service
        {
            var measurement = service.GetLatestMeasurement(); //Hämtar den senaste mätningen från service

            if (measurement == null) //kontrollerar om det inte finns några mätningar lagrade
                return Results.NotFound("No measurements found."); //Returnerar en HTTP 404 Not Found med ett felmeddelande om inga mätningar finns

            return Results.Ok(measurement); //Returnerar mätningen med en HTTP 200 OK om en mätning hittades
        });

        // Save a new humidity measurement
        group.MapPost("/", (IndoorHumidity measurement, //Skapar en POST-enpoint som tar emot en luftfuktighetsmätning och sparar den via service
            IndoorHumidityService service) => //Tar emot service via dependency injection för att hantera affärslogik och validering av mätningen
        {
            if (!service.SaveMeasurement(measurement)) //Kontrollerar om mätningen är giltig och kan sparas
                return Results.BadRequest("Invalid humidity measurement."); //Returnerar en HTTP 400 om mätningen är ogiltig och inte kan sparas

            return Results.Ok(measurement); //Returnerar den sparade mätningen med en HTTP 200 OK om mätningen är giltig och har sparats
        });

        return endpoints; //Returnerar endpoint-konfigurationen så att den kan kedjas vidare i applikationen
    }
}
