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
        string Utfall "LostPaDistans/AterbesokKravdes, null tills avslutad"
        bool ElektrikerAkteAndaUt
        datetime Skapad
        datetime Avslutad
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
- **Produkt** är en katalog man väljer ur. **Firmware** sätts per installation (i `INSTALLATIONPRODUKT`), eftersom samma modell kan ha olika firmware i olika installationer.
- En **felrapport** gäller en eller flera av installationens produkter (`RAPPORTPRODUKT`). Kvalitetsstatistiken aggregerar dessa per produkt.
- **RAPPORTMEDDELANDE** bär frågan/svaret i flödet *Väntar på elektriker* (UC3 / story E4).

## 4. Statusflöde för en felrapport

```mermaid
stateDiagram-v2
    [*] --> Ny
    Ny --> Hanteras
    Hanteras --> VantarPaElektriker
    VantarPaElektriker --> Hanteras
    Hanteras --> Avslutad
    Avslutad --> [*]
```

Vid **Avslutad** sätter support ett **utfall**. "Löst på distans" = undvikt återbesök.

## 5. Roller och behörighet

- Vid login utfärdas en **JWT** med claims: `sub` (användar-id), `role`, och `company` (företags-id, för elektriker).
- Endpoints skyddas med `[Authorize]` och rollkrav (`[Authorize(Roles = "...")]`).
- **Dataåtkomst härleds från token, aldrig från klienten:**
  - Elektriker: alla frågor filtreras på `company`-claimet → ser bara sitt företag.
  - Support och kvalitet: ser alla företag.
- Detta stänger X-Team-hålet: team/roll är nu något **servern skrivit under**, inte ett påstående klienten skickar.

## 6. Nyckeltalet "sparat återbesök"

```
sparade återbesök (period) =
    antal felrapporter där Utfall = "Löst på distans"
    OCH ElektrikerAkteAndaUt = false
    (avslutade inom perioden)
```

Elektrikerns flagga (story E5) kan sättas inom 7 dagar och drar då bort rapporten från undvikna återbesök.

## 7. API (översikt)

| Metod & endpoint | Story | Roll |
|------------------|-------|------|
| `POST /api/auth/login` | A1 | alla |
| `POST /api/installations` | E1 | Elektriker |
| `GET /api/installations` | E1, E2 | Elektriker (eget företag) |
| `POST /api/reports` | E2 | Elektriker |
| `GET /api/reports` | E3, S1 | Elektriker (eget företag) · Support/Kvalitet (alla) |
| `GET /api/reports/{id}` | E3, S2 | enligt behörighet |
| `POST /api/reports/{id}/messages` | E4, S2 | Elektriker · Support |
| `PATCH /api/reports/{id}/status` | S2 | Support |
| `POST /api/reports/{id}/close` | S3 | Support |
| `POST /api/reports/{id}/still-visited` | E5 | Elektriker (inom 7 dgr) |
| `GET /api/stats/products` | K1 | Kvalitet |
| `GET /api/stats/saved-visits` | K2 | Kvalitet |

## 8. Säkerhet och hemligheter

- Lösenord hashas av Identity (**PBKDF2 + salt**), lagras aldrig i klartext.
- **Lockout** efter 5 misslyckade login; login svarar **401** lika oavsett om e-post eller lösenord var fel.
- JWT: kort livslängd (~15 min), `ValidateLifetime`, `ValidateIssuer`/`ValidateAudience`.
- Signeringsnyckeln (≥ 32 byte) i **user-secrets / miljövariabel**, aldrig i repot. **Gitleaks** i bygget. Appen **vägrar starta utan nyckel** (`ValidateOnStart`).

## 9. Drift

Preliminärt (detaljeras i Del B): API + databas driftsätts hos en molnleverantör, hemligheter sätts som
**miljövariabler** i driftmiljön. Migrationer körs vid deploy.
