# Teknisk plan

Hur lösningen är tänkt att byggas i Del B. Bygger på [use casen](03-use-cases.md),
[user stories](04-user-stories.md) och [kundens svar](02-kundfragor.md).

## 1. Översikt

En webbapp med tre roller (elektriker, support, kvalitet). Frontend pratar med ett ASP.NET Core-API
över HTTP. Autentisering sker med **JWT** – efter login får klienten en token som skickas med varje anrop.
Behörighet styrs av **roll** och **företag** som ligger i tokenens signerade claims.

```
[ Klient (React) ]  --HTTP + JWT-->  [ ASP.NET Core API ]  --EF Core-->  [ Databas ]
                                           |
                                     Identity (login, roller, hashade lösenord)
```

## 2. Teknikval

| Lager | Val |
|-------|-----|
| Backend | ASP.NET Core Web API (.NET) |
| Autentisering | ASP.NET Core Identity + JWT Bearer |
| Data | EF Core (SQLite i utveckling, SQL Server i drift) |
| Frontend | React |
| Hemligheter | user-secrets lokalt, miljövariabel i drift |
| Säkerhetskontroll | Gitleaks (inga hemligheter i repot) |

## 3. Datamodell

```mermaid
erDiagram
    FORETAG ||--o{ ANVANDARE : "har (elektriker)"
    FORETAG ||--o{ INSTALLATION : "ager"
    ANVANDARE ||--o{ INSTALLATION : "skapar"
    INSTALLATION ||--o{ INSTALLATIONPRODUKT : "innehaller"
    PRODUKT ||--o{ INSTALLATIONPRODUKT : "forekommer i"
    INSTALLATION ||--o{ FELRAPPORT : "har"
    FELRAPPORT ||--o{ RAPPORTPRODUKT : "galler"
    INSTALLATIONPRODUKT ||--o{ RAPPORTPRODUKT : "refereras av"
    FELRAPPORT ||--o{ RAPPORTMEDDELANDE : "har"
    ANVANDARE ||--o{ FELRAPPORT : "skapar"

    FORETAG {
        int Id
        string Namn
    }
    ANVANDARE {
        string Id
        string Email
        string Roll
        int FForetagId "null for support/kvalitet"
    }
    INSTALLATION {
        int Id
        string Alias
        string Referensnummer "systemgenererat, unikt"
        string Byggnadstyp
        int UngefarligYta
        int ForetagId
    }
    PRODUKT {
        int Id
        string Modell
        string Artikelnummer
        bool Flaggad "kvalitet, UC9"
        string FlaggNotering "null"
    }
    INSTALLATIONPRODUKT {
        int Id
        int InstallationId
        int ProduktId
        string Firmware
    }
    FELRAPPORT {
        int Id
        int InstallationId
        string Beskrivning
        string Status "Ny/Hanteras/VantarPaElektriker/Avslutad"
        bool SlutkundPaverkad
        string Utfall "LostPaDistans/Produktbyte/AterbesokKravdes, null tills avslutad"
        bool ElektrikerAkteAndaUt
        datetime Skapad
        datetime Avslutad "null tills avslutad; styr 30-dagars ateroppning"
    }
    RAPPORTPRODUKT {
        int Id
        int FelrapportId
        int InstallationProduktId
    }
    RAPPORTMEDDELANDE {
        int Id
        int FelrapportId
        string ForfattareId
        string Text
        datetime Skapad
    }
```

**Noteringar:**
- **Elektriker** tillhör ett **företag**; support och kvalitet gör det inte (de ser alla). Därför är `ForetagId` på användaren tomt för dem.
- **Produkt** är en katalog man väljer ur. **Firmware** sätts per installation (i `INSTALLATIONPRODUKT`), eftersom samma modell kan ha olika firmware i olika installationer. Kvalitet kan **flagga** en produkt (`Flaggad` + `FlaggNotering`, UC9).
- En **felrapport** knyts till den/de produkter felet gäller via `RAPPORTPRODUKT`. **Produkten pekas ut av support** under hanteringen (UC3) – elektrikern anger den inte vid rapport. Kvalitetsstatistiken aggregerar per produkt.
- **Återöppning:** ett **Avslutat** ärende kan gå tillbaka till **Hanteras** inom **30 dagar** (räknat från `Avslutad`); därefter är det låst. Utfallet nollställs vid återöppning och sätts på nytt vid nästa avslut.
- **RAPPORTMEDDELANDE** bär frågan/svaret i flödet *Väntar på elektriker* (UC3 / US-2.5, US-3.3).

## 4. Statusflöde för en felrapport

```mermaid
stateDiagram-v2
    [*] --> Ny
    Ny --> Hanteras
    Hanteras --> VantarPaElektriker
    VantarPaElektriker --> Hanteras
    Hanteras --> Avslutad
    Avslutad --> Hanteras : återöppna ≤ 30 dgr (UC8)
    Avslutad --> [*]
```

Vid **Avslutad** sätter support ett **utfall** (Löst på distans / Produktbyte / Återbesök krävdes). "Löst på distans" = undvikt återbesök. Ett avslutat ärende kan **återöppnas inom 30 dagar** (UC8).

## 5. Roller och behörighet

- Vid login utfärdas en **JWT** med claims: `sub` (användar-id), `role`, och `company` (företags-id, för elektriker).
- Endpoints skyddas med `[Authorize]` och rollkrav (`[Authorize(Roles = "...")]`).
- **Dataåtkomst härleds från token, aldrig från klienten:**
  - Elektriker: alla frågor filtreras på `company`-claimet → ser bara sitt företag.
  - Support och kvalitet: ser alla företag.
