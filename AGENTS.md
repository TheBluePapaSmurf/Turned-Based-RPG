# AGENTS.md — Soul Casters

Deze regels gelden voor de volledige repository. Een `AGENTS.md` dichter bij
het bestand waaraan wordt gewerkt, voegt specifiekere regels toe. Een
onderliggend bestand mag deze rootregels niet stilzwijgend versoepelen.

## 1. Projectkader

- Product: **Soul Casters**.
- Engine: **Unity 6000.4.8f1**.
- Platformen: Android en iOS.
- Ontwerp: mobile-first, landscape, vaste camera en virtuele joystick.
- Campaign: lineaire open wereld met authored gebieden en dungeons.
- Combat: turn-based.
- Online backend en database: Supabase met PostgreSQL vanaf de eerste
  implementatie.
- Lokale opslag: Easy Save 3 voor device-instellingen, cache en toegestane
  tijdelijke offline voortgang.
- Asynchrone Arena-PvP behoort tot de eerste release.
- Realtime-PvP, controllerondersteuning en SQLite vallen buiten de scope.

Dit is een nieuw, schoon Unity-project. Het oude project is uitsluitend een
read-only referentie voor bewezen gedrag en bruikbare assets. Kopieer geen oude
scripts, packages, databases of projectinstellingen zonder expliciete
beoordeling en toestemming.

## 2. Instructies correct laden

Lees vóór een wijziging alle `AGENTS.md`-bestanden langs het pad naar het
doelbestand. Wanneer Codex vanuit de repositoryroot is gestart, moet het de
relevante onderliggende bestanden zelf openen voordat het code wijzigt.

| Werkgebied | Verplichte instructies |
| --- | --- |
| Alles onder `Assets/_SoulCasters/` | `Assets/_SoulCasters/AGENTS.md` |
| Speelbare code onder `Assets/_SoulCasters/Runtime/` | Daarnaast `Assets/_SoulCasters/Runtime/AGENTS.md` |
| Tools onder `Assets/_SoulCasters/Editor/` | Daarnaast `Assets/_SoulCasters/Editor/AGENTS.md` |
| Alles onder `supabase/` | `supabase/AGENTS.md` |
| Edge Functions | Daarnaast `supabase/functions/AGENTS.md` |
| PostgreSQL-migrations | Daarnaast `supabase/migrations/AGENTS.md` |

Houd `AGENTS.md` compact. Plaats uitleg, voorbeelden en onderzoek in `Docs/`.
Voeg geen uitgebreide featurebeschrijvingen of volledige architectuurhoofdstukken
aan instructiebestanden toe.
Houd iedere mogelijke actieve instructieketen onder de standaardgrens van
32 KiB; verklein instructies of verplaats uitleg naar `Docs/` zodra de keten
deze grens nadert.

## 3. Gezaghebbende bronnen

Gebruik deze volgorde wanneer bronnen elkaar tegenspreken:

1. De actuele, expliciete opdracht van de projecteigenaar.
2. `Docs/GDD/Soul_Casters_GDD_v1.1.docx` voor productgedrag, scope,
   user stories en acceptatiecriteria.
3. Goedgekeurde Architecture Decision Records in `Docs/Architecture/`.
4. De toepasselijke root- en onderliggende `AGENTS.md`-bestanden.
5. De relevante documenten in `Docs/Architecture/` en `Docs/Standards/`.
6. Geautomatiseerde tests.
7. De huidige implementatie, alleen wanneer zij niet botst met een hogere bron.

Bij een materieel conflict:

- stop met het conflicterende deel;
- noem de botsende bronnen en het concrete gevolg;
- verander geen gameplay, economy, aankopen, accountgedrag of PvP-regels op
  basis van een eigen aanname;
- vraag de projecteigenaar om een besluit.

Iedere featurewijziging noemt de relevante GDD-feature, user story en
acceptatiecriteria. Is het GDD niet aanwezig of is de betreffende feature
onduidelijk, vraag dan om de juiste bron voordat functioneel gedrag wordt
bedacht.

## 4. Documentroutering

Lees alleen documenten die voor de taak nodig zijn:

| Onderwerp | Document |
| --- | --- |
| Unity-lagen, asmdefs, mappen, scenes en assets | `Docs/Architecture/UnityArchitecture.md` |
| Supabase-, Edge Function- en datagrenzen | `Docs/Architecture/BackendArchitecture.md` |
| Easy Save, Supabase-authoriteit, guests en offline sync | `Docs/Architecture/SaveAndSync.md` |
| Overname uit het oude project | `Docs/Architecture/LegacyMigration.md` |
| CLEAN, SOLID, OOP, naming, constants en strings | `Docs/Standards/CodeStyle.md` |
| Teststrategie en acceptatiecriteria | `Docs/Standards/Testing.md` |
| Unity mobile- en PostgreSQL-performance | `Docs/Standards/Performance.md` |

