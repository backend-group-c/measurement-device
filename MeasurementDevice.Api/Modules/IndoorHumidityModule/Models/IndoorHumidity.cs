using System.ComponentModel.DataAnnotations;

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Models;

public class IndoorHumidity
{
    [Required(ErrorMessage = "DeviceID is Required")]
    public string DeviceID { get; set; } = string.Empty;

    public string Type { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Value is Required")]
    [Range(0, 100, ErrorMessage = "Value must be between 0 and 100")]

    public double Value { get; set; }
    [Required(ErrorMessage = "Unit is Required")]
    [RegularExpression("^%$", ErrorMessage = "Unit must be %")]

    public string Unit { get; set; } = string.Empty;
    [Required(ErrorMessage = "Timestamp is Required")]

    public DateTimeOffset Timestamp { get; set; }
}



