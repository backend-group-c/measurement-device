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

## IT-01 – Giltig temperatur

**Testteknik:** Positiv testning

### Förutsättningar

- API:et är startat.
- Postman är öppet.

### Teststeg

1. Skapa ett POST-anrop i Postman.
2. Ange endpoint:
   `/api/measurements/inside/temperature`
3. Välj Body.
4. Välj raw och JSON.
5. Ange giltiga uppgifter för mätningen.
6. Ange value till 22.5.
7. Ange unit till °C.
8. Klicka på Send.
9. Kontrollera statuskoden i svaret.

### Testresultat

| Information | Resultat |
| --- | --- |
| Testdata | 22,5 °C |
| Förväntat resultat | 200 OK |
| Faktiskt resultat | 200 OK |
| Status | PASS |

## IT-02 – Ogiltig temperatur

**Testteknik:** Negativ testning

### Förutsättningar

- API:et är startat.
- Postman är öppet.

### Teststeg

1. Skapa ett POST-anrop i Postman.
2. Ange endpoint:
   `/api/measurements/inside/temperature`
3. Välj Body.
4. Välj raw och JSON.
5. Ange giltiga uppgifter för mätningen.
6. Ändra value till -5.
7. Behåll övriga uppgifter oförändrade.
8. Klicka på Send.
9. Kontrollera statuskoden i svaret.

### Testresultat

| Information | Resultat |
| --- | --- |
| Testdata | -5 °C |
| Förväntat resultat | 400 Bad Request |
| Faktiskt resultat | 400 Bad Request |
| Status | PASS |

## Sammanfattning

| Resultat | Antal |
| --- | --- |
| Dokumenterade testfall | 2 |
| Godkända | 2 |
| Underkända | 0 |

## Slutsats

Båda testfallen blev godkända. API:et accepterade
den giltiga temperaturmätningen och nekade den
ogiltiga temperaturmätningen.

De faktiska resultaten stämde överens med de
förväntade resultaten.
