using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;

public class InsideTemperatureService
{
    public bool IsValid(InsideTemperature measurement)
    {
        return string.Equals(measurement.Type, "Temperature",
            StringComparison.OrdinalIgnoreCase);
    }
}