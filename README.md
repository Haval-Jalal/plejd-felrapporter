# Plejd – Felrapporter från installatörer och återbesök

> Kunskapskontroll 1 · Objektorienterad programmering, avancerad (OPAV) · NBI/HAK
> Individuell inlämning. Fiktivt case inspirerat av ett riktigt företag, byggt på offentlig information.

## Om caset

Plejd säljer trådlös styrning av belysning, värme och solskydd via elgrossister till elektriker.
Elektrikerna är Plejds viktigaste kunder. När en installation inte beter sig som den ska ringer de
supporten, och ibland måste de åka tillbaka till slutkunden – ett **återbesök** som kostar tid och förtroende.

Systemet ska låta elektrikern **rapportera ett problem på en specifik installation** så att Plejd kan
hjälpa till *innan* någon kör ut, mäta **hur många återbesök som sparas**, och låta kvalitetsavdelningen se
**om vissa produkter återkommer** i felrapporterna.

## Roller

| Roll | Gör i systemet |
|------|----------------|
| **Elektriker** | Skapar installationer och felrapporter, ser hela sitt företags rapporter |
| **Support** | Hanterar inkomna rapporter, löser på distans, sätter utfall |
| **Kvalitet** | Ser statistik: återkommande produkter, sparade återbesök |

## Mätvärden

Två mätvärden visar om lösningen hjälper kunden. Båda beräknas på riktig data i backend och visas i
kvalitetsvyn (logga in som `kvalitet@plejd.se`). De räknas över **alla företag**.

### 1. Sparade återbesök (US-4.2)

Antal avslutade ärenden med utfallet **"Löst på distans"** – alltså återbesök som undvikits tack vare
att support kunde hjälpa på distans.

```
sparade återbesök = antal felrapporter där utfall = "Löst på distans"
```

- **Källa:** `GET /api/stats/saved-visits` → visas som nyckeltal i kvalitetsvyn.
- **Avgränsning:** elektrikerns flagga *"åkte ändå ut"* (US-2.6) ingår inte i Del B, så måttet räknar
  "Löst på distans" rakt av. Flaggan skulle annars dra bort rapporter som ändå krävde ett återbesök.

### 2. Återkommande produkter (US-4.1)

Antal felrapporter per produkt (**modell + firmware**), sorterat fallande, så kvalitetsavdelningen ser
vilka produkter som oftast återkommer i felrapporterna.

```
återkommande produkter = antal felrapporter grupperat per (modell + firmware), fallande
```

- **Källa:** `GET /api/stats/products` → visas som tabell med stapel per rad i kvalitetsvyn.
- **Datakvalitet:** produkten är den **support pekat ut** (US-3.5), inte elektrikerns gissning, vilket ger
  renare statistik.

## Status

Uppgiften görs i två delar. **Ingen kod skrivs i Del A.**

- **Del A – Förstå kunden** (deadline 6 dec): företaget, kundfrågor, use cases, user stories,
  missbruksberättelser, design/prototyp, teknisk plan, GitHub Project. *Klar.*
- **Del B – Bygg och leverera** (deadline 13 dec): .NET 10 Web API + EF Core + React, inloggning
  och roller, tester, CI, Docker och säkerhetsgenomgång. *Byggd; driftsättning och demovideo återstår.*

## Dokumentation (Del A)

| Dokument | Innehåll |
|----------|----------|
| [docs/01-foretaget.md](docs/01-foretaget.md) | Företaget, intressenter, personas, problem & scope |
| [docs/02-kundfragor.md](docs/02-kundfragor.md) | De 10 frågorna, kundens svar och vad varje svar ändrade |
| [docs/03-use-cases.md](docs/03-use-cases.md) | Use case-diagram + use cases för de centrala flödena |
| [docs/04-user-stories.md](docs/04-user-stories.md) | User stories (MoSCoW) + missbruksberättelser |
| [docs/05-design/](docs/05-design/) | Skisser/wireframes och länk till klickbar prototyp |
| [docs/06-teknisk-plan.md](docs/06-teknisk-plan.md) | Domänmodell, arkitektur, API, behörighetsmatris, mätvärden |
| [docs/ai-logg.md](docs/ai-logg.md) | Hur AI-verktyg använts och vad som ändrades |
| [docs/board/](docs/board/) | Skärmdumpar av GitHub Project-vyerna per inlämning ([del-a/](docs/board/del-a/), [del-b/](docs/board/del-b/)) |
| [docs/sakerhet.md](docs/sakerhet.md) | Säkerhetsgenomgång (curl mot matris + missbruksberättelser), fynd och åtgärder |
| [docs/reflektion.md](docs/reflektion.md) | Reflektion: designbeslut, vad kundsvaren ändrade, avvägningar, nästa version |

