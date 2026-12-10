using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models;

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories;

public class IndoorHumidityRepository
{
    private IndoorHumidity? latestmeasurement;

    public void Save(IndoorHumidity measurement)
    {
        latestmeasurement = measurement;
    }

    public IndoorHumidity GetLatestMeasurement()
    {
        return latestmeasurement;
    }
}