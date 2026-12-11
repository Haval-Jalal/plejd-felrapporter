# Skisser och klickbar prototyp

Wireframes (skisser) per roll för de centrala vyerna. Varje skiss anger vilka
[user stories](../04-user-stories.md) den täcker.

> **Klickbar prototyp:** ✅ klar. Interaktiv HTML-prototyp som bygger på skisserna nedan.
> - **Live (klickbar):** https://claude.ai/artifact/1FhxpKRSAQP8SLGT4v7FJY
> - **Källkod i repot:** [`prototype/index.html`](../../prototype/index.html)
>
> Byt roll högst upp (Inloggning · Elektriker · Support · Kvalitet) och klicka mellan skärmarna.

---

## Gemensamt

### Inloggning `US-1.1`
```
+------------------------------------------+
|                 Plejd                    |
|          Felrapportering                 |
|                                          |
|   E-post    [____________________]       |
|   Lösenord  [____________________]       |
|                                          |
|              [  Logga in  ]              |
|                                          |
|   (Fel e-post/lösenord: samma felruta)   |
+------------------------------------------+
```
Efter login dirigeras användaren till rätt startvy utifrån sin roll.

---

## Elektriker

### Rapportlista – företagets rapporter `US-2.3`
```
+--------------------------------------------------------------+
| Plejd · Elektriker            Företag: Elbolaget AB   [Logga ut]|
|--------------------------------------------------------------|
| [ + Ny rapport ]  [ + Ny installation ]                      |
|                                                              |
| Rapporter (hela företaget)                                   |
|  # 1042  Villa Ekbacken   DIM-02    Ny          2 dgr        |
|  # 1039  BRF Sjövik       RELE-01   Hanteras    4 dgr        |
|  # 1030  Villa Ek         DIM-02    Väntar på dig!  6 dgr     |
|  # 1021  Kontor Nord      MOT-01    Avslutad    8 dgr        |
+--------------------------------------------------------------+
```
"Väntar på dig" markerar rapporter i status *Väntar på elektriker*.

### Skapa installation `US-2.1`
```
+----------------------------------------------+
| Ny installation                              |
|----------------------------------------------|
| Alias          [ Villa Ekbacken          ]   |
| Byggnadstyp    [ Villa            v ]         |
| Ungefärlig yta [ 140 ] m2                     |
|                                              |
| Produkter                                    |
|  [ Modell: DIM-02   v ] Firmware [ 1.4.2 ] [x]|
|  [ Modell: RELE-01  v ] Firmware [ 2.0.0 ] [x]|
|  [ + Lägg till produkt ]                      |
|                                              |
|            [ Avbryt ]   [ Spara ]            |
| (Referensnummer skapas av systemet vid spara)|
+----------------------------------------------+
```

### Skapa rapport `US-2.2`
```
+----------------------------------------------+
| Ny felrapport                                |
|----------------------------------------------|
| Installation   [ Villa Ekbacken (REF-8842) v]|
| Berörda produkter                            |
|   [x] DIM-02 (fw 1.4.2)                       |
|   [ ] RELE-01 (fw 2.0.0)                      |
| Felbeskrivning                               |
|   [ Dimmern slår ifrån efter någon minut.. ] |
|                                              |
| [x] Slutkund påverkad                        |
|                                              |
|            [ Avbryt ]   [ Skicka ]           |
+----------------------------------------------+
```

### Rapportdetalj (elektriker) `US-2.4` `US-2.5` `US-2.6`
```
+----------------------------------------------+
| Rapport #1030 · Villa Ek · Status: Avslutad  |
|----------------------------------------------|
| Produkt: DIM-02 (fw 1.4.2)                   |
| Slutkund påverkad: Ja                         |
| Utfall: Löst på distans                      |
|----------------------------------------------|
| Meddelanden                                  |
|  Support: Testa att uppdatera firmware.      |
|  Du:      Klart, fungerar nu.                |
|                                              |
| [ Jag behövde ändå åka ut ]  (3 dgr kvar)    |
+----------------------------------------------+
```
Knappen "Jag behövde ändå åka ut" visas bara inom 7 dagar efter "Löst på distans".

---

## Support

### Kö – öppna ärenden `US-3.1`
```
+------------------------------------------------------------------+
| Plejd · Support                                     [Logga ut]   |
|------------------------------------------------------------------|
| Öppna ärenden (äldsta först)                                     |
|  Ålder  #     Företag        Produkt   Status     Slutkund       |
|  8 dgr  1030  Elbolaget AB   DIM-02    Väntar     ⚠ Påverkad     |
|  6 dgr  1041  El & VVS       RELE-01   Hanteras                  |
|  5 dgr  1050  Elbolaget AB   MOT-01    Ny         ⚠ Påverkad     |
|  2 dgr  1058  Kraftkonsult   DIM-02    Ny                        |
+------------------------------------------------------------------+
```
Sorterat med äldsta öppna först. "⚠ Påverkad" = slutkund påverkad.

### Ärendedetalj (support) `US-3.2` `US-3.3` `US-3.4`
```
+------------------------------------------------------------------+
| Rapport #1050 · Elbolaget AB · Villa Nord                        |
|------------------------------------------------------------------|
| Produkt: MOT-01 (fw 1.1.0)    Slutkund påverkad: Ja              |
| Beskrivning: Motorn för solskyddet svarar inte.                  |
|------------------------------------------------------------------|
| Status: [ Ny v ]  ->  ( Hanteras / Väntar på elektriker )        |
|                                                                  |
| Meddelande till elektriker                                       |
|   [ Vilken firmware sitter på motorn?            ]  [ Skicka ]   |
|                                                                  |
| [ Avsluta ärende ]                                               |
|    Utfall:  ( ) Löst på distans   ( ) Återbesök krävdes          |
+------------------------------------------------------------------+
```

---

## Kvalitet

### Statistik `US-4.1` `US-4.2`
```
+------------------------------------------------------------------+
| Plejd · Kvalitet                                    [Logga ut]   |
|------------------------------------------------------------------|
| Period: [ Senaste 90 dagar v ]                                   |
|                                                                  |
| Sparade återbesök:   42                                          |
|   (Löst på distans 47  −  Åkte ändå ut 5)                        |
|                                                                  |
| Återkommande produkter (antal felrapporter)                     |
|   DIM-02    ############################  28                     |
|   RELE-01   ################  16                                 |
|   MOT-01    #########  9                                         |
|   PWR-01    ####  4                                              |
+------------------------------------------------------------------+
```
Kvalitet ser alla företag.

---

## Klickbar prototyp

Den klickbara prototypen är byggd från skisserna ovan:
- **Live:** https://claude.ai/artifact/1FhxpKRSAQP8SLGT4v7FJY
- **Källkod:** [`prototype/index.html`](../../prototype/index.html)
