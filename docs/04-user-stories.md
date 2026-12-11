# User stories

Härledda ur [use casen](03-use-cases.md) och kundens svar ([02-kundfragor.md](02-kundfragor.md)).
Format: _Som &lt;roll&gt; vill jag &lt;mål&gt; så att &lt;nytta&gt;_, med acceptanskriterier i Given/When/Then.

**Prioritet** (enligt kundens svar på fråga 10 och 8):
- **P1** – Rapportering, supporthantering och inloggning/behörighet (viktigast).
- **P2** – Statistik (kommer sist).
- **Bra att ha** – elektrikerns 7-dagarsbekräftelse.

Varje story blir ett issue i GitHub Project (label: roll + prioritet).

---

## Elektriker

### E1 – Registrera installation `P1` (UC1)
Som elektriker vill jag registrera en installation (alias, byggnadstyp, ungefärlig yta, produkter) så att jag kan rapportera fel på den.
- **Given** inloggad elektriker, **when** jag skapar en installation med alias och minst en produkt (modell + firmware), **then** sparas den med ett systemgenererat referensnummer och knyts till mitt företag.
- **Given** att alias eller produkt saknas, **when** jag försöker spara, **then** får jag ett valideringsfel och inget sparas.

### E2 – Rapportera fel `P1` (UC2)
Som elektriker vill jag rapportera ett fel på en av företagets installationer och ange berörda produkter så att support kan hjälpa innan ett återbesök.
- **Given** en installation som tillhör mitt företag, **when** jag skapar en rapport med felbeskrivning, valda produkter och flaggan "slutkund påverkad", **then** skapas rapporten med status **Ny**.
- **Given** en installation som inte tillhör mitt företag, **when** jag försöker rapportera på den, **then** nekas jag.

### E3 – Se företagets rapporter `P1` (UC2, UC7)
Som elektriker vill jag se mitt företags rapporter och deras status så att jag vet vad som händer.
- **Given** inloggad elektriker, **when** jag öppnar rapportlistan, **then** ser jag mitt företags rapporter men inte andra företags.

### E4 – Svara support `P1` (UC3)
Som elektriker vill jag svara när en rapport står i "Väntar på elektriker" så att support kan gå vidare.
- **Given** en rapport i status **Väntar på elektriker**, **when** jag svarar, **then** återgår rapporten till **Hanteras**.

### E5 – Bekräfta att besök ändå behövdes `Bra att ha` (UC5)
Som elektriker vill jag inom 7 dagar kunna svara "Jag behövde ändå åka ut" så att statistiken blir rättvisande.
- **Given** en rapport avslutad som "Löst på distans" för mindre än 7 dagar sedan, **when** jag markerar "behövde ändå åka ut", **then** räknas den **inte** som undvikt återbesök.
- **Given** att mer än 7 dagar har gått, **when** jag öppnar rapporten, **then** är möjligheten stängd.

---

## Support

### S1 – Prioritera kön `P1` (UC3)
Som support vill jag se öppna ärenden med äldsta först och se "slutkund påverkad" så att jag tar rätt ärende först.
- **Given** flera öppna ärenden, **when** jag öppnar kön, **then** sorteras de med **äldsta öppna först** och flaggan **"slutkund påverkad"** syns på varje ärende.

### S2 – Driva ärende `P1` (UC3)
Som support vill jag ändra ett ärendes status så att den speglar var ärendet står.
- **Given** ett ärende i status Ny, **when** jag börjar arbeta, **then** kan jag sätta **Hanteras**.
- **Given** att jag behöver svar, **when** jag ställer en fråga, **then** kan jag sätta **Väntar på elektriker**.

### S3 – Avsluta med utfall `P1` (UC4)
Som support vill jag avsluta ett ärende och välja utfall så att vi kan mäta undvikna återbesök.
- **Given** ett ärende under hantering, **when** jag avslutar och väljer **"Löst på distans"**, **then** sätts status **Avslutad** och utfallet registreras som undvikt återbesök.
- **Given** att ett återbesök krävdes, **when** jag avslutar, **then** kan jag välja det utfallet istället.

---

## Kvalitet

### K1 – Återkommande produkter `P2` (UC6)
Som kvalitet vill jag se antal felrapporter per produkt så att jag hittar produkter som återkommer.
- **Given** felrapporter kopplade till produkter, **when** jag öppnar statistiken, **then** ser jag antal rapporter per produkt, över alla företag.

### K2 – Sparade återbesök `P2` (UC6)
Som kvalitet vill jag se antal sparade återbesök så att vi vet nyttan med systemet.
- **Given** avslutade rapporter, **when** jag öppnar statistiken, **then** visas antal "Löst på distans" minus de som elektriker flaggat "åkte ändå ut" (E5).

---

## Gemensamt (inloggning & behörighet)

### A1 – Logga in och se bara rätt data `P1` (UC7)
Som användare vill jag logga in och bara se den data min roll tillåter så att teamens data hålls åtskild.
- **Given** fel e-post eller fel lösenord, **when** jag loggar in, **then** får jag **401** – samma svar oavsett vilket som var fel.
- **Given** inloggad användare, **when** jag använder systemet, **then** ser elektriker sitt företags data medan support och kvalitet ser alla.
- **Given** ingen token, en ändrad token eller en utgången token, **when** jag anropar API:t, **then** får jag **401**.