## Kod (Del B)

| Del | Teknik | Kom igång |
|-----|--------|-----------|
| [backend/](backend/) | ASP.NET Core Web API (.NET 10), EF Core, Identity + JWT | [backend/README.md](backend/README.md) |
| [frontend/](frontend/) | React 19 + TypeScript (Vite) | [frontend/README.md](frontend/README.md) |

## Kom igång

Tre sätt att köra lösningen. Fullständiga instruktioner finns i [backend/README.md](backend/README.md) och
[frontend/README.md](frontend/README.md).

**Allt i Docker (API + PostgreSQL):**
```bash
cp .env.example .env            # sätt JWT_KEY (minst 32 tecken)
docker compose up --build       # API på http://localhost:8080
```

**Backend lokalt (.NET 10):**
```bash
cd backend
dotnet user-secrets --project Plejd.Api set "Jwt:Key" "<egen slumpsträng, minst 32 tecken>"
dotnet run --project Plejd.Api  # API på http://localhost:5091
```

**Frontend lokalt (Node 22):**
```bash
cd frontend
npm install
cp .env.example .env            # VITE_API_BASE_URL mot API:t
npm run dev                     # app på http://localhost:5173
```

## Testkonton

Alla demokonton har lösenordet `Test1234!` (seedas endast för demo).

| Roll | E-post |
|------|--------|
| Elektriker (Elbolaget AB) | `anna@elbolaget.se` |
| Elektriker (El & VVS i Väst) | `bjorn@elvvs.se` |
| Support | `support@plejd.se` |
| Kvalitet | `kvalitet@plejd.se` |

De två elektrikerna ligger på **olika företag** – logga in som båda för att se att elektrikern bara ser sitt
eget företags rapporter.

## Driftsättning

Appen driftsätts på **Render** via Blueprint ([`render.yaml`](render.yaml)): API:t som Docker-tjänst,
en PostgreSQL-databas och frontend som statisk sajt. EF Core-migreringarna körs vid uppstart.

**Continuous Delivery** sker från **GitHub Actions** ([`.github/workflows/cd.yml`](.github/workflows/cd.yml)):
när `CI` blivit grön på `main` anropar workflowen Renders deploy-hooks (lagrade som GitHub-secrets), så
driften alltid speglar senaste testade main.

## Länkar

- **GitHub Project:** https://github.com/users/Haval-Jalal/projects/8
- **Klickbar prototyp:** https://claude.ai/artifact/1FhxpKRSAQP8SLGT4v7FJY (källa: [`prototype/index.html`](prototype/index.html))
- **Driftsatt app:** https://plejd-web.onrender.com (API: https://plejd-api.onrender.com) · _gratisnivå – första anropet kan ta ~30 sek att vakna_
- **Demovideo:** https://drive.google.com/file/d/1Icf6WxZncZ15-qxFgTO9qnhVrRa40HqG/view?usp=sharing (≤5 min – huvudflöde per roll + nekad missbruksberättelse)

## Tidslinje

| Datum | Milstolpe |
|-------|-----------|
| 30 nov | Valt case (Plejd) ✔ |
| 2 dec | Kundfrågor inlämnade ✔ |
| 3 dec | Kunden svarar ✔ |
| **6 dec** | **Del A lämnas in** |
| **13 dec** | **Del B lämnas in** |
