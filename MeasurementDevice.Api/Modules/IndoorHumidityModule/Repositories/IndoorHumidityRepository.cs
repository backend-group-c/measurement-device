using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models; //Hämtar modellen som beskriver en luftfuktighetsmätning


namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories; //Anger namnområdet för IndoorHumidityRepository som hanterar datalagring och hämtning av mätningar

public class IndoorHumidityRepository //Innehåller metoder för att spara och hämta luftfuktighetsmätningar från en datalagring (i detta fall en lista)
{
    private readonly List<IndoorHumidity> measurements = new(); //Skapar en lista som används för att lagra luftfuktighetsmätningar i minnet

    public void Save(IndoorHumidity measurement) //Tar emot en luftfuktighetsmätning för lagring
    {
        measurements.Add(measurement); //Lägger till mätningen i listan
    }

    public IndoorHumidity? GetLatestMeasurement() //Hämtar den senaste luftfuktighetsmätningen baserat på tidsstämpeln
    {
        return measurements 
            .OrderByDescending(m => m.Timestamp) //Sorterar mätningarna med den senaste tidsstämpeln först
            .FirstOrDefault(); //Returnerar den första (senaste) mätningen i den sorterade listan, eller null om listan är tom
    }

    public IReadOnlyList<IndoorHumidity> GetAllMeasurements() //Hämtar samtliga lagrade luftfuktighetsmätningar 
    {
        return measurements.ToList(); //Returnerar en kopia av listan med mätningar som en read-only lista så att orginalet inte kan ändras utanför repositoryt
    }
}