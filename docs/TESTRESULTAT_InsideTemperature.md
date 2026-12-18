# Testdokumentation – Inside Temperature

## Testinformation

- **Projekt:** Measurement Device
- **Testare:** Imen Dadi
- **Ansvarsområde:** Inside Temperature
- **Programmeringsspråk:** C#
- **Testverktyg:** Postman
- **Testmetod:** Manuell testning

## Syfte

Syftet med testningen var att kontrollera att API:et
accepterar giltiga temperaturmätningar och nekar
ogiltiga temperaturmätningar enligt kraven.

## Testresultat

| Test-ID | IT-01 | IT-02 |
| --- | --- | --- |
| Testfall | Giltig temperatur | Ogiltig temperatur |
| Testteknik | Positiv testning | Negativ testning |
| Metod | POST | POST |
| Testdata | 22,5 °C | -5 °C |
| Förväntat resultat | 200 OK | 400 Bad Request |
| Faktiskt resultat | 200 OK | 400 Bad Request |
| Status | PASS | PASS |

## Sammanfattning

- Antal dokumenterade testfall: 2
- Godkända: 2
- Underkända: 0

## Slutsats

Båda testfallen blev godkända. API:et accepterade den
giltiga temperaturmätningen och nekade den ogiltiga
temperaturmätningen.

De faktiska resultaten stämde överens med de
förväntade resultaten.