Een wijziging aan architectuur, modulegrenzen, data-authoriteit of een publiek
contract vereist ook een nieuwe of bijgewerkte ADR.

## 5. Repositorygrenzen

Houd de hoofdonderdelen fysiek en logisch gescheiden:

```text
SoulCasters/
├── Assets/
│   ├── _SoulCasters/       # First-party Unity-code en content
│   └── ThirdParty/         # Goedgekeurde vendorcontent
├── Packages/               # Vastgepinde Unity-packages
├── ProjectSettings/        # Versiebeheerde Unity-projectinstellingen
├── supabase/
│   ├── functions/          # Backend- en integratielogica
│   └── migrations/         # PostgreSQL-schema en databasebeleid
└── Docs/                   # GDD, architectuur en standaarden
```

Verplichte grenzen:

- De Unity-client bevat geen SQL, databasewachtwoorden of serversecrets.
- Presentation en gameplay roepen Supabase, Easy Save of aankoopproviders niet
  rechtstreeks aan.
- Edge Functions bevatten geen Unity-code of clientpresentatie.
- Migrations bevatten schema, constraints, grants, RLS, policies en
  databasefuncties; geen Unity- of UI-logica.
- Backendcode vertrouwt nooit door de client aangeleverde economy-, aankoop-,
  summon- of Arena-resultaten.
- Deel geen vendor-DTO's als domeinmodel tussen lagen.

## 6. Architectuurprincipes

Schrijf first-party code volgens CLEAN, SOLID, OOP en Single Responsibility:

- Een class heeft één verantwoordelijkheid en één reden om te veranderen.
- Een methode voert één samenhangende bewerking op één abstractieniveau uit.
- Domain bevat spelregels en invarianten.
- Application bevat use-cases en de interfaces die zij nodig heeft.
- Presentation bevat views, input, animatie en gebruikersfeedback.
- Infrastructure implementeert Application-interfaces voor externe systemen.
- Composition koppelt concrete implementaties en beheert lifetimes.
- Dependencies wijzen naar binnen; Domain kent Unity, Supabase, Easy Save en
  vendor-SDK's niet.
- Modules communiceren via kleine, expliciete contracten. Cyclische references,
  service locators en een globale event bus zijn verboden.
- Maak alleen een interface wanneer er een echte contract-, test- of
  dependencygrens bestaat.
- Geef compositie de voorkeur boven overerving.

## 7. Code, namen en configuratie

- Gebruik Engelse identifiers en officiële Soul Casters-termen.
- Gebruik `Soul`, niet `Monster`, in nieuwe productcode.
- Introduceer geen termen, setnamen of systeemnamen uit andere games.
- Bedenk geen definitieve naam voor een productterm die in het GDD nog open
  staat; markeer de blokkade en vraag om een besluit.
- Namen zijn beknopt, specifiek, uitspreekbaar en doorzoekbaar.
- Vermijd vage namen zoals `GameManager`, `DataManager`, `Helper`, `Utils`,
  `Common`, `ProcessData` en `HandleEverything`.
- Voeg geen magic numbers toe. Plaats configureerbare waarden in de juiste
  domeinconfiguratie en echte compile-time invarianten in benoemde constants.
- Voeg geen verspreide hardcoded productstrings toe. Spelertekst gebruikt
  lokalisatie; technische identifiers en keys hebben één domeineigenaar.
- Maak geen globale `Strings.cs`-God-class. Gebruik kleine catalogi per domein,
  zoals Combat, Inventory, Shop, Accounts en Editor.
- Player-facing termen zijn kort en begrijpelijk voor casual mobiele spelers.
- Secrets, tokens en credentials worden nooit gecommit.

De volledige regels staan in `Docs/Standards/CodeStyle.md`.

## 8. Data-authoriteit en beveiliging

- Supabase is de officiële bron voor accounts, accountprogressie, premium
  currency, Souls, betaalde inventory, aankopen, unlocks, daily rewards,
  Arenaresultaten, rank en MMR.
- Easy Save 3 is alleen officieel voor device-instellingen en is verder een
  niet-gezaghebbende cache.
- De client is onbetrouwbaar. Waardevolle mutaties worden server-side
  gevalideerd en atomisch uitgevoerd.
- Aankoopbewijzen worden door de server bij de aankoopprovider gevalideerd.
- Summoning-randomness en duplicate-conversie worden server-side uitgevoerd.
- De Arena-client kan geen officiële win, loss, rank of MMR kiezen.
- PostgreSQL gebruikt migrations, constraints, minimale grants, RLS en
  securitytests.
