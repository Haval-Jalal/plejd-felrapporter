# Teknisk plan

Stack, arkitektur, datamodell, hur nyckeltalet fångas, och drift.

## Stack (preliminär)

- **Backend:** ASP.NET Core Web API (.NET)
- **Auth:** ASP.NET Core Identity (hashade lösenord), JWT med roll + team-claim
- **Data:** EF Core
- **Frontend:** troligen React
- **Hemligheter:** user-secrets lokalt, miljövariabel/valv i drift – aldrig i repot (Gitleaks)

## Datamodell

_Entiteter och relationer. Låses efter kundsvar._

## Nyckeltalet "sparat återbesök"

_Kontrafaktiskt mått – fångas via utfall på en avslutad rapport._

## Arkitektur

_Fylls i._

## Drift

_Planeras i Del B._

_Detaljeras efter use cases + user stories._
