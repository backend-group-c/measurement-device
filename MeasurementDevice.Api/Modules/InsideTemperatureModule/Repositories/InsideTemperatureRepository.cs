using MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Repositories;

public class InsideTemperatureRepository
{
    private InsideTemperature? latestMeasurement;

    public void Save(InsideTemperature measurement)
    {
        latestMeasurement = measurement;
    }

    public InsideTemperature? GetLatest()
    {
        return latestMeasurement;
    }
}