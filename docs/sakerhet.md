# Säkerhetsgenomgång

Egen säkerhetsgenomgång av Plejd-API:t enligt *curl-metoden*: API:t startas lokalt och sonderas med
`curl` som olika roller, utan token och med manipulerad token, för att verifiera att behörighetsmatrisen
och missbruksberättelserna (MB-1–MB-9) faktiskt nekas. Nedan: metod, vad som testades med utfall, samt
**vad jag hittade och lagade**.

- **Miljö:** `dotnet run` lokalt (`http://localhost:5091`), SQLite med seedad testdata.
- **Testkonton:** `anna@elbolaget.se` (elektriker, företag A), `bjorn@elvvs.se` (elektriker, företag B),
  `support@plejd.se` (support), `kvalitet@plejd.se` (kvalitet). Lösenord: `Test1234!`.
- **Status:** matris och samtliga missbruksberättelser nekas korrekt. En härdningsbrist hittades och lagades
  (säkerhetsheaders, se [Fynd och åtgärder](#fynd-och-åtgärder)).

## Inbyggda skydd

| Skydd | Hur |
|-------|-----|
| **Autentisering** | JWT Bearer. Signatur, utgivare, publik och livslängd valideras (`ValidateIssuerSigningKey`, `ValidateIssuer`, `ValidateAudience`, `ValidateLifetime`). |
| **Roller** | `[Authorize(Roles = …)]` per endpoint; rollen läses ur signerade claims, aldrig från klienten. |
| **Företagsavgränsning** | Företaget härleds ur JWT:n och alla frågor filtreras på det; andra företags resurser ger 404 (avslöjar inte att de finns). |
| **Lösenord** | ASP.NET Identity, PBKDF2 + salt. Aldrig i klartext. |
| **Brute force** | Identity-lockout: konto låses efter 5 misslyckade försök i 15 min. Neutralt 401 oavsett om e-post eller lösenord var fel. |
| **Felhantering** | `ProblemDetails` (RFC 9110). Stacktrace visas aldrig i produktion. |
| **CORS** | Begränsad till konfigurerade origins (default `http://localhost:5173`), inte `AllowAnyOrigin`. |
| **Hemligheter** | JWT-nyckel via user-secrets/miljövariabel, aldrig i repot. Gitleaks körs i CI (`secrets-scan`). |

## Genomgång (curl)

Varje rad kördes mot det körande API:t. "Utfall" är det observerade svaret.

### Behörighetsmatris

| Test | Kommando (förkortat) | Förväntat | Utfall |
|------|----------------------|-----------|--------|
| Utan token | `GET /api/reports` | 401 | **401** ✅ |
| Elektriker → support-endpoint | `PATCH /api/reports/1/status` (annas token) | 403 | **403** ✅ |
| Elektriker → kvalitet-endpoint | `GET /api/stats/products` (annas token) | 403 | **403** ✅ |

### Missbruksberättelser

| Nr | Test | Kommando (förkortat) | Förväntat | Utfall |
|----|------|----------------------|-----------|--------|
| **MB-1** | Läsa annat företags rapport | björn `GET /api/reports/1` (annas rapport) | 404 | **404** ✅ |
| **MB-1** | Lista läcker inte andra företag | björn `GET /api/reports` | bara egna | **bara #4** ✅ |
| **MB-2** | Manipulera företags-id i body | anna `POST /api/installations` med `foretagId:99999` | knyts till eget företag | **foretagId=1** ✅ |
| **MB-2** | Rapportera mot annat företags installation | anna `POST /api/reports` mot björns installation | 404 | **404** ✅ |
| **MB-3** | Förfalska roll i token | annas token med payload ändrad till `role:Support` → `GET /api/stats/products` | 401 | **401** ✅ |
| **MB-4** | Ogiltig/stulen token | `GET /api/me` med påhittad token | 401 | **401** ✅ |
| **MB-5** | Neutralt inloggningssvar | fel lösenord vs okänd e-post | samma 401 | **401 / 401** ✅ |
| **MB-6** | Elektriker fifflar med statistiken | anna `POST /api/reports/1/close` (sätta utfall) | 403 | **403** ✅ |
| **MB-6** | — även peka ut produkt | anna `PATCH /api/reports/1/product` | 403 | **403** ✅ |
| **MB-7** | Nå API:t förbi klienten | `GET /api/stats/products` utan token | 401 | **401** ✅ |

MB-3 testades genom att avkoda annas JWT, byta `role` till `Support` i payloaden och koda om utan att signera
om — signaturvalideringen fäller token med 401 **innan** behörighet prövas.

MB-5:s lockout (konto låses efter 5 försök) bevisas av integrationstestet `AuthTests`, så att seedkonton inte
låses under genomgången; här verifierades att svaret är **neutralt** (samma 401 för fel lösenord som för okänd
e-post), vilket hindrar att angriparen kan räkna ut vilka e-postadresser som finns.

MB-6 bekräftar att bara support får sätta utfall och peka ut produkt – en elektriker kan alltså inte skönmåla
sin egen statistik (utfall och produkt är rollskyddat, inte något klienten kan styra).

### Strukturella skydd (ej statuskod att curla)

Två missbruksberättelser avvärjs av hur systemet är byggt snarare än av ett svar att prova:

- **MB-8 – Lösenord ur en läckt databas:** det finns ingen klartext eller vändbar kryptering att läsa – bara
  en PBKDF2-hash med salt (ASP.NET Identity). En läckt hash går inte att vända eller återanvända rakt av.
  Verifierat genom att inspektera `AspNetUsers` (kolumnen `PasswordHash`, ingen klartext).
- **MB-9 – Signeringsnyckeln i repot:** nyckeln finns inte i källkoden. Den sätts via user-secrets/miljövariabel,
  Gitleaks skannar varje PR i CI, och appen vägrar starta utan giltig nyckel (`ValidateOnStart`, minst 32 tecken).
  Verifierat med `git grep` efter nyckeln (ingen träff) och att `secrets-scan`-jobbet är grönt.

## Fynd och åtgärder

### Fynd 1 – Saknade säkerhetsheaders *(lagat)*

**Vad:** Svaren saknade `X-Content-Type-Options` och exponerade dessutom servertekniken via `Server: Kestrel`.

Före:
```
$ curl -sD - -o /dev/null http://localhost:5091/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel
```

**Risk:** Utan `nosniff` kan en webbläsare MIME-sniffa svarskroppen och tolka den som annat än JSON; `Server`-
headern läcker teknikval som underlättar riktade angrepp.

**Åtgärd:** Middleware som sätter `X-Content-Type-Options: nosniff` på alla svar, och `AddServerHeader = false`
på Kestrel. Täckt av integrationstestet `SecurityHeadersTests`.

Efter:
```
$ curl -sD - -o /dev/null http://localhost:5091/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
X-Content-Type-Options: nosniff
```
`nosniff` sätts även på nekade svar (t.ex. 401), inte bara på lyckade.

## Medvetna avgränsningar

Val som gjorts med öppna ögon, inte förbiseenden:

- **`X-Frame-Options`/CSP:** inte satta på API:t – det svarar bara med JSON och renderas aldrig som HTML.
  Ramskydd/innehållspolicy hör hemma på frontendens host.
- **HTTPS:** lokalt körs HTTP; i drift termineras TLS av plattformen (HSTS/omdirigering där).
- **Token i `localStorage` (frontend):** enkel lösning för uppgiftens omfattning; känslig för XSS. En
  skarp produkt skulle använda httpOnly-cookie eller korta tokens + roterande refresh tokens.
- **Rate limiting:** utöver Identity-lockout finns ingen generell throttling; rimligt för kursens scope.
- **Ur veckans säkerhetsfönster** valdes **tak för inloggningsförsök** (lockout) framför roterande refresh
  tokens.

## Slutsats

Behörighetsmatrisen och samtliga fem missbruksberättelser nekas som avsett. Genomgången hittade en
härdningsbrist (saknade säkerhetsheaders) som är lagad och täckt av test. Kvarstående punkter är medvetna
avgränsningar motiverade av uppgiftens omfattning.