- Detta stänger X-Team-hålet: team/roll är nu något **servern skrivit under**, inte ett påstående klienten skickar.

### Behörighetsmatris

Vad varje roll får göra och vilken data den ser. Allt som inte är tillåtet ger **401** (ej inloggad),
**403** (fel roll) eller **404** (finns, men inte för dig).

| Åtgärd / data | Elektriker | Support | Kvalitet |
|---------------|:----------:|:-------:|:--------:|
| Logga in | ✅ | ✅ | ✅ |
| Skapa installation (US-2.1) | ✅ eget företag | ❌ | ❌ |
| Skapa felrapport (US-2.2) | ✅ eget företag | ❌ | ❌ |
| Se felrapporter (US-2.3/US-3.1) | ✅ **bara eget företag** | ✅ alla | ✅ alla |
| Svara i tråd (US-2.5/US-3.3) | ✅ eget företag | ✅ alla | ❌ |
| Ändra status (US-3.2) | ❌ | ✅ | ❌ |
| Peka ut produkt på rapport (US-3.5) | ❌ | ✅ | ❌ |
| Avsluta + sätta utfall, inkl. Produktbyte (US-3.4) | ❌ | ✅ | ❌ |
| Återöppna avslutad rapport ≤30 dgr (US-3.6) | ❌ | ✅ | ❌ |
| Flagga "åkte ändå ut" (US-2.6) | ✅ egen rapport, ≤7 dgr | ❌ | ❌ |
| Se statistik, modell + firmware (US-4.1/US-4.2) | ❌ | ❌ | ✅ alla |
| Flagga produkt (US-4.3) | ❌ | ❌ | ✅ |

**Dataavgränsning:** elektrikerns alla frågor filtreras på `company`-claimet. En elektriker som begär
en annan firmas rapport får 404 (MB-1); manipulerat företags-id i body ignoreras (MB-2).

## 6. Mätvärden

Två mätvärden visar om lösningen hjälper kunden (mäts på riktigt i Del B och redovisas i README):

**Mätvärde 1 – Sparade återbesök** (US-4.2)
```
sparade återbesök (period) =
    antal felrapporter där Utfall = "Löst på distans"
    OCH ElektrikerAkteAndaUt = false
    (avslutade inom perioden)
```
Elektrikerns flagga (US-2.6) kan sättas inom 7 dagar och drar då bort rapporten från undvikna återbesök.

> **Avgränsning i Del B:** US-2.6 (7-dagarsflaggan) är prioriterad **Could** och byggdes inte. Den
> implementerade beräkningen räknar därför `Utfall = "Löst på distans"` rakt av, utan `ElektrikerAkteAndaUt`-
> villkoret. Se README för det faktiska måttet.

**Mätvärde 2 – Återkommande produkter** (US-4.1)
```
återkommande produkter (period) =
    antal felrapporter grupperat per produkt (modell + firmware)
    (sorterat fallande)
```
Produkten är den **support pekat ut** (UC3), vilket ger renare data än om elektrikern gissat. Visar
kvalitetsavdelningen vilka produkter (modell/firmware) som oftast förekommer i felrapporter; kvalitet kan
**flagga** en produkt (US-4.3) så att den lyfts.

## 7. API (översikt)

| Metod & endpoint | Story | Roll |
|------------------|-------|------|
| `POST /api/auth/login` | US-1.1 | alla |
| `POST /api/installations` | US-2.1 | Elektriker |
| `GET /api/installations` | US-2.1, US-2.2 | Elektriker (eget företag) |
| `POST /api/reports` | US-2.2 | Elektriker |
| `GET /api/reports` | US-2.3, US-3.1 | Elektriker (eget företag) · Support/Kvalitet (alla) |
| `GET /api/reports/{id}` | US-2.4, US-3.2 | enligt behörighet |
| `POST /api/reports/{id}/messages` | US-2.5, US-3.3 | Elektriker · Support |
| `PATCH /api/reports/{id}/status` | US-3.2 | Support |
| `PATCH /api/reports/{id}/product` | US-3.5 | Support (pekar ut produkt) |
| `POST /api/reports/{id}/close` | US-3.4 | Support (utfall inkl. Produktbyte) |
| `POST /api/reports/{id}/reopen` | US-3.6 | Support (≤30 dgr) |
| `POST /api/reports/{id}/still-visited` | US-2.6 | Elektriker (inom 7 dgr) |
| `GET /api/stats/products` | US-4.1 | Kvalitet (modell + firmware) |
| `GET /api/stats/saved-visits` | US-4.2 | Kvalitet |
| `POST /api/products/{id}/flag` | US-4.3 | Kvalitet |

## 8. Säkerhet och hemligheter

- Lösenord hashas av Identity (**PBKDF2 + salt**), lagras aldrig i klartext.
- **Lockout** efter 5 misslyckade login; login svarar **401** lika oavsett om e-post eller lösenord var fel.
- JWT: kort livslängd (~15 min), `ValidateLifetime`, `ValidateIssuer`/`ValidateAudience`.
- Signeringsnyckeln (≥ 32 byte) i **user-secrets / miljövariabel**, aldrig i repot. **Gitleaks** i bygget. Appen **vägrar starta utan nyckel** (`ValidateOnStart`).

## 9. Drift

Preliminärt (detaljeras i Del B): API + databas driftsätts hos en molnleverantör, hemligheter sätts som
**miljövariabler** i driftmiljön. Migrationer körs vid deploy.
