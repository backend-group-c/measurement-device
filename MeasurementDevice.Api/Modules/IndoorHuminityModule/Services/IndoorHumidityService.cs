using MeasurementDevice.Api.Modules.IndoorHuminityModule.Models;

namespace MeasurementDevice.Api.Modules.IndoorHuminityModule.Services
{
    public class IndoorHumidityService
    {
        public bool IsValid(IndoorHumidity measurment)
        {
            if (measurment == null)
                return false;

            if (string.IsNullOrWhiteSpace(Measurement.DeviceId))
                return false;

            if (Measurement.Type != "humidity")
                return false;

            if (measurment.Value.HasValue 
                measurement.Value.Value < 0)
                return false;

            if (Measurement.Unit != "%")
                return false;

            if (measurement.Timestamp.HasValue)
                return false;

            return true;
        }
    }
}
