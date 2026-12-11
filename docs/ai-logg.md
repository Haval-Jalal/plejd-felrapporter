# AI-logg

Logg över hur AI-verktyg använts i arbetet med Kunskapskontroll 1 (Del A). Syftet är öppenhet:
vad AI hjälpt till med, och vad jag själv har bestämt och ansvarar för.

## Verktyg

- **Claude (Anthropic)** – använt som bollplank och skrivhjälp under hela Del A.

## Vad jag själv stod för

- Valde caset (Plejd) och avgränsningen (felrapporter från installatörer, tre roller).
- Formulerade och skickade de 10 kundfrågorna och tog in **kundens riktiga svar** – all domänfakta
  i dokumenten kommer från de svaren, inte från AI.
- Fattade besluten: scope, statusflöde, nyckeltalet "sparat återbesök", MVP-ordning, vad som är
  "bra att ha", prioriteringar.
- Granskade och godkände allt innehåll, och mergade varje Pull Request själv.

## Vad AI hjälpte till med

| Del A-moment | AI:s roll |
|--------------|-----------|
| Kundfrågor | Bollade och slipade formuleringar så de blev korta och täckte helheten. |
| Use cases | Strukturerade flödena i standardform utifrån kundsvaren. |
| User stories | Hjälpte formulera stories + acceptanskriterier (Given/When/Then) och prioritet. |
| Missbruksberättelser | Föreslog hot och motåtgärder kopplade till veckans auth-tema. |
| Teknisk plan | Hjälpte strukturera arkitektur, datamodell (ER-diagram) och statusflöde. |
| Skisser | Hjälpte göra wireframes (ASCII) per roll. |
| Klickbar prototyp | Hjälpte bygga HTML-prototypen utifrån skisserna. |
| GitHub | Hjälpte sätta upp repo, commits/PR och GitHub Project (Kanban). |

## Vad jag ändrade i AI:s förslag

- **Kundfrågorna:** AI:s första förslag var för långa och tekniska. Jag korta ner dem och skrev om dem i egna ord så de lät som mina och täckte användare, flöden och gränser.
- **Scope och prioritet:** jag satte själv MoSCoW och bestämde att statistik är Should och 7-dagarsflaggan Could, utifrån kundens svar på fråga 8 och 10 – inte utifrån AI:s gissning.
- **Nyckeltalet:** jag förtydligade att "sparat återbesök" är kontrafaktiskt (Löst på distans minus "åkte ändå ut"), vilket AI först hade förenklat.
- **Personas och företagstext:** bygger på kundsvaren och offentliga källor om Plejd; jag valde vilka tre personas som var relevanta (en per roll).
- **Behörighetsmatrisen:** jag gick igenom varje rad så att den stämmer med kundens svar på fråga 1–3 (elektriker ser bara sitt företag).

## Kritiskt förhållningssätt

- AI-förslag togs inte rakt av – jag stämde av dem mot kundsvaren och ändrade där det behövdes.
- Faktauppgifter om caset och analysen av kunden är mina egna; de bygger på kundens svar, inte på vad AI "antog".
- Jag kan förklara allt som lämnas in (inför kodintervjun i Inlämningsuppgift 3).
- Jag ansvarar för innehållet i inlämningen.
