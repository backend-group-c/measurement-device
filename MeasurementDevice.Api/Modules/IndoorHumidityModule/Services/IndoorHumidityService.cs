using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models;
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories;

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Services
{
    public class IndoorHumidityService
    {
        private readonly IndoorHumidityRepository repository;

        public IndoorHumidityService(IndoorHumidityRepository repository)
        {
            this.repository = repository;
        }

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

        public bool SaveMeasurement(IndoorHumidity measurement)
        {
            if (!IsValid(measurement))
                return false;

            repository.Save(measurement);
            return true;
        }

        public IndoorHumidity? GetLatestMeasurement()
        {
            return repository.GetLatestMeasurement();
        }

        public IReadOnlyList<IndoorHumidity> GetAllMeasurements()
        {
            return repository.GetAllMeasurements();
        }
    }
}
