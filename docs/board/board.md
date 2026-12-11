# Projekttavla (GitHub Project)

Levande tavla: https://github.com/users/Haval-Jalal/projects/8

Vyerna ligger som flikar högst upp i projektet. Direktlänkar:

| Vy | Länk |
|----|------|
| Tabell per epic | https://github.com/users/Haval-Jalal/projects/8/views/1 |
| Board (per Status) | https://github.com/users/Haval-Jalal/projects/8/views/2 |
| Roadmap (per Iteration) | https://github.com/users/Haval-Jalal/projects/8/views/3 |
| Must (Must-stories) | https://github.com/users/Haval-Jalal/projects/8/views/4 |

Den här mappen innehåller **skärmdumpar** av Project-tavlans fyra vyer (se checklistan längst ner).
Texten nedan beskriver strukturen så att tavlan går att följa även i repot.

## Milestones

| Milestone | Deadline | Innehåll |
|-----------|----------|----------|
| **Del A – Förstå kunden** | 6 dec | Kundanalys, use cases, user stories, teknisk plan, skisser, prototyp. |
| **Del B – Bygg och leverera** | 13 dec | API, EF Core, React, auth (Identity + JWT), tester, CI/CD, drift. |

## Epics och stories

Varje epic är ett issue (`epic`-label) som grupperar sina user stories. Varje story är ett
**sub-issue** till sin epic (syns nästlat under epicen i tabellvyn). Story-id följer
[docs/04-user-stories.md](../04-user-stories.md); use case i [docs/03-use-cases.md](../03-use-cases.md).
Varje story-issue innehåller user story-formuleringen, acceptanskriterier som kryssbar checklista
och länk till rätt use case.

