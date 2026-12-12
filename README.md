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

## Status

Uppgiften görs i två delar. **Ingen kod skrivs i Del A.**

- **Del A – Förstå kunden** (deadline 6 dec): företaget, kundfrågor, use cases, user stories,
  missbruksberättelser, design/prototyp, teknisk plan, GitHub Project. *Klar.*
- **Del B – Bygg och leverera** (deadline 13 dec): .NET 10 Web API + EF Core + React, inloggning
  och roller, tester, CI och driftsatt app. *Pågår.*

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
| [docs/board/](docs/board/) | Skärmdumpar/export av GitHub Project-vyerna |

## Kod (Del B)

| Del | Teknik | Kom igång |
|-----|--------|-----------|
| [backend/](backend/) | ASP.NET Core Web API (.NET 10), EF Core, Identity + JWT | [backend/README.md](backend/README.md) |
| [frontend/](frontend/) | React 19 + TypeScript (Vite) | [frontend/README.md](frontend/README.md) |

## Länkar

- **GitHub Project:** https://github.com/users/Haval-Jalal/projects/8
- **Klickbar prototyp:** https://claude.ai/artifact/1FhxpKRSAQP8SLGT4v7FJY (källa: [`prototype/index.html`](prototype/index.html))

## Planerad teknik (Del B)

ASP.NET Core (Identity + roller + JWT), databas via EF Core, troligen React-frontend. Hemligheter hålls
utanför repot (user-secrets lokalt, miljövariabler/valv i drift).

## Tidslinje

| Datum | Milstolpe |
|-------|-----------|
| 30 nov | Valt case (Plejd) ✔ |
| 2 dec | Kundfrågor inlämnade ✔ |
| 3 dec | Kunden svarar ✔ |
| **6 dec** | **Del A lämnas in** |
| **13 dec** | **Del B lämnas in** |
