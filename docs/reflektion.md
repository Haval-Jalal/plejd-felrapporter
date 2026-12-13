# Reflektion

Mina reflektioner över arbetet med Plejd-caset: designbeslut, vad kundsvaren ändrade, avvägningar jag
gjorde längs vägen och vad en nästa version skulle innehålla.

> _Personlig reflektion (fyll på med din egen röst):_ vad var svårast, vad lärde jag mig, vad är jag nöjd
> med? Skriv gärna 3–5 meningar här.

## Designbeslut

**Lagerdelad arkitektur.** Jag delade backend i `Domain`, `Infrastructure`, `Api` och `Tests`. Domänen är
ren från ramverk, infrastrukturen känner till EF Core och Identity, och API:t hanterar HTTP och DTO:er.
Det gjorde reglerna enhetstestbara utan databas och höll beroendena åt ett håll.

**Rik domän – men bara där den behövs.** Jag gjorde `Felrapport` till en rik modell: status och utfall har
privata setters och ändras bara via metoder (`PaBorjaHantering`, `VantaPaElektriker`, `ElektrikerSvarade`,
`PekaUtProdukt`, `Avsluta`). Statusflödet blir då en **invariant** som inte kan kringgås, och reglerna (t.ex.
"Produktbyte kräver utpekad produkt") testas direkt mot domänen. Övriga entiteter (Installation, Produkt,
Användare) är avsiktligt enkla – de är i praktiken CRUD, och att tvinga på dem samma mönster hade varit
komplexitet utan nytta. Det här var ett medvetet val: lägg kraften där komplexiteten faktiskt finns.

**Säkerhet i designen, inte som pålägg.** Företaget härleds alltid ur den signerade JWT:n och används för att
filtrera frågorna – aldrig från klientens request-body. Det gör missbruksberättelserna MB-1 och MB-2 till
något arkitekturen hanterar per default, inte något jag behövde minnas att kontrollera i varje endpoint.

**Fel som data.** Kända undantag översätts centralt till `ProblemDetails`
(Validering→400, ResursSaknas→404, Domänregel→409), och stacktrace visas aldrig i produktion. Ett ställe att
resonera om felsvar istället för spridda try/catch.

**Frontend: React + TypeScript + enkel egen CSS.** Jag valde bort ett UI-bibliotek. För en app av den här
storleken gav plain CSS full kontroll, höll bundlen liten och matchade prototypens rena uttryck. TypeScript-
typerna speglar backendens DTO:er, vilket fångade flera fel redan vid `tsc`.

## Vad kundsvaren ändrade

Kundfrågorna ([docs/02-kundfragor.md](02-kundfragor.md)) styrde om lösningen på flera konkreta punkter:

- **Supporten pekar ut produkten, inte elektrikern** (fråga 5). Elektrikern vet ofta inte vilken enhet som
  felar, så hen rapporterar på *installationen* och beskriver felet; supporten knyter rätt produkt under
  hanteringen. Det blev avgörande för **mätvärde 2** (återkommande produkter) – datan bygger på supportens
  bedömning, inte en gissning.
- **En fjärde status, "Väntar på elektriker"** (fråga 6), med en meddelandetråd för fråga/svar. Det gjorde
  distanshjälpen till ett faktiskt flöde istället för bara "öppen/stängd".
- **Utfall vid avslut, inkl. Produktbyte** (fråga 7). "Löst på distans" blev **mätvärde 1**.
- **Ingen prioritet** (fråga 9) – istället sortering **äldsta öppna först** och flaggan **slutkund påverkad**.
  Jag byggde alltså medvetet *bort* en funktion kunden inte ville ha.
- **MoSCoW-ordning** (fråga 10): rapportering + supporthantering + inloggning som Must, statistik som Should.
  Det bestämde i vilken ordning jag byggde.

> _Personlig reflektion (valfritt):_ vilket kundsvar överraskade dig mest, eller ändrade mest?

## Avvägningar

Här är de val där jag medvetet tog en kompromiss:

- **Lockout framför roterande refresh tokens.** Ur veckans säkerhetstema valde jag tak för inloggningsförsök
  (Identity-lockout) istället för refresh tokens. Lockout löste MB-5 enkelt och robust, men priset är att
  JWT:n har kort livslängd utan sömlös förnyelse – användaren loggas ut efter 15 min. Refresh tokens hade gett
  bättre UX men mer rörliga delar.
- **Token i `localStorage`.** Enkelt och tillräckligt för uppgiftens omfattning, men känsligt för XSS. En
  skarp produkt skulle använda httpOnly-cookie eller korta tokens + refresh. Jag tog upp det öppet i
  [säkerhetsgenomgången](sakerhet.md).
- **SQLite i utveckling/test, Postgres i drift.** `EnsureCreated` lokalt ger snabb loop och in-memory-SQLite i
  integrationstesterna; `Migrate` mot Postgres i drift. Priset är att jag inte har en enda migrationshistorik
  som täcker båda – ett medvetet val för utvecklingshastighet i en kursuppgift.
- **US-2.6 ("åkte ändå ut") byggdes inte.** Kunden kallade den "bra att ha" och den hamnade som Could i MoSCoW.
  Följden är att **mätvärde 1** räknar "Löst på distans" rakt av, utan avdrag. Jag dokumenterade antagandet på
  alla ställen det syns (README, statistik-tjänsten, säkerhetsdokumentet) hellre än att låtsas att det var med.
- **US-3.6 (återöppna avslutat ärende) finns i domänplanen men inte i UI:t.** Avgränsat till en egen story;
  den avslutade ärendevyn är skrivskyddad.
- **Lite mer än bara AC i supportkön.** Jag lade till ett statusfilter (Öppna/Nya/Hanteras/…). Det går något
  utöver acceptanskriteriet men tjänar storyns syfte ("ta rätt ärende först") och kändes rätt avvägt.
- **Två små backend-tillägg under frontend-arbetet.** `GET /api/products` (produktkatalog) och fältet
  `installationProdukter` i rapportdetaljen var nödvändiga för att frontend skulle kunna låta användaren välja
  produkt. Jag höll dem minimala och körde dem som egna, spårbara commits.

## Nästa version

Om jag byggde vidare skulle jag prioritera:

1. **US-2.6, US-3.6, US-4.3** – elektrikerns "åkte ändå ut"-flagga (gör mätvärde 1 exakt), återöppning av
   avslutat ärende i UI:t, och att kvalitet kan flagga en produkt.
2. **Autentisering mot produktion** – httpOnly-cookie eller roterande refresh tokens, och generell rate
   limiting utöver lockout.
3. **Företagsnamn i supportvyn.** Support ser idag installationens alias; över flera företag vore företagsnamn
   på varje ärende tydligare (kräver ett fält till i list-DTO:n).
4. **Paginering/sök i kön** när ärendevolymen växer.
5. **Riktiga notifieringar** när ett ärende går till "Väntar på elektriker".

> _Personlig reflektion (valfritt):_ vad skulle *du* helst bygga härnäst, och varför?

## Sammanfattning

Caset tvingade fram tydliga val: var komplexiteten skulle bo (felrapportens statusflöde), hur säkerheten
skulle vara inbyggd snarare än påklistrad, och vad som skulle byggas *bort* efter kundsvaren (prioritet). Jag
försökte genomgående bygga exakt det som efterfrågades – varken mer eller mindre – och vara ärlig i
dokumentationen om det som medvetet lämnades utanför.
