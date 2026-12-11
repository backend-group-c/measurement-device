using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models;


namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories;

public class IndoorHumidityRepository
{
    private readonly List<IndoorHumidity> measurements = new();

    public void Save(IndoorHumidity measurement)
    {
        measurements.Add(measurement);
    }

    public IndoorHumidity? GetLatestMeasurement()
    {
        return measurements
            .OrderByDescending(m => m.Timestamp)
            .FirstOrDefault();
    }

    public IReadOnlyList<IndoorHumidity> GetAllMeasurements()
    {
        return measurements.ToList();
    }
}