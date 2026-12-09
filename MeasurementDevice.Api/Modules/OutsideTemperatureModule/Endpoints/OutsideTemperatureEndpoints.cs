
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Model;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Service;
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Repositories;

namespace MeasurementDevice.Api.Modules.OutsideTemperatureModule.Endpoints;

public static class OutsideTemperatureEndpoints
{
    public static void MapOutsideTemperatureEndpoints(this WebApplication app)
    {
        // POST: Receive and validate outdoor temperature
        app.MapPost("/api/measurements/outside/temperature",
            (OutdoorTemperature measurement,
             OutdoorTemperatureService service,
             OutsideTemperatureRepository repository) =>
            {
                if (!service.IsValid(measurement))
                {
                    return Results.BadRequest("Invalid temperature measurement.");
                }

                repository.Save(measurement);

                return Results.Ok("Outdoor temperature measurement received successfully.");
            });

        // GET: Return the latest temperature and timestamp
        app.MapGet("/api/measurements/outside/temperature/latest",
            (OutsideTemperatureRepository repository) =>
            {
                var latestMeasurement = repository.GetLatest();

                if (latestMeasurement == null)
                {
                    return Results.NotFound("No temperature measurement received yet.");
                }

                return Results.Ok(new
                {
                    timestamp = latestMeasurement.Timestamp,
                    temperature = latestMeasurement.Value,
                    unit = latestMeasurement.Unit
                });
            });
    }
}
