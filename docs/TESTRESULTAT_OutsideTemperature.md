# Testdokumentation – Outside Temperature

## Testinformation

- **Projekt:** Measurement Device
- **Testare:** Debjani Paul
- **Testdatum:** 2026-12-18
- **Ansvarsområde:** Outside Temperature
- **Programmeringsspråk:** C#
- **Testverktyg:** Postman
- **Testmetod:** Manuell testning

## Syfte

Syftet med testningen var att kontrollera att API:et
accepterar giltiga temperaturmätningar utomhus och
nekar mätningar med felaktig temperaturenhet.

## OT-01 – Giltig utomhustemperatur

**Testteknik:** Positiv testning

### Förutsättningar

- API:et är startat i Visual Studio.
- Postman är öppet.

### Teststeg

1. Skapa ett POST-anrop i Postman.
2. Ange adressen:
   `https://localhost:7060/api/measurements/outside/temperature`
3. Klicka på Body.
4. Välj raw och JSON.
5. Ange följande testdata:

```json
{
  "deviceId": "sensor-01",
  "type": "temperature",
  "location": "outside",
  "value": 15.0,
  "unit": "°C",
  "timestamp": "2026-12-18T12:00:00+01:00"
}
```

6. Klicka på Send.
7. Kontrollera statuskoden och svarsmeddelandet.

### Testresultat

| Information | Resultat |
| --- | --- |
| Testdata | 15 °C |
| Förväntat resultat | 200 OK |
| Faktiskt resultat | 200 OK |
| Svarsmeddelande | Outdoor temperature measurement received successfully. |
| Svarstid | 112 ms |
| Status | PASS |

## OT-02 – Felaktig temperaturenhet

**Testteknik:** Negativ testning

### Förutsättningar

- API:et är startat i Visual Studio.
- Postman är öppet.

### Teststeg

1. Använd samma POST-anrop som i OT-01.
2. Ändra temperaturenheten från °C till °F.
3. Behåll övriga uppgifter oförändrade.
4. Använd följande testdata:

```json
{
  "deviceId": "sensor-01",
  "type": "temperature",
  "location": "outside",
  "value": 15.0,
  "unit": "°F",
  "timestamp": "2026-12-18T12:00:00+01:00"
}
```

5. Klicka på Send.
6. Kontrollera statuskoden och felmeddelandet.

### Testresultat

| Information | Resultat |
| --- | --- |
| Testdata | 15 °F |
| Förväntat resultat | 400 Bad Request |
| Faktiskt resultat | 400 Bad Request |
| Felmeddelande | Invalid temperature measurement. |
| Svarstid | 10 ms |
| Status | PASS |

## Sammanfattning

| Resultat | Antal |
| --- | --- |
| Genomförda testfall | 2 |
| Godkända | 2 |
| Underkända | 0 |
| Andel godkända testfall | 100 % |

## Slutsats

Båda testfallen blev godkända. API:et accepterade
temperaturmätningen med Celsius och nekade
temperaturmätningen med Fahrenheit.

De faktiska resultaten stämde överens med de
förväntade resultaten.
