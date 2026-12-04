using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Model;
using System.Globalization;

namespace MeasurementDevice.Api.Modules.OutsideTemperatureModule.Service;

public class OutdoorTemperatureService
{
    public bool IsValid(OutdoorTemperature measurement)
    {
        if (measurement == null)
            return false;

        if (string.IsNullOrWhiteSpace(measurement.DeviceId))
            return false;

        if (measurement.Type != "temperature")
            return false;

        if (measurement.Location != "outside")
            return false;

        if (!measurement.Value.HasValue ||
            !double.IsFinite(measurement.Value.Value))
            return false;

        if (measurement.Unit != "°C")
            return false;

        if (!DateTimeOffset.TryParse(
            measurement.Timestamp,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTimeOffset timestamp))
            return false;

        if (!HasTimezoneOffset(measurement.Timestamp!))
            return false;

        return true;
    }

    private bool HasTimezoneOffset(string timestamp)
    {
        return DateTimeOffset.TryParse(
            timestamp,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out _)
            && (timestamp.EndsWith("Z", StringComparison.OrdinalIgnoreCase)
                || System.Text.RegularExpressions.Regex.IsMatch(
                    timestamp,
                    @"[+-]\d{2}:\d{2}$"));
    }
}