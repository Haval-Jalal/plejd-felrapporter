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
|  # 1042  Villa Ekbacken   Ny             2 dgr              |
|  # 1039  BRF Sjövik       Hanteras       4 dgr              |
|  # 1030  Villa Ek         Väntar på dig! 6 dgr              |
|  # 1021  Kontor Nord      Avslutad       8 dgr              |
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
| Felbeskrivning                               |
|   [ Dimmern slår ifrån efter någon minut.. ] |
|                                              |
| [x] Slutkund påverkad                        |
|                                              |
|            [ Avbryt ]   [ Skicka ]           |
| (Vilken produkt som felar pekar support ut)  |
+----------------------------------------------+
```
Elektrikern väljer **installationen** och beskriver felet – supporten pekar ut produkten (US-3.5).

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
|  Ålder  #     Företag        Installation    Status    Slutkund  |
|  8 dgr  1030  Elbolaget AB   Villa Ek        Väntar    ⚠ Påverkad|
|  6 dgr  1041  El & VVS       BRF Sjövik       Hanteras          |
|  5 dgr  1050  Elbolaget AB   Villa Nord       Ny       ⚠ Påverkad|
|  2 dgr  1058  Kraftkonsult   Kontor Syd       Ny               |
+------------------------------------------------------------------+
```
Sorterat med äldsta öppna först. "⚠ Påverkad" = slutkund påverkad.

### Ärendedetalj (support) `US-3.2` `US-3.3` `US-3.4` `US-3.5` `US-3.6`
```
+------------------------------------------------------------------+
| Rapport #1050 · Elbolaget AB · Villa Nord                        |
|------------------------------------------------------------------|
| Beskrivning: Motorn för solskyddet svarar inte.  Slutkund: Ja   |
|------------------------------------------------------------------|
| Status: [ Ny v ]  ->  ( Hanteras / Väntar på elektriker )        |
|                                                                  |
| Felande produkt (peka ut)  [ MOT-01 (fw 1.1.0)   v ]            |
|                                                                  |
| Meddelande till elektriker                                       |
|   [ Vilken firmware sitter på motorn?            ]  [ Skicka ]   |
|                                                                  |
| [ Avsluta ärende ]                                               |
|    Utfall: ( ) Löst på distans ( ) Produktbyte ( ) Återbesök    |
|                                                                  |
| (Avslutad? [ Återöppna ] syns i 30 dagar efter avslut)          |
+------------------------------------------------------------------+
```
Support **pekar ut den felande produkten** (US-3.5), väljer utfall inkl. **Produktbyte**, och kan
**återöppna** ett avslutat ärende inom 30 dagar (US-3.6).

---

## Kvalitet

### Statistik `US-4.1` `US-4.2` `US-4.3`
```
+------------------------------------------------------------------+
| Plejd · Kvalitet                                    [Logga ut]   |
|------------------------------------------------------------------|
| Period: [ Senaste 90 dagar v ]                                   |
|                                                                  |
| Sparade återbesök:   42                                          |
|   (Löst på distans 47  −  Åkte ändå ut 5)                        |
|                                                                  |
| Återkommande produkter (modell · firmware · antal)   [Flagga]   |
|   DIM-02   fw 1.4.2  ######################  24  🚩 under utredn.|
|   DIM-02   fw 1.3.0  ####  4                      [ Flagga ]     |
|   RELE-01  fw 2.0.0  ################  16         [ Flagga ]     |
|   MOT-01   fw 1.1.0  #########  9                 [ Flagga ]     |
+------------------------------------------------------------------+
```
Kvalitet ser alla företag, **modell + firmware** per rad, och kan **flagga en produkt** (US-4.3).

---

## Klickbar prototyp

Den klickbara prototypen är byggd från skisserna ovan:
- **Live:** https://claude.ai/artifact/1FhxpKRSAQP8SLGT4v7FJY
- **Källkod:** [`prototype/index.html`](../../prototype/index.html)