- SQLite en een SQLite/PostgreSQL-dual-provider zijn verboden.

Zie `Docs/Architecture/BackendArchitecture.md` en
`Docs/Architecture/SaveAndSync.md`.

## 9. Verplichte werkwijze

### Voor implementatie

1. Lees de volledige toepasselijke instructieketen.
2. Lees de relevante GDD-feature en acceptatiecriteria.
3. Lees alleen de relevante architectuur- en standaarddocumenten.
4. Inspecteer de bestaande module, asmdefs, tests en publieke contracten.
5. Controleer de werkboom en behoud alle ongerelateerde gebruikerswijzigingen.
6. Bepaal laag, module, data-eigenaar, risico's en benodigde tests.
7. Kies de kleinst samenhangende wijziging die de opdracht volledig oplost.

### Tijdens implementatie

- Combineer een feature niet met een ongerelateerde brede refactor.
- Pas generated code en third-party code niet handmatig aan.
- Verberg fouten niet met lege `catch`-blokken of stilzwijgende fallbacks.
- Voeg bij een bugfix waar praktisch eerst een falende regressietest toe.
- Wijzig geen publiek contract zonder migratiepad en toestemming.
- Voeg geen package, framework of architectuurlaag toe zonder concrete noodzaak
  en voorafgaande toestemming.

### Na implementatie

1. Compileer alle geraakte first-party assemblies.
2. Draai de relevante Edit Mode-, Play Mode-, player-, database- en
   functietests.
3. Controleer geraakte scenes, prefabs en ScriptableObjects op ontbrekende
   references.
4. Valideer databasewijzigingen lokaal en in staging.
5. Profileer gewijzigde hot paths op een representatief mobiel apparaat.
6. Controleer ieder geraakt acceptatiecriterium.
7. Rapporteer gewijzigde bestanden, tests, beperkingen en resterende risico's.

## 10. Verboden patronen

Voeg niet toe:

- SQLite of een tweede databaseprovider;
- directe persistence-, Supabase- of aankoopcalls vanuit UI/gameplay;
- SQL of secrets in `Assets/_SoulCasters/`;
- businesslogica in MonoBehaviours;
- runtimecode met `UnityEditor`-references;
- globale mutable state, service locators of ongedocumenteerde singletons;
- God-classes of cyclische assemblyreferences;
- magic gameplay-, economy-, timing- of platformwaarden;
- verspreide hardcoded spelertekst of externe contractstrings;
- uitgecommentarieerde oude code, `Old`, `Backup`, `Copy`, `Final` of
  permanente `V2`-bestanden;
- nieuwe code die het oude project of obsolete APIs nodig heeft;
- ongecontroleerde fire-and-forget taken;
- `SELECT *` in productiequeries;
- handmatige productie-schemawijzigingen buiten migrations;
- handmatige wijzigingen aan generated of vendorcode.

## 11. Definition of Done

Een wijziging is pas klaar wanneer:

- de user story en acceptatiecriteria traceerbaar zijn afgehandeld;
- client, backend en database gescheiden blijven;
- module- en dependencygrenzen intact zijn;
- classes en methodes één duidelijke verantwoordelijkheid hebben;
- namen, constants en strings aan de standaarden voldoen;
- geen ongewenste vendor- of legacydependency is toegevoegd;
- first-party code zonder errors en nieuwe warnings compileert;
- relevante tests slagen en handmatige controles zijn vastgelegd;
- serialized references intact zijn;
- online data met auth-, autorisatie- en RLS-tests is gecontroleerd;
- gewijzigde hot paths aantoonbaar zijn gemeten;
- documentatie en ADR's zijn bijgewerkt waar nodig;
- de oplevering resterende risico's eerlijk noemt.

## 12. Vooraf toestemming vragen

Vraag expliciete toestemming vóór:

- een andere Unity-versie dan 6000.4.8f1;
- packages of Asset Store-assets toevoegen, verwijderen of upgraden;
- renderpipeline of globale Player/Editor-instellingen wijzigen;
- een nieuwe architectuurlaag, framework of DI-container introduceren;
- een breaking wijziging aan publieke contracts, saveformaten of APIs;
- een destructieve databasemigration of productiondeployment;
- functionele wijzigingen aan RLS, purchases, economy, summoning of
  Arena-ranking;
- storeproduct-ID's of premium-currencyprijzen wijzigen;
- oude code of assets importeren wanneer de noodzaak en dependencies niet
  volledig zijn beoordeeld;
- functionele keuzes die niet door het GDD of een ADR zijn gedekt.
