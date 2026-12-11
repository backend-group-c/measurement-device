using System.ComponentModel.DataAnnotations; //Hämtar attribut som används för att definiera valideringsregler för modellens egenskaper

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Models; //Anger namnområdet för IndoorHumidity-modellen som beskriver en luftfuktighetsmätning

public class IndoorHumidity //Definierar en modell som representerar en luftfuktighetsmätning med olika egenskaper och valideringsregler
{
    [Required(ErrorMessage = "DeviceID is Required")] //Anger att DeviceID är obligatoriskt och specificerar ett felmeddelande om det inte tillhandahålls
    public string DeviceID { get; set; } = string.Empty; //Lagrar ID för enheten som utförde mätningen, initialiseras som en tom sträng

    public string Type { get; set; } = string.Empty; //Lagrar typen av mätning, initialiseras som en tom sträng. I detta fall förväntas det vara "humidity"

    public string Location { get; set; } = string.Empty; //Lagrar platsen där mätningen utfördes, initialiseras som en tom sträng

    [Required(ErrorMessage = "Value is Required")] //Anger att Value är obligatoriskt och specificerar ett felmeddelande om det inte tillhandahålls
    [Range(0, 100, ErrorMessage = "Value must be between 0 and 100")] //Anger felmeddelande att värdet måste vara mellan 0 och 100

    public double Value { get; set; } //Lagrar själva luftfuktighetsvärdet, i detta fall som en double, vilket representerar procentuell luftfuktighet
    [Required(ErrorMessage = "Unit is Required")] //Kräver att en mätenhet anges
    [RegularExpression("^%$", ErrorMessage = "Unit must be %")] //Validerar att mätenheten är % med fellmedelande om det inte är korrekt

    public string Unit { get; set; } = string.Empty; //Lagrar mätenheten för mätvärdet (Luftfuktighet)
    [Required(ErrorMessage = "Timestamp is Required")] //Kräver att en tidsstämpel anges

    public DateTimeOffset Timestamp { get; set; } //Lagrar tidpunkten då mätningen utfördes, inklusive tidzon
}



