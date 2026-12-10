using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models;
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories;
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Services;

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Endpoints;

public static class IndoorHumidityEndpoints
{
    public static IEndpointRouteBuilder MapIndoorHumidityEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/indoor-humidity");

        // Get all humidity measurements
        group.MapGet("/", (IndoorHumidityService service) =>
        {
            return Results.Ok(service.GetAllMeasurements());
        });

        // Get latest humidity measurement
        group.MapGet("/latest", (IndoorHumidityService service) =>
        {
            var measurement = service.GetLatestMeasurement();

            if (measurement == null)
                return Results.NotFound("No measurements found.");

            return Results.Ok(measurement);
        });

        // Save a new humidity measurement
        group.MapPost("/", (IndoorHumidity measurement,
            IndoorHumidityService service) =>
        {
            if (!service.SaveMeasurement(measurement))
                return Results.BadRequest("Invalid humidity measurement.");

            return Results.Ok(measurement);
        });

        return endpoints;
    }
}
