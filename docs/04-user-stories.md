# User stories och missbruksberättelser

Härledda ur [use casen](03-use-cases.md) och kundens svar ([02-kundfragor.md](02-kundfragor.md)).
Format: _Som &lt;roll&gt; vill jag &lt;mål&gt; så att &lt;nytta&gt;_, med acceptanskriterier i **Givet/När/Så**.
Varje story har ett **id** (US-epik.nr), en **prioritet (MoSCoW)** och en länk till rätt use case.

## Epics

| Epic | Namn |
|------|------|
| **Epic 1** | Inloggning & behörighet |
| **Epic 2** | Rapportering (elektriker) |
| **Epic 3** | Supporthantering |
| **Epic 4** | Statistik (kvalitet) |

**MoSCoW:** Must = krävs för att lösa kundens huvudproblem · Should = viktigt men inte blockerande ·
Could = "bra att ha" · Won't = inte i den här versionen.

---

## Epic 1 – Inloggning & behörighet

### US-1.1 – Logga in och se bara rätt data `Must` (UC7)
Som användare vill jag logga in och bara se den data min roll tillåter, så att företagens data hålls åtskild.
- **Givet** fel e-post eller fel lösenord, **När** jag loggar in, **Så** får jag **401** – samma svar oavsett vilket som var fel.
- **Givet** inloggad elektriker, **När** jag hämtar rapporter, **Så** ser jag bara mitt företags rapporter.
- **Givet** ingen, ändrad eller utgången token, **När** jag anropar API:t, **Så** får jag **401**.

---

## Epic 2 – Rapportering (elektriker)

### US-2.1 – Registrera installation `Must` (UC1)
Som elektriker vill jag registrera en installation (alias, byggnadstyp, yta, produkter) så att jag kan rapportera fel på den.
- **Givet** inloggad elektriker, **När** jag sparar en installation med alias och minst en produkt (modell + firmware), **Så** skapas den med ett systemgenererat referensnummer och knyts till mitt företag.
- **Givet** att alias eller produkt saknas, **När** jag försöker spara, **Så** får jag ett valideringsfel och inget sparas.

### US-2.2 – Rapportera fel `Must` (UC2)
Som elektriker vill jag rapportera ett fel på företagets installation, så att support kan hjälpa innan ett återbesök.
- **Givet** en installation som tillhör mitt företag, **När** jag skapar en rapport med felbeskrivning och flaggan "slutkund påverkad", **Så** skapas rapporten med status **Ny**.
- **Givet** en installation som inte tillhör mitt företag, **När** jag försöker rapportera på den, **Så** nekas jag.
- *Jag anger **inte** vilken produkt som felar – det pekar supporten ut under hanteringen (US-3.5).*

### US-2.3 – Se företagets rapporter `Must` (UC2, UC7)
Som elektriker vill jag se mitt företags rapporter och deras status, så att jag vet vad som händer.
- **Givet** inloggad elektriker, **När** jag öppnar rapportlistan, **Så** ser jag mitt företags rapporter men inte andra företags.

### US-2.4 – Se rapportdetalj med meddelandetråd `Should` (UC3)
Som elektriker vill jag öppna en rapport och se meddelandetråden, så att jag förstår vad support frågat.
- **Givet** en rapport som tillhör mitt företag, **När** jag öppnar den, **Så** ser jag status, produkter, utfall och alla meddelanden i tidsordning.

### US-2.5 – Svara support `Must` (UC3)
Som elektriker vill jag svara när en rapport står i "Väntar på elektriker", så att support kan gå vidare.
- **Givet** en rapport i status **Väntar på elektriker**, **När** jag skickar ett svar, **Så** återgår rapporten till **Hanteras** och mitt svar syns i tråden.

### US-2.6 – Bekräfta att besök ändå behövdes `Could` (UC5)
Som elektriker vill jag inom 7 dagar kunna svara "Jag behövde ändå åka ut", så att statistiken blir rättvisande.
- **Givet** en rapport avslutad som "Löst på distans" för mindre än 7 dagar sedan, **När** jag markerar "behövde ändå åka ut", **Så** räknas den **inte** som undvikt återbesök.
- **Givet** att mer än 7 dagar har gått, **När** jag öppnar rapporten, **Så** är möjligheten stängd.

