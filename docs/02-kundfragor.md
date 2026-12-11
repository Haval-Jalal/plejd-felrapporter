# Kundfrågor och svar

Max 10 numrerade frågor till kunden (Alex, chef för installatörssupport i caset). Inlämnade 2 dec,
besvarade 3 dec. Kolumnen längst till höger visar **vad varje svar ändrade** i lösningen.

| # | Fråga | Kundens svar | Vad svaret ändrade |
|---|-------|--------------|--------------------|
| 1 | Hör varje elektriker till ett bestämt installationsföretag, eller loggar de in bara som sig själva? | Varje elektriker hör till ett installationsföretag. | Datamodell: **Användare** knyts till ett **Företag**; roll + företag styr åtkomst (A1). |
| 2 | Ska en elektriker se bara sina egna rapporter, medan support och kvalitet ser alla? | Elektrikern ser **sitt företags** rapporter. Support och kvalitet ser alla. | Behörighetsmatris: elektrikerns frågor filtreras på företag; support/kvalitet ser allt. |
| 3 | Kan en elektriker rapportera på vilken installation som helst, eller bara sina egna jobb? | Bara installationer som **företaget** har registrerat. | **Ägarskapskontroll** vid rapport; grund för missbruksberättelse MB-2. |
| 4 | Hur känner vi igen en installation utan adress – ett referensnummer? Och finns installationerna redan eller skapas de vid rapporten? | Ett **alias** (t.ex. "Villa Ekbacken") + ett **referensnummer från systemet**. Elektrikern skapar installationen med **byggnadstyp**, **yta** och **produkter**. | **Installation**-entitet med alias, systemgenererat referensnr, byggnadstyp, yta; skapas i UC1. |
| 5 | Ska man välja produkt ur en färdig lista, eller skriva fritt? Kan det vara flera produkter? | **Ur en lista.** Flera produkter per installation. | **Produkt**-katalog + kopplingstabell **InstallationProdukt** (många per installation); firmware per installation. |
| 6 | Vilka statusar ska en rapport ha? Ny → Hanteras → Avslutad – saknas något? | Lägg till **Väntar på elektriker**. | Statusflödet fick en fjärde status; **RapportMeddelande** för supportens fråga och elektrikerns svar. |
| 7 | Hur vill ni räkna ett "sparat återbesök" – t.ex. att support markerar "löst på distans"? | Ja: supporten väljer **"Löst på distans"** vid avslut. | **Utfall**-fält på rapporten; blir **mätvärde 1** (sparade återbesök). |
| 8 | Ska elektrikern bekräfta om de ändå var tvungna att åka ut? | Ja: elektrikern kan svara **"Jag behövde ändå åka ut" inom 7 dagar**. **"Bra att ha".** | Flaggan **ElektrikerAkteAndaUt** justerar mätvärdet; prioriteras **Could** (MoSCoW). |
| 9 | Ska en rapport ha en prioritet så support ser vad som är akut? | **Ingen prioritet** i v1. Support vill se **äldsta öppna först**, och **"slutkund påverkad"** ska synas. | Ingen prioritetsnivå byggs; istället sortering **äldsta öppna först** + flaggan **SlutkundPaverkad**. |
| 10 | Om vi inte hinner allt – vad är viktigast: rapportera, supportens hantering, eller statistiken? | **Rapportera och supportens hantering.** Statistiken sist. | MoSCoW: rapportering + supporthantering + inloggning = **Must**; statistik = **Should**. |

## Sammanfattning: konsekvenser för lösningen

- **Team/behörighet:** elektriker är knuten till ett företag och ser hela företagets rapporter. Support och kvalitet ser alla.
- **Installation** ägs av företaget och skapas av elektrikern med metadata (alias, referensnr, byggnadstyp, yta, produkter).
- **Produkter** väljs ur katalog; flera per installation; firmware per installation.
- **Status:** Ny → Hanteras → Väntar på elektriker → Avslutad.
- **Mätvärde 1 "sparat återbesök":** support sätter utfall "Löst på distans" vid avslut; elektrikern kan inom 7 dagar flagga "åkte ändå ut" → räknas ej.
- **Mätvärde 2 "återkommande produkter":** antal felrapporter per produkt.
- **Ingen prioritet** v1; istället flaggan "slutkund påverkad" + sortering äldsta öppna först.
- **MoSCoW / MVP-ordning (Del B):** Must = rapportera + supporthantering + inloggning; Should = statistik; Could = 7-dagarsflaggan.
