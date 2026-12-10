using System.ComponentModel.DataAnnotations;

namespace MeasurementDevice.Api.Modules.InsideTemperatureModule.Models;

public class InsideTemperature
{
    [Required(ErrorMessage = "DeviceId is Required")]
    public string DeviceId { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Value is Required")]
    [Range(0, double.MaxValue, ErrorMessage = "Temperature value is out of range")]
    public required decimal Value { get; set; }

    [Required(ErrorMessage = "Unit is Required")]
    [RegularExpression("^°C$", ErrorMessage = "Unit must be °C")]
    public string Unit { get; set; } = string.Empty;

    [Required(ErrorMessage = "Timestamp is Required")]
    public required DateTimeOffset Timestamp { get; set; }
}