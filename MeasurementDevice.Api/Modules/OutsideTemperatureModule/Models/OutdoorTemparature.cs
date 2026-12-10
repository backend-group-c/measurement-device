namespace MeasurementDevice.Api.Modules.OutsideTemperatureModule.Model;

public class OutdoorTemperature
{
    public string? DeviceId { get; set; }
    public string? Type { get; set; }
    public string? Location { get; set; }
    public double? Value { get; set; }
    public string? Unit { get; set; }
    public string? Timestamp { get; set; }
}