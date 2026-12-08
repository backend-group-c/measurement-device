using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Endpoints;

public static class InsideTemperatureEndpoints
{
    public static IEndpointRouteBuilder MapInsideTemperatureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/measurements/inside/temperature");

        group.MapPost("", PostMeasurement);

        return endpoints;
    }

    private static IResult PostMeasurement(InsideTemperature measurement)
    {
        return Results.Ok();
    }
}