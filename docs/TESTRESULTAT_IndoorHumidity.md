# Testdokumentation – Indoor Humidity
 
## Testinformation
 
- **Projekt:** Measurement Device
- **Testare:** Johan Axelsson
- **Testdatum:** 2026-12-18
- **Ansvarsområde:** Indoor Humidity
- **Programmeringsspråk:** C#
- **Testverktyg:** Postman
- **Testmetod:** Manuell testning
 
## Syfte
 
Syftet med testningen var att kontrollera att API:et
nekar ogiltiga luftfuktighetsmätningar och att
mäthistoriken kan hämtas.
 
## IH-01 – Ogiltig luftfuktighet
 
**Testteknik:** Negativ testning
 
### Förutsättningar
 
- API:et är startat i Visual Studio.
- Postman är öppet.
 
### Teststeg
 
1. Skapa ett POST-anrop i Postman.
2. Ange adressen:
   `https://localhost:7060/api/indoor-humidity/`
3. Klicka på Body.
4. Välj raw och JSON.
5. Ange följande testdata:
 
```json
{
  "deviceID": "SENSOR002",
  "type": "humidity",
  "location": "Indoor",
  "value": 125.0,
  "unit": "%",
  "timestamp": "2026-12-18T12:05:00+01:00"
}
```
 
6. Klicka på Send.
7. Kontrollera statuskoden.
 
### Testresultat
 
| Information | Resultat |
| --- | --- |
| Testdata | 125 % |
| Förväntat resultat | 400 Bad Request |
| Faktiskt resultat | 400 Bad Request |
| Status | PASS |
 
## IH-02 – Kontrollera mäthistorik
 
**Testteknik:** Funktionell testning
 
### Förutsättningar
 
- API:et är startat i Visual Studio.
- Postman är öppet.
 
### Teststeg
 
1. Skapa ett POST-anrop i Postman.
2. Ange adressen:
   `https://localhost:7060/api/indoor-humidity/`
3. Klicka på Body.
4. Välj raw och JSON.
5. Ange följande testdata:
 
```json
{
  "deviceID": "SENSOR001",
  "type": "humidity",
  "location": "Indoor",
  "value": 45.5,
  "unit": "%",
  "timestamp": "2026-12-18T12:00:00+01:00"
}
```
 
6. Klicka på Send.
7. Skapa ett GET-anrop till samma adress.
8. Klicka på Send.
9. Kontrollera statuskoden och mäthistoriken.
 
### Testresultat
 
| Information | Resultat |
| --- | --- |
| Testdata | 45,5 % |
| Förväntat resultat GET | 200 OK |
| Faktiskt resultat GET | 200 OK |
| Status | PASS |
 
## Sammanfattning
 
| Resultat | Antal |
| --- | --- |
| Genomförda testfall | 2 |
| Godkända | 2 |
| Underkända | 0 |
| Andel godkända testfall | 100 % |
 
## Slutsats
 
Båda testfallen fick förväntad statuskod.
API:et nekade den ogiltiga luftfuktighetsmätningen
och anropet för att hämta mäthistoriken lyckades.
 
De faktiska statuskoderna stämde överens med
de förväntade resultaten.
