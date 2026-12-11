# Plejd Felrapporter – Backend (Del B)

Web-API för att hantera felrapporter från installatörer, så att Plejds support kan lösa fel
på distans och minska antalet kostsamma återbesök. Kvalitetsavdelningen kan följa upp
återkommande produkter.

## Arkitektur

Lagerindelad .NET 10-lösning:

| Projekt | Ansvar |
|---|---|
| `Plejd.Domain` | Domänmodell och affärsregler (t.ex. felrapportens statusflöde som invarianter). Inga beroenden utåt. |
| `Plejd.Infrastructure` | EF Core (datalager), ASP.NET Identity, JWT-utfärdande, seed. |
| `Plejd.Api` | HTTP-API: controllers, autentisering/auktorisering, felhantering. |
| `Plejd.Tests` | Enhetstester (domänregler, token) och integrationstester (WebApplicationFactory). |

Databas: **SQLite** lokalt/i test, **PostgreSQL** i drift (väljs via `Database:Provider`).

## Köra lokalt (utveckling, SQLite)

JWT-nyckeln ligger aldrig i repot. Sätt den som user-secret (en gång):

```bash
dotnet user-secrets --project Plejd.Api set "Jwt:Key" "<egen slumpsträng, minst 32 tecken>"
```

Starta API:t (databas och demodata skapas automatiskt vid uppstart):

```bash
dotnet run --project Plejd.Api
```

OpenAPI-dokumentationen finns på `/openapi/v1.json` i utvecklingsläge. Hälsokoll: `GET /health`.

> Appen vägrar starta om `Jwt:Key` saknas eller är för kort (valideras vid uppstart).

## Köra med Docker (API + PostgreSQL)

```bash
cp .env.example .env        # sätt JWT_KEY i .env
docker compose up --build
```

API:t svarar på `http://localhost:8080`.

## Testkonton

Alla demokonton har lösenordet `Test1234!` (seedas endast för demo).

| Roll | E-post |
|---|---|
| Elektriker (Elbolaget AB) | `anna@elbolaget.se` |
| Elektriker (El & VVS i Väst) | `bjorn@elvvs.se` |
| Support | `support@plejd.se` |
| Kvalitet | `kvalitet@plejd.se` |

Logga in via `POST /api/auth/login` med `{ "email": "...", "password": "Test1234!" }`.
Svaret innehåller en JWT som skickas som `Authorization: Bearer <token>`.

## Köra tester

```bash
dotnet test
```

## Säkerhet (urval)

- Lösenord hashas av ASP.NET Identity (PBKDF2). Inloggning låser kontot efter 5 misslyckade försök.
- Fel e-post och fel lösenord ger samma 401 – avslöjar inte om ett konto finns.
- JWT signeras (HMAC-SHA256) och valideras på issuer, audience, livslängd och signatur.
- Inga hemligheter i repot: nyckeln sätts via user-secrets (lokalt) eller miljövariabel (drift).
  CI kör `gitleaks` för att fånga läckta hemligheter.

## Drift (Render)

`render.yaml` beskriver webbtjänst + hanterad PostgreSQL. JWT-nyckeln genereras av Render,
databasanslutningen injiceras från den hanterade databasen. Migreringar körs automatiskt
vid uppstart.
