# Projekttavla (GitHub Project)

Levande tavla: https://github.com/users/Haval-Jalal/projects/8

Den här mappen innehåller **skärmdumpar** av Project-tavlans vyer (se checklistan längst ner).
Texten nedan beskriver strukturen så att tavlan går att följa även i repot.

## Milestones

| Milestone | Innehåll |
|-----------|----------|
| **Del A – Krav & design** | Kundanalys, use cases, user stories, teknisk plan, skisser, prototyp. Inlämnad 10 dec. |
| **Del B – Implementation** | API, EF Core, React, auth (Identity + JWT), tester, CI/CD, drift. |

## Epics och stories

Varje epic är ett issue (`epic`-label) som grupperar sina user stories. Story-id följer
[docs/04-user-stories.md](../04-user-stories.md); use case i [docs/03-use-cases.md](../03-use-cases.md).

### [Epic 1 – Inloggning & behörighet](https://github.com/Haval-Jalal/plejd-felrapporter/issues/22)
| # | Story | Roll | Prioritet |
|---|-------|------|-----------|
| [#16](https://github.com/Haval-Jalal/plejd-felrapporter/issues/16) | US-1.1 Logga in och se bara rätt data (UC7) | gemensamt | Must |

### [Epic 2 – Rapportering (elektriker)](https://github.com/Haval-Jalal/plejd-felrapporter/issues/23)
| # | Story | Roll | Prioritet |
|---|-------|------|-----------|
| [#6](https://github.com/Haval-Jalal/plejd-felrapporter/issues/6) | US-2.1 Registrera installation (UC1) | elektriker | Must |
| [#7](https://github.com/Haval-Jalal/plejd-felrapporter/issues/7) | US-2.2 Rapportera fel (UC2) | elektriker | Must |
| [#8](https://github.com/Haval-Jalal/plejd-felrapporter/issues/8) | US-2.3 Se företagets rapporter (UC2, UC7) | elektriker | Must |
| [#9](https://github.com/Haval-Jalal/plejd-felrapporter/issues/9) | US-2.4/2.5 Rapportdetalj & svara support (UC3) | elektriker | Should/Must |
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
MB-1…MB-9 i [docs/04-user-stories.md](../04-user-stories.md) – varje med "nekas när"-kriterium.

## Skärmdumpar av Project-vyerna

Projektet använder custom fields **Status**, **Priority (MoSCoW)**, **Korttyp** och **Epic**, samt
inbyggd **Milestone** (Del A / Del B).

### Board-vy (Status: Todo / In Progress / Done)
![Board-vy](board.png)

### Tabell-vy (alla kort med status)
![Tabell-vy](table.png)

### Roadmap-vy (tidslinje)
![Roadmap-vy](roadmap.png)

- [x] `board.png` – Board-vyn
- [x] `table.png` – Tabell-vyn
- [x] `roadmap.png` – Roadmap-vyn
- [ ] `must.png` – filtrerad vy som bara visar Must-stories *(valfri, för VG)*