### US-2.7 – Push-notis vid svar `Won't` (framtida version)
Som elektriker vill jag få en push-notis när support svarar, så att jag inte behöver kolla själv.
- Inte med i v1 (kräver mobil push-infrastruktur). Dokumenterad för att visa gränsen.

---

## Epic 3 – Supporthantering

### US-3.1 – Prioritera kön (äldsta först) `Must` (UC3)
Som support vill jag se öppna ärenden med äldsta först och se "slutkund påverkad", så att jag tar rätt ärende först.
- **Givet** flera öppna ärenden, **När** jag öppnar kön, **Så** sorteras de med **äldsta öppna först** och flaggan **"slutkund påverkad"** syns på varje ärende.

### US-3.2 – Driva ärende (status) `Must` (UC3)
Som support vill jag ändra ett ärendes status, så att den speglar var ärendet står.
- **Givet** ett ärende i status Ny, **När** jag börjar arbeta, **Så** kan jag sätta **Hanteras**.
- **Givet** att jag behöver svar, **När** jag begär det, **Så** kan jag sätta **Väntar på elektriker**.

### US-3.3 – Meddela elektriker `Must` (UC3)
Som support vill jag skicka en fråga till elektrikern på ett ärende, så att jag kan utreda på distans.
- **Givet** ett ärende under hantering, **När** jag skickar ett meddelande, **Så** sparas det i tråden och elektrikern kan svara (US-2.5).

### US-3.4 – Avsluta med utfall `Must` (UC4)
Som support vill jag avsluta ett ärende och välja utfall, så att vi kan mäta undvikna återbesök.
- **Givet** ett ärende under hantering, **När** jag avslutar och väljer **"Löst på distans"**, **Så** sätts status **Avslutad** och utfallet registreras som undvikt återbesök.
- **Givet** att ett återbesök krävdes eller en produkt byttes, **När** jag avslutar, **Så** kan jag välja utfallet **"Återbesök krävdes"** eller **"Produktbyte"** istället.
- **Givet** att inget utfall valts, **När** jag försöker avsluta, **Så** nekas avslutet (valideringsfel).

### US-3.5 – Peka ut produkt på rapport `Must` (UC3)
Som support vill jag ange vilken produkt felet gäller, så att kvalitetsstatistiken blir korrekt.
- **Givet** ett ärende under hantering, **När** jag väljer en av installationens produkter som felande, **Så** knyts produkten till rapporten (RapportProdukt).
- **Givet** utfallet "Produktbyte", **När** jag avslutar, **Så** krävs att en produkt är utpekad.

### US-3.6 – Återöppna avslutad rapport `Should` (UC8)
Som support vill jag kunna återöppna ett avslutat ärende inom 30 dagar, så att ett återkommande fel hanteras på samma ärende.
- **Givet** en rapport avslutad för mindre än 30 dagar sedan, **När** jag väljer "Återöppna", **Så** går status tillbaka till **Hanteras** och utfallet nollställs.
- **Givet** att mer än 30 dagar har gått, **När** jag öppnar rapporten, **Så** är "Återöppna" inte tillgängligt.

---

## Epic 4 – Statistik (kvalitet)

### US-4.1 – Återkommande produkter `Should` (UC6)
Som kvalitet vill jag se antal felrapporter per produkt, så att jag hittar produkter som återkommer.
- **Givet** felrapporter kopplade till produkter, **När** jag öppnar statistiken, **Så** ser jag antal rapporter per produkt (**modell + firmware**), över alla företag.

### US-4.2 – Sparade återbesök `Should` (UC6)
Som kvalitet vill jag se antal sparade återbesök, så att vi vet nyttan med systemet.
- **Givet** avslutade rapporter, **När** jag öppnar statistiken, **Så** visas antal "Löst på distans" minus de som elektriker flaggat "åkte ändå ut" (US-2.6).

