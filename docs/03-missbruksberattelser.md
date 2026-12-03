# Missbruksberättelser

Format: _Som &lt;angripare/felaktig användare&gt; vill jag &lt;missbruk&gt;_ – med **motåtgärd**.
Kopplar till veckans auth-tema: hashade lösenord, JWT, roller, och att varje team bara ser sin egen data.

Planerade berättelser (detaljeras efter kundsvar):

- Elektriker försöker läsa ett annat företags rapporter → behörighet per team/företag.
- Någon förfalskar sin roll (t.ex. "kvalitet") för att se all statistik → roll kommer från signerad JWT, inte från klienten.
- Utloggad/med ändrad eller utgången token når API:t → 401 innan behörighet kontrolleras.
- Elektriker manipulerar utfallet för att dölja att ett återbesök behövdes → vem som får sätta utfall styrs av roll.

_Detaljeras efter kundsvar 3 dec._
