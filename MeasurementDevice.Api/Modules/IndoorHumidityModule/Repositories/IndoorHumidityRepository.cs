using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models;

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories;

public class IndoorHumidityRepository
{
    private IndoorHumidity latestmeasurment;

    public void Save(IndoorHumidity measurement)
    {
        latestmeasurment = measurement;
    }

    public IndoorHumidity GetLatestMeasurement()
    {
        return latestmeasurment;
    }
}