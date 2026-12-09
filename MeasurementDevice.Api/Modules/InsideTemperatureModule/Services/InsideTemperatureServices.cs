using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Services;

public class InsideTemperatureService
{
    public bool IsValid(InsideTemperature measurement)
    {
        if (measurement == null)
            return false;

        if (string.IsNullOrWhiteSpace(measurement.DeviceId))
            return false;

        if (measurement.Type != "temperature")
            return false;

        if (!measurement.Value.HasValue ||
            measurement.Value.Value < 0)
            return false;

        if (measurement.Unit != "°C")
            return false;

        if (!measurement.Timestamp.HasValue)
            return false;

        return true;
    }
}