### [Epic 1 – Inloggning & behörighet](https://github.com/Haval-Jalal/plejd-felrapporter/issues/22)
| # | Story | Roll | Prioritet |
|---|-------|------|-----------|
| [#16](https://github.com/Haval-Jalal/plejd-felrapporter/issues/16) | US-1.1 Logga in och se bara rätt data (UC7) | alla | Must |

### [Epic 2 – Rapportering (elektriker)](https://github.com/Haval-Jalal/plejd-felrapporter/issues/23)
| # | Story | Roll | Prioritet |
|---|-------|------|-----------|
| [#6](https://github.com/Haval-Jalal/plejd-felrapporter/issues/6) | US-2.1 Registrera installation (UC1) | elektriker | Must |
| [#7](https://github.com/Haval-Jalal/plejd-felrapporter/issues/7) | US-2.2 Rapportera fel (UC2) | elektriker | Must |
| [#8](https://github.com/Haval-Jalal/plejd-felrapporter/issues/8) | US-2.3 Se företagets rapporter (UC2, UC7) | elektriker | Must |
| [#9](https://github.com/Haval-Jalal/plejd-felrapporter/issues/9) | US-2.4/2.5 Rapportdetalj & svara support (UC3) | elektriker | Must |
| [#10](https://github.com/Haval-Jalal/plejd-felrapporter/issues/10) | US-2.6 Bekräfta att besök ändå behövdes (UC5) | elektriker | Could |

### [Epic 3 – Supporthantering](https://github.com/Haval-Jalal/plejd-felrapporter/issues/24)
| # | Story | Roll | Prioritet |
|---|-------|------|-----------|
| [#11](https://github.com/Haval-Jalal/plejd-felrapporter/issues/11) | US-3.1 Prioritera kön (UC3) | support | Must |
| [#12](https://github.com/Haval-Jalal/plejd-felrapporter/issues/12) | US-3.2 Driva ärende / status (UC3) | support | Must |
| [#13](https://github.com/Haval-Jalal/plejd-felrapporter/issues/13) | US-3.4 Avsluta med utfall, inkl. Produktbyte (UC4) | support | Must |
| [#26](https://github.com/Haval-Jalal/plejd-felrapporter/issues/26) | US-3.5 Peka ut produkt (UC3) | support | Must |
| [#27](https://github.com/Haval-Jalal/plejd-felrapporter/issues/27) | US-3.6 Återöppna ≤30 dgr (UC8) | support | Should |

### [Epic 4 – Statistik (kvalitet)](https://github.com/Haval-Jalal/plejd-felrapporter/issues/25)
| # | Story | Roll | Prioritet |
|---|-------|------|-----------|
| [#14](https://github.com/Haval-Jalal/plejd-felrapporter/issues/14) | US-4.1 Återkommande produkter (UC6) | kvalitet | Should |
| [#15](https://github.com/Haval-Jalal/plejd-felrapporter/issues/15) | US-4.2 Sparade återbesök (UC6) | kvalitet | Should |
| [#28](https://github.com/Haval-Jalal/plejd-felrapporter/issues/28) | US-4.3 Flagga produkt (UC9) | kvalitet | Could |

### Missbruksberättelser (`security`)
MB-1…MB-9 finns som egna issues ([#30](https://github.com/Haval-Jalal/plejd-felrapporter/issues/30)–[#38](https://github.com/Haval-Jalal/plejd-felrapporter/issues/38))
med `security`-label och Korttyp = Missbruksberättelse, kopplade till projektet. Varje issue har ett
"nekas när"-kriterium och en motåtgärd. Fullständig lista i [docs/04-user-stories.md](../04-user-stories.md).

## Fält (custom fields)

Projektet använder följande fält på varje kort:

| Fält | Värden |
|------|--------|
| **Status** | Backlog · Ready · In progress · In review · Done |
| **Priority** (MoSCoW) | Must · Should · Could · Won't |
| **Korttyp** (Type) | Epic · Story · Missbruksberättelse · Task · Design · Docs · Bug |
| **Epic** | 1 Inloggning & behörighet · 2 Rapportering · 3 Supporthantering · 4 Statistik |
| **Role** | Elektriker · Support · Kvalitet · Alla |
| **Size** | XS · S · M · L · XL |
| **Iteration** | Del A – v49 (30 nov–6 dec) · Del B – v50 (7–13 dec), en vecka vardera |
| **Milestone** (inbyggd) | Del A – Förstå kunden · Del B – Bygg och leverera |

Iterationsindelning: **Del A – v49** rymmer kravarbetet och den klickbara prototypen,
**Del B – v50** rymmer bygget (stories + missbruksberättelser).

## Inbyggda automationer (Workflows)

| Automation | Effekt |
|------------|--------|
| **Item added to project → Status: Backlog** | Nya kort hamnar automatiskt i Backlog. |
| **Pull request merged → Status: Done** | Kort flyttas till Done när dess PR merge:as. |
| **Auto-add sub-issues to project** | Stories som läggs som sub-issue till en epic kommer in på tavlan automatiskt. |

## Skärmdumpar av Project-vyerna

Fyra vyer enligt kravet, en per rad nedan.

### 1. Board – kolumner per Status
Backlog / Ready / In progress / In review / Done.
![Board-vy](board.png)

### 2. Tabell per epic – med Priority, Size, Role och Iteration
Grupperad per epic; varje epic är expanderbar och visar sina stories som sub-issues med
status, prioritet, roll, storlek och iteration.
![Tabell per epic](table.png)

### 3. Roadmap – tidslinje per Iteration
Korten placeras som staplar över sin iteration (Iteration start → Iteration end).
![Roadmap-vy](roadmap.png)

### 4. Must – bara Must-stories, grupperade per epic
Filtret `priority:Must label:story` visar de nio stories som löser kundens huvudproblem.
![Must-vy](must.png)

- [x] `board.png` – Board (per Status: Backlog/Ready/In progress/In review/Done)
- [x] `table.png` – Tabell per epic (Priority, Size, Role, Iteration)
- [x] `roadmap.png` – Roadmap (per Iteration)
- [x] `must.png` – Must-vy (filtrerad `priority:Must label:story`, grupperad per epic)
