# Missbruksberättelser

Hur systemet kan missbrukas, och motåtgärden. Format: _Som &lt;angripare/felaktig användare&gt; vill jag
&lt;missbruk&gt;_ → **Motåtgärd**. Kopplar till veckans auth-tema: hashade lösenord, ASP.NET Core Identity,
JWT med roll + företag, och att varje team bara ser sin egen data.

---

## MB1 – Läsa ett annat företags rapporter
Som **elektriker på företag A** vill jag läsa **företag B:s** felrapporter.
- **Motåtgärd:** användarens **företag kommer från den signerade JWT:n**, aldrig från klienten. Servern filtrerar alltid rapporter på användarens företag. Hör till story **E3** / **A1**.

## MB2 – Förfalska min roll
Som **elektriker** vill jag ändra min roll till "support" eller "kvalitet" för att se alla företags data.
- **Motåtgärd:** rollen läses ur **tokenens signerade claims**, inte från klienten. En ändrad payload gör att **signaturvalideringen misslyckas → 401** innan någon behörighet prövas. Hör till **A1**.

## MB3 – Återanvända en utgången eller stulen token
Som **angripare** vill jag använda en gammal token för att komma in.
- **Motåtgärd:** `ValidateLifetime` + kort livslängd (t.ex. 15 min). Utgången eller manipulerad token → **401**. Hör till **A1**.

## MB4 – Gissa lösenord (brute force)
Som **angripare** vill jag testa många lösenord mot login.
- **Motåtgärd:** Identity-**lockout** efter 5 misslyckade försök; lösenord är **hashade (PBKDF2 + salt, många varv)**, aldrig klartext; login ger **samma 401** oavsett om e-post eller lösenord var fel (avslöjar inte vilket). Hör till **A1**.

## MB5 – Rapportera åt ett annat företag
Som **elektriker** vill jag manipulera företags-id i anropet och skapa installationer eller rapporter åt ett annat företag.
- **Motåtgärd:** servern **härleder företaget från token**, inte från request-body, och gör **ägarskapskontroll** på installationen. Hör till **E1** / **E2**.

## MB6 – Fiffla med statistiken
Som **elektriker** vill jag sätta utfallet "Löst på distans" eller dölja att ett återbesök behövdes, för att få siffrorna att se bra ut.
- **Motåtgärd:** **bara support** får sätta utfall (rollbaserad behörighet). Elektrikerns 7-dagarssvar är en **separat, spårad** åtgärd som bara kan flagga "åkte ändå ut" – det kan inte skriva om supportens utfall. Hör till **S3** / **E5**.

## MB7 – Nå API:t utan token
Som **angripare** vill jag anropa API:t direkt, förbi klienten, utan att logga in.
- **Motåtgärd:** alla skyddade endpoints kräver giltig JWT (`[Authorize]`); utan token → **401**. Hör till **A1**.

## MB8 – Komma åt lösenord ur en läckt databas
Som **angripare med databasåtkomst** vill jag läsa användarnas lösenord.
- **Motåtgärd:** lösenord lagras **aldrig i klartext eller krypterat** – bara som **hash (PBKDF2 + salt)**. En läckt hash går inte att vända till lösenordet och kan inte återanvändas rakt av på andra sajter.

## MB9 – Hitta signeringsnyckeln i repot
Som **angripare** vill jag hitta JWT-signeringsnyckeln i källkoden och skriva ut egna tokens med vilken roll som helst.
- **Motåtgärd:** nyckeln ligger i **user-secrets lokalt / miljövariabel i drift**, aldrig i `appsettings.json` eller repot; **Gitleaks** kontrollerar att inget läckt; appen **vägrar starta utan nyckel** (`ValidateOnStart`).