### US-4.3 – Flagga produkt `Could` (UC9)
Som kvalitet vill jag flagga en produkt som återkommer, så att den lyfts för utredning.
- **Givet** en produkt i statistiken, **När** jag sätter en flagga med en kort notering, **Så** visas produkten som flaggad ("under utredning").
- **Givet** en redan flaggad produkt, **När** jag flaggar igen, **Så** uppdateras noteringen i stället för att dubbleras.

---

## Missbruksberättelser

Hur systemet kan missbrukas, **vad som ska nekas**, och motåtgärden. Alla har etiketten `security` på sitt issue.
Kopplar till veckans auth-tema (hashade lösenord, Identity, JWT med roll + företag, dataavgränsning).

### MB-1 – Läsa ett annat företags rapporter
Som **elektriker på företag A** vill jag läsa **företag B:s** rapporter.
- **Nekas när:** begärd rapport/installation har ett företag ≠ tokenens företag → **403/404**.
- **Motåtgärd:** företaget läses ur den signerade JWT:n; alla frågor filtreras på det. Hör till US-1.1 / US-2.3.

### MB-2 – Rapportera åt ett annat företag
Som **elektriker** vill jag manipulera företags-id i anropet och skapa installationer/rapporter åt ett annat företag.
- **Nekas när:** företags-id i request-body skiljer sig från token, eller installationen inte ägs av mitt företag → **403**.
- **Motåtgärd:** servern härleder företaget från token (ignorerar body) + ägarskapskontroll. Hör till US-2.1 / US-2.2.

### MB-3 – Förfalska min roll
Som **elektriker** vill jag ändra min roll till "support" för att se alla företags data.
- **Nekas när:** token-payloaden är ändrad → signaturvalidering misslyckas → **401** innan behörighet prövas.
- **Motåtgärd:** rollen läses ur signerade claims, aldrig från klienten. Hör till US-1.1.

### MB-4 – Återanvända en utgången eller stulen token
Som **angripare** vill jag använda en gammal token för att komma in.
- **Nekas när:** `exp` passerat eller signaturen ogiltig → **401**.
- **Motåtgärd:** `ValidateLifetime` + kort livslängd (15 min). Hör till US-1.1.

### MB-5 – Gissa lösenord (brute force)
Som **angripare** vill jag testa många lösenord mot login.
- **Nekas när:** fler än 5 misslyckade försök → kontot låses (lockout); varje fel ger **samma 401**.
- **Motåtgärd:** Identity-lockout; lösenord hashade (PBKDF2 + salt); svaret avslöjar inte om e-post eller lösenord var fel. Hör till US-1.1.

### MB-6 – Fiffla med statistiken
Som **elektriker** vill jag själv sätta utfallet "Löst på distans" för att få siffrorna att se bra ut.
- **Nekas när:** någon utan support-roll försöker sätta utfall → **403**.
- **Motåtgärd:** bara support får sätta utfall (rollbaserad behörighet); elektrikerns 7-dagarssvar är en separat, spårad flagga. Hör till US-3.4 / US-2.6.

### MB-7 – Nå API:t utan token
Som **angripare** vill jag anropa API:t direkt, förbi klienten, utan att logga in.
- **Nekas när:** skyddad endpoint anropas utan giltig JWT → **401**.
- **Motåtgärd:** alla skyddade endpoints kräver `[Authorize]`. Hör till US-1.1.

### MB-8 – Komma åt lösenord ur en läckt databas
Som **angripare med databasåtkomst** vill jag läsa användarnas lösenord.
- **Nekas (skydd):** ingen klartext eller krypterat lösenord finns att läsa – bara hash (PBKDF2 + salt).
- **Motåtgärd:** en läckt hash går inte att vända och kan inte återanvändas rakt av.

### MB-9 – Hitta signeringsnyckeln i repot
Som **angripare** vill jag hitta JWT-nyckeln i källkoden och skriva ut egna tokens.
- **Nekas (skydd):** nyckeln finns inte i repot att hitta.
- **Motåtgärd:** nyckeln i user-secrets/miljövariabel; Gitleaks i CI; appen vägrar starta utan nyckel (`ValidateOnStart`).
