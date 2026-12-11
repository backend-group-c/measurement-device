using MeasurementDevice.Api.Modules.IndoorHumidityModule.Models; //Hämtar modellen som beskriver en luftfuktighetsmätning
using MeasurementDevice.Api.Modules.IndoorHumidityModule.Repositories; //Hämtar repository som hanterar datalagring och hämtning av mätningar

namespace MeasurementDevice.Api.Modules.IndoorHumidityModule.Services //Anger namnområdet för IndoorHumidityService som innehåller affärslogik och validering av mätningar
{
    public class IndoorHumidityService //Innehåller logik och regler för luftfuktighetsmätningar
    {
        private readonly IndoorHumidityRepository repository; //Referens till repository som används för att spara och hämta mätningar

        public IndoorHumidityService(IndoorHumidityRepository repository) //Tar emot repository genom dependency injection och tilldelar det till det privata fältet
        {
            this.repository = repository; //Kopplar repository till serviceklassen
        }

        public bool IsValid(IndoorHumidity measurement) //Kontrollerar om en mätning följer de definerade reglerna
        {
            if (measurement == null) //Kontrollerar om mätningen är null
                return false; //Om mätningen är null, returnera false

            if (string.IsNullOrWhiteSpace(measurement.DeviceID)) //Kontrollerar om DeviceID är null, tom eller innehåller endast whitespace
                return false; //Om DeviceID är ogiltigt, returnera false

            if (measurement.Type != "humidity") //Kontrollerar om typen av mätning är "humidity"
                return false; //Om typen inte är "humidity", returnera false

            if (measurement.Value < 0 || measurement.Value > 100) //Kontrollerar om värdet är mellan 0 och 100
                return false; //Om värdet är utanför intervallet, returnera false

            if (measurement.Unit != "%") //Kontrollerar om enheten är "%"
                return false; //Om enheten inte är "%", returnera false

            if (measurement.Timestamp == default) //Kontrollerar om tidsstämpeln är standardvärdet (default)
                return false; //Om tidsstämpeln är default, returnera false

            return true; //Om alla kontroller passerar, returnera true
        }

        public bool SaveMeasurement(IndoorHumidity measurement) //Sparar en mätning om den är giltig
        {
            if (!IsValid(measurement)) //Kontrollerar om mätningen är giltig genom att anropa IsValid-metoden
                return false; //Om mätningen inte är giltig, returnera false

            repository.Save(measurement); //Om mätningen är giltig, spara den i repositoryt
            return true; //Returnera true för att indikera att mätningen har sparats korrekt
        }

        public IndoorHumidity? GetLatestMeasurement() //Hämtar den senaste luftfuktighetsmätningen från repository
        {
            return repository.GetLatestMeasurement(); //Returnerar den senaste mätningen från repositoryt
        }

        public IReadOnlyList<IndoorHumidity> GetAllMeasurements() //Hämtar alla luftfuktighetsmätningar från repository
        {
            return repository.GetAllMeasurements(); //Returnerar samtliga mätningar från repositoryt som en read-only lista
        }
    }
}
