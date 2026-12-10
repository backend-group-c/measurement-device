
using MeasurementDevice.Api.Modules.OutsideTemperatureModule.Model;

namespace MeasurementDevice.Api.Modules.OutsideTemperatureModule.Repositories;

public class OutsideTemperatureRepository
{
    private OutdoorTemperature? latestMeasurement;

    public void Save(OutdoorTemperature measurement)
    {
        latestMeasurement = measurement;
    }

    public OutdoorTemperature? GetLatest()
    {
        return latestMeasurement;
    }
}
