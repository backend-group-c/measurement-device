using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;

public class InsideTemperatureRepository
{
    private readonly List<InsideTemperature> measurements = new();

    public void Save(InsideTemperature measurement)
    {
        measurements.Add(measurement);
    }

    public IReadOnlyList<InsideTemperature> GetAll()
    {
        return measurements;
    }

    public InsideTemperature? GetLatest()
    {
        return measurements.OrderByDescending(x => x.Timestamp).FirstOrDefault();
    }


    public bool TryGetLatest(out InsideTemperature measurement)
    {
        if (measurements.Count == 0)
        {
            measurement = null!;
            return false;
        }

        measurement = measurements.Last();
        return true;
    }
}