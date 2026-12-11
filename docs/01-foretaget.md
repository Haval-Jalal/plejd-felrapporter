# Företaget

> Fiktivt case inspirerat av ett riktigt företag och byggt på offentlig information.
> Företaget har inte beställt något, och caset påstår inte att de har just det här problemet.
> All data i lösningen är påhittad.

## Plejd i egna ord

Plejd är ett svenskt bolag som utvecklar och tillverkar trådlös styrning av belysning, värme och
solskydd. Produkterna ställs in i Plejd-appen. Utveckling, produktion och huvudkontor ligger i samma
byggnad i Krokslätts fabriker i Mölndal. Bolaget har drygt 200 anställda och säljer **inte** direkt till
slutkund, utan via elgrossister till **elektriker**, som installerar produkterna hemma hos slutkunderna.

Elektrikerna är därför Plejds viktigaste kunder. I sin årsredovisning lyfter Plejd att förtroendet hos
elektrikerna är avgörande, och att ett **återbesök** hos en slutkund – när en produkt krånglar – är
kostsamt för både elektrikern och slutkunden.

**Källor:**
- Om Plejd: https://plejd.com/about-us
- Plejds årsredovisning 2025: https://spotlightstockmarket.com/media/z14nc3p1/plejd-aarsredovisning-2025.pdf

## Problemet i en mening

När en Plejd-installation krånglar saknar elektrikern ett sätt att få hjälp på distans *innan* ett dyrt
återbesök, och Plejd saknar data på hur ofta återbesök undviks och vilka produkter som återkommer i felen.

## Intressenter

| Intressent | Intresse i lösningen |
|------------|----------------------|
| **Elektriker** (installationsföretag) | Få hjälp snabbt utan att behöva åka tillbaka; slippa onödiga återbesök. |
| **Plejds support** | Kunna hjälpa på distans, driva ärenden effektivt och mäta nyttan. |
| **Plejds kvalitetsavdelning** | Se vilka produkter som återkommer i felrapporter – underlag för förbättring. |
| **Slutkund** (indirekt) | Snabbare lösning, färre besök i hemmet. Använder inte systemet själv. |
| **Plejd som bolag** | Stärkt förtroende hos elektrikerna, lägre kostnad för återbesök. |

## Personas

### Erik – elektriker
- **Roll:** Installatör på ett mindre elföretag, ute på fält hela dagarna.
- **Mål:** Få installationen att fungera på första besöket; slippa köra tillbaka.
- **Frustration:** Sitter i telefonkö till supporten på en stege; svårt att beskriva felet i ord.
- **Behov:** Snabbt rapportera ett fel på en specifik installation från mobilen och få svar utan nytt besök.

### Sara – supporttekniker
- **Roll:** Jobbar på Plejds support, tar emot elektrikernas ärenden.
- **Mål:** Lösa så mycket som möjligt på distans och hålla ordning på öppna ärenden.
- **Frustration:** Får ärenden spridda över telefon och mejl; vet inte vad som är mest akut.
- **Behov:** En kö med öppna ärenden (äldsta först, se om slutkund är påverkad) och tydligt statusflöde.

### Karin – kvalitetsansvarig
- **Roll:** Arbetar på kvalitetsavdelningen, följer upp produkternas tillförlitlighet.
- **Mål:** Hitta produkter som återkommer i felrapporter och visa att systemet sparar återbesök.
- **Frustration:** Har idag ingen samlad data på fel per produkt eller på undvikna återbesök.
- **Behov:** Statistik över återkommande produkter och antal sparade återbesök, över alla företag.

## Scope

**Med i uppdraget:**
- Elektriker rapporterar fel på en specifik installation (företagets installationer).
- Support hanterar ärenden och löser på distans; sätter utfall vid avslut.
- Mätning av sparade återbesök och återkommande produkter.
- Inloggning, roller och dataavgränsning (elektriker ser sitt företag; support/kvalitet ser alla).

**Inte med:**
- Inga riktiga adresser eller riktiga hem – installationer och produkter är påhittade.
- Slutkunden använder inte systemet.
- Ingen integration mot Plejd-appen, grossister eller riktiga ordersystem.
- Ingen fakturering eller prissättning.
