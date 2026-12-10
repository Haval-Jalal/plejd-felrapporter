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

- **Del A – Förstå kunden** (deadline 6 dec): kundfrågor, use cases, user stories, missbruksberättelser,
  skisser, klickbar prototyp, teknisk plan, GitHub Project. *Pågår.*
- **Del B – Bygg och leverera** (deadline 13 dec): bygg lösningen och driftsätt den. *Ej påbörjad.*

## Dokumentation (Del A)

| Dokument | Innehåll |
|----------|----------|
| [docs/01-kundfragor.md](docs/01-kundfragor.md) | De 10 frågorna + kundens svar |
| [docs/02-use-cases.md](docs/02-use-cases.md) | Use cases för de centrala flödena |
| [docs/03-user-stories.md](docs/03-user-stories.md) | User stories per roll med acceptanskriterier |
| [docs/04-missbruksberattelser.md](docs/04-missbruksberattelser.md) | Missbruksberättelser (hot & motåtgärder) |
| [docs/05-teknisk-plan.md](docs/05-teknisk-plan.md) | Stack, arkitektur, datamodell, nyckeltal, drift |
| [docs/06-skisser-prototyp.md](docs/06-skisser-prototyp.md) | Skisser och länk till klickbar prototyp |

Se även [AI-logg.md](AI-logg.md) – hur AI-verktyg använts i arbetet.

## Länkar

- **GitHub Project (Kanban):** https://github.com/users/Haval-Jalal/projects/8 (export i [`board/board.md`](board/board.md))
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
