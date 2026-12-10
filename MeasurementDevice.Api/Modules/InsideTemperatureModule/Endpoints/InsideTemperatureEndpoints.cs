using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;

public static class InsideTemperatureEndpoints
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/measurements/inside/temperature", PostMeasurement);
        endpoints.MapGet("/api/measurements/inside/temperature", GetLatestMeasurement);

        return endpoints;
    }

    private static IResult PostMeasurement
    (
        InsideTemperature measurement, 
        InsideTemperatureService service, 
        InsideTemperatureRepository repository
    )
    {
        if (!service.IsValid(measurement))
            return Results.BadRequest();

        repository.Save(measurement);

        return Results.Ok();
    }

    private static IResult GetLatestMeasurement(
        InsideTemperatureRepository repository)
    {
        if (!repository.TryGetLatest(out var measurement))
            return Results.NotFound();

        return Results.Ok(measurement);
    }
}