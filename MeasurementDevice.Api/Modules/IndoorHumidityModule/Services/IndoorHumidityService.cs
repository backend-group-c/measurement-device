using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models;

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Services
{
    public class IndoorHumidityService
    {
        public bool IsValid(IndoorHumidity measurement)
        {
            if (measurement == null)
                return false;

            if (string.IsNullOrWhiteSpace(measurement.DeviceID))
                return false;

            if (measurement.Type != "humidity")
                return false;

            if (measurement.Value < 0 || measurement.Value > 100)


                return false;

            if (measurement.Unit != "%")
                return false;

            if (measurement.Timestamp == default)
                return false;

            return true;
        }
    }
}
