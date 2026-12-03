# Teknisk plan

## Stack (preliminär)

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Auth:** ASP.NET Core Identity (hashade lösenord), JWT med roll + team-claim, 401 vid ändrad/utgången token
- **Data:** EF Core
- **Frontend:** troligen React
- **Hemligheter:** user-secrets lokalt, miljövariabel/valv i drift – aldrig i repot (verifieras med Gitleaks)

## Arkitektur

_Skiss över lager (API, tjänstelager, datalager) och hur team/roll-behörighet genomsyrar anropen. Fylls i._

## Nyckeltalet "sparat återbesök"

Måttet är kontrafaktiskt – besöket uteblev. Fångas via **utfall** på en avslutad rapport
("löst på distans" vs "återbesök krävdes"). Exakt definition bekräftas av kundsvar (fråga 7–8).

## Drift

_Driftsättning (host, databas, miljövariabler) planeras i Del B._

_Detaljeras efter kundsvar 3 dec._
