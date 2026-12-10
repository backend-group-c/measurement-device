using MeasurementDevice.Api.Modules.IndoorHuminityModule.Models;

namespace MeasurementDevice.Api.Modules.IndoorHuminityModule.Repositories;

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