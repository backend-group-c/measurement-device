using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;
using MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;

public static class InsideTemperatureEndpoints
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/temperature");

        group.MapPost("", PostMeasurement);

        return endpoints;
    }

    private static IResult PostMeasurement(
        InsideTemperature measurement,
        InsideTemperatureService service,
        InsideTemperatureRepository repository)
    {
        if (!service.IsValid(measurement))
            return Results.BadRequest();

        repository.Save(measurement);

        return Results.Ok();
    }
}