# Kundfrågor och svar

Max 10 numrerade frågor till kunden (Alex, chef för installatörssupport). Inlämnade 2 dec,
besvarade 3 dec. Svaren nedan är det som styr Del A.

| # | Fråga | Kundens svar |
|---|-------|--------------|
| 1 | Hör varje elektriker till ett bestämt installationsföretag, eller loggar de in bara som sig själva? | Varje elektriker hör till ett installationsföretag. |
| 2 | Ska en elektriker se bara sina egna rapporter, medan support och kvalitet ser alla? | Elektrikern ser **sitt företags** rapporter. Support och kvalitet ser alla. |
| 3 | Kan en elektriker rapportera på vilken installation som helst, eller bara sina egna jobb? | Bara installationer som **företaget** har registrerat. |
| 4 | Hur känner vi igen en installation utan adress – ett referensnummer? Och finns installationerna redan eller skapas de vid rapporten? | Ett **alias** som elektrikern väljer (t.ex. "Villa Ekbacken") + ett **referensnummer från systemet**. Elektrikern skapar installationen första gången, med **byggnadstyp**, **ungefärlig yta** och **produkter (modell + firmware)**. |
| 5 | Ska man välja produkt ur en färdig lista (artikelnummer), eller skriva fritt? Kan det vara flera produkter? | **Ur en lista.** Det kan vara flera produkter i en installation. |
| 6 | Vilka statusar ska en rapport ha? Jag tänkte Ny → Hanteras → Avslutad – saknas något? | Lägg till **Väntar på elektriker**, när supporten behöver svar. |
| 7 | Hur vill ni räkna ett "sparat återbesök" – t.ex. att support markerar "löst på distans"? | Ja: supporten väljer **"Löst på distans"** när de avslutar. |
| 8 | Ska elektrikern bekräfta om de ändå var tvungna att åka ut? | Ja, gärna: elektrikern kan svara **"Jag behövde ändå åka ut" inom 7 dagar**. Då räknas det inte som undvikt. **"Bra att ha".** |
| 9 | Ska en rapport ha en prioritet så support ser vad som är akut? | **Ingen prioritet** i första versionen. Support vill se **äldsta öppna ärendet först**, och **"slutkund påverkad"** ska synas. |
| 10 | Om vi inte hinner allt – vad är viktigast: rapportera, supportens hantering, eller statistiken? | **Rapportera och supportens hantering.** Statistiken kommer sist. |

## Konsekvenser för lösningen

- **Team/behörighet:** elektriker är knuten till ett företag; ser hela företagets rapporter. Support och kvalitet ser alla.
- **Installation** ägs av företaget och skapas av elektrikern med metadata (alias, referensnr, byggnadstyp, yta, produkter).
- **Produkter** väljs ur katalog; flera per installation; modell + firmware.
- **Status:** Ny → Hanteras → Väntar på elektriker → Avslutad.
- **Nyckeltal "sparat återbesök":** support sätter utfall "Löst på distans" vid avslut. Elektrikern kan inom 7 dagar flagga "åkte ändå ut" → räknas ej (bra att ha).
- **Ingen prioritet** v1; istället flaggan "slutkund påverkad" + sortering äldsta öppna först.
- **MVP-ordning (Del B):** 1) rapportera, 2) supporthantering, 3) statistik.
