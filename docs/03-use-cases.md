# Use cases

De centrala flödena i systemet, i standardform. Aktörer, villkor och utfall följer kundens svar
(se [02-kundfragor.md](02-kundfragor.md)).

**Aktörer:** Elektriker, Support, Kvalitet.
**Statusar på en felrapport:** Ny → Hanteras → Väntar på elektriker → Avslutad.

## Use case-diagram

```mermaid
flowchart LR
    E([Elektriker])
    S([Support])
    K([Kvalitet])
    subgraph System["Plejd Felrapportering"]
      UC1((UC1 Skapa installation))
      UC2((UC2 Rapportera fel))
      UC3((UC3 Hantera felrapport))
      UC4((UC4 Avsluta med utfall))
      UC5((UC5 Bekräfta återbesök))
      UC6((UC6 Se statistik))
      UC7((UC7 Logga in))
    end
    E --> UC1
    E --> UC2
    E --> UC5
    E --> UC7
    S --> UC3
    S --> UC4
    S --> UC7
    K --> UC6
    K --> UC7
```

---

## UC1 – Skapa installation

- **Aktör:** Elektriker
- **Mål:** Registrera en installation så att den går att rapportera på.
- **Förvillkor:** Inloggad som elektriker, knuten till ett installationsföretag.
- **Huvudflöde:**
  1. Elektrikern väljer "Ny installation".
  2. Anger **alias** (t.ex. "Villa Ekbacken"), **byggnadstyp** och **ungefärlig yta**.
  3. Lägger till **en eller flera produkter** – väljer modell ur listan och anger firmware.
  4. Sparar.
  5. Systemet genererar ett **referensnummer** och knyter installationen till elektrikerns **företag**.
- **Alternativa flöden / undantag:**
  - 2a. Alias saknas → valideringsfel, installationen sparas inte.
  - 3a. Ingen produkt vald → valideringsfel (en installation ska ha minst en produkt).
- **Efterresultat:** Installationen finns, ägs av företaget och kan rapporteras på.

---

## UC2 – Rapportera fel på installation

- **Aktör:** Elektriker
- **Mål:** Anmäla ett problem så att support kan hjälpa innan ett återbesök behövs.
- **Förvillkor:** Inloggad som elektriker; installationen tillhör elektrikerns företag.
- **Huvudflöde:**
  1. Elektrikern väljer en installation bland **företagets** installationer.
  2. Väljer vilken/vilka **produkter** rapporten gäller (bland installationens produkter).
  3. Skriver en felbeskrivning.
  4. Markerar om **slutkund är påverkad** (ja/nej).
  5. Skickar rapporten → status **Ny**.
- **Alternativa flöden / undantag:**
  - 1a. Elektrikern försöker rapportera på en installation som inte är företagets → avvisas (ägarskapskontroll).
- **Efterresultat:** Rapporten finns i status Ny, synlig för företagets elektriker samt för support och kvalitet.

---

## UC3 – Hantera felrapport

- **Aktör:** Support
- **Mål:** Driva ett ärende framåt och lösa det på distans om möjligt.
- **Förvillkor:** Inloggad som support.
- **Huvudflöde:**
  1. Support öppnar kön, **sorterad med äldsta öppna ärende först**, där **"slutkund påverkad"** syns.
  2. Öppnar ett ärende och sätter status **Hanteras**.
  3. Utreder problemet.
  4. Vid behov av svar: sätter status **Väntar på elektriker** och ställer sin fråga.
  5. När elektrikern svarat återgår ärendet till **Hanteras**.
- **Alternativa flöden / undantag:**
  - 4a. Elektrikern svarar inte → ärendet ligger kvar i Väntar på elektriker.
- **Efterresultat:** Ärendet bearbetas och statusen speglar var det står.

---

## UC4 – Avsluta rapport med utfall

- **Aktör:** Support
- **Mål:** Avsluta ärendet och registrera om ett återbesök undveks.
- **Förvillkor:** Inloggad som support; ärendet är under hantering.
- **Huvudflöde:**
  1. När problemet är löst avslutar support ärendet.
  2. Väljer **utfall**: **"Löst på distans"** (= undvikt återbesök) eller annat utfall (t.ex. återbesök krävdes).
  3. Status sätts till **Avslutad**.
- **Efterresultat:** Utfallet är registrerat. "Löst på distans" bidrar till nyckeltalet *sparade återbesök* (se UC5 och UC6).

---

## UC5 – Elektriker bekräftar att besök ändå behövdes *(bra att ha)*

- **Aktör:** Elektriker
- **Mål:** Korrigera nyckeltalet när ett återbesök ändå blev av.
- **Förvillkor:** Rapporten är avslutad som "Löst på distans" och det har gått högst **7 dagar**.
- **Huvudflöde:**
  1. Elektrikern öppnar rapporten.
  2. Svarar **"Jag behövde ändå åka ut"**.
  3. Rapporten markeras så och räknas **inte** som undvikt återbesök.
- **Alternativa flöden / undantag:**
  - 1a. Mer än 7 dagar har gått → möjligheten är stängd.
- **Efterresultat:** Nyckeltalet *sparade återbesök* justeras.

---

## UC6 – Se statistik

- **Aktör:** Kvalitet
- **Mål:** Följa upp återkommande produkter och sparade återbesök.
- **Förvillkor:** Inloggad som kvalitet (ser alla företag).
- **Huvudflöde:**
  1. Kvalitet öppnar statistikvyn.
  2. Ser **återkommande produkter** i felrapporterna (antal per produkt).
  3. Ser **sparade återbesök** (antal "Löst på distans" minus de elektriker flaggat enligt UC5).
- **Efterresultat:** Underlag för kvalitetsarbetet.

---

## UC7 – Logga in och se bara rätt data

- **Aktör:** Elektriker, Support, Kvalitet
- **Mål:** Autentisera och få åtkomst enbart till tillåten data.
- **Förvillkor:** Användaren har ett konto.
- **Huvudflöde:**
  1. Användaren loggar in.
  2. Systemet utfärdar en token med **roll** och **företag**.
  3. Åtkomst styrs av rollen: elektriker ser sitt företags data, support och kvalitet ser alla.
- **Alternativa flöden / undantag:**
  - 1a. Fel e-post eller fel lösenord → **401** (samma svar oavsett vilket som var fel).
  - 2a. Ingen token, ändrad token eller utgången token → **401**.
- **Efterresultat:** Användaren ser bara den data rollen tillåter.
