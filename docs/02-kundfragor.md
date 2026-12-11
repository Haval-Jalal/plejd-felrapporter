# Kundfrågor och svar

Max 10 numrerade frågor till kunden (Alex, chef för installatörssupport i caset). Inlämnade 2 dec,
besvarade 3 dec. Kolumnen längst till höger visar **vad varje svar ändrade** i lösningen.

| # | Fråga | Kundens svar | Vad svaret ändrade |
|---|-------|--------------|--------------------|
| 1 | Hör varje elektriker till ett bestämt installationsföretag, eller loggar de in bara som sig själva? | Varje elektriker hör till ett installationsföretag. | Datamodell: **Användare** knyts till ett **Företag**; roll + företag styr åtkomst (A1). |
| 2 | Ska en elektriker se bara sina egna rapporter, medan support och kvalitet ser alla? | Elektrikern ser **sitt företags** rapporter. Support och kvalitet ser alla. | Behörighetsmatris: elektrikerns frågor filtreras på företag; support/kvalitet ser allt. |
| 3 | Kan en elektriker rapportera på vilken installation som helst, eller bara sina egna jobb? | Bara installationer som **företaget** har registrerat. | **Ägarskapskontroll** vid rapport; grund för missbruksberättelse MB-2. |
| 4 | Hur känner vi igen en installation utan adress – ett referensnummer? Och finns installationerna redan eller skapas de vid rapporten? | Ett **alias** (t.ex. "Villa Ekbacken") + ett **referensnummer från systemet**. Elektrikern skapar installationen med **byggnadstyp**, **yta** och **produkter**. | **Installation**-entitet med alias, systemgenererat referensnr, byggnadstyp, yta; skapas i UC1. |
| 5 | Väljer man produkt ur en lista? Och när en rapport skrivs – pekar elektrikern ut vilken produkt som krånglar, eller gör supporten det? | **Ur en lista** (flera produkter per installation). Elektrikern **väljer installationen** och beskriver felet men **pekar inte ut produkten** – ofta vet hen inte vilken enhet som felar. **Supporten pekar ut produkten** under hanteringen. | **Produkt**-katalog + **InstallationProdukt** (firmware per installation). **RapportProdukt sätts av support** vid hantering, inte av elektrikern vid rapport (UC2/UC3). Ger renare underlag för mätvärde 2. |
| 6 | Vilka statusar ska en rapport ha (Ny → Hanteras → Avslutad)? Kan ett avslutat ärende tas upp igen? | Lägg till **Väntar på elektriker**. Ett **avslutat ärende kan återöppnas inom 30 dagar** om samma fel kommer tillbaka. | Fjärde status **Väntar på elektriker**; **RapportMeddelande** för fråga/svar. Statusflödet tillåter **Avslutad → Hanteras inom 30 dagar** (därefter låst). |
| 7 | Hur vill ni räkna ett "sparat återbesök", och vilka utfall kan ett avslut ha? | Supporten sätter ett **utfall** vid avslut: **"Löst på distans"**, **"Produktbyte"** (en produkt byttes) eller **"Återbesök krävdes"**. "Löst på distans" = sparat återbesök. | **Utfall**-fält med tre värden (inkl. **Produktbyte**); "Löst på distans" blir **mätvärde 1**. Produktbyte knyts till produkten → underlag för kvalitet. |
| 8 | Ska elektrikern bekräfta om de ändå var tvungna att åka ut? | Ja: elektrikern kan svara **"Jag behövde ändå åka ut" inom 7 dagar**. **"Bra att ha".** | Flaggan **ElektrikerAkteAndaUt** justerar mätvärdet; prioriteras **Could** (MoSCoW). |
| 9 | Ska en rapport ha en prioritet så support ser vad som är akut? | **Ingen prioritet** i v1. Support vill se **äldsta öppna först**, och **"slutkund påverkad"** ska synas. | Ingen prioritetsnivå byggs; istället sortering **äldsta öppna först** + flaggan **SlutkundPaverkad**. |
| 10 | Om vi inte hinner allt – vad är viktigast: rapportera, supportens hantering, eller statistiken? | **Rapportera och supportens hantering.** Statistiken sist. | MoSCoW: rapportering + supporthantering + inloggning = **Must**; statistik = **Should**. |

## Sammanfattning: konsekvenser för lösningen

- **Team/behörighet:** elektriker är knuten till ett företag och ser hela företagets rapporter. Support och kvalitet ser alla.
- **Installation** ägs av företaget och skapas av elektrikern med metadata (alias, referensnr, byggnadstyp, yta, produkter).
- **Produkter** väljs ur katalog; flera per installation; firmware per installation.
- **Produkt pekas ut av support:** elektrikern rapporterar på *installationen* och beskriver felet; **supporten anger vilken produkt** som felade under hantering/avslut.
- **Status:** Ny → Hanteras → Väntar på elektriker → Avslutad. Ett avslutat ärende kan **återöppnas inom 30 dagar**.
- **Mätvärde 1 "sparat återbesök":** support sätter utfall **"Löst på distans"** (av utfallen Löst på distans / Produktbyte / Återbesök krävdes) vid avslut; elektrikern kan inom 7 dagar flagga "åkte ändå ut" → räknas ej.
- **Mätvärde 2 "återkommande produkter":** antal felrapporter per produkt (produkten som support pekat ut).
- **Kvalitet** ser **modell och firmware** per felrapport och kan **flagga en produkt** (t.ex. "under utredning") så att den lyfts i statistiken.
- **Ingen prioritet** v1; istället flaggan "slutkund påverkad" + sortering äldsta öppna först.
- **MoSCoW / MVP-ordning (Del B):** Must = rapportera + supporthantering + inloggning; Should = statistik; Could = 7-dagarsflaggan.
