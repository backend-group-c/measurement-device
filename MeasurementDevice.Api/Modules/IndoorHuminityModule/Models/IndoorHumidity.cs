namespace MeasurementDevice.Api.Modules.IndoorHuminityModule.Models;

public class IndoorHumidity
{
    public string DeviceID { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public double Value { get; set; }
    public string unit { get; set; } = string.Empty;
    public DateTimeOffset Timestamp { get; set; }
}



