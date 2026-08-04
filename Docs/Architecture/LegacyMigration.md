# LegacyMigration — clean-start migratie voor Soul Casters

## 1. Doel en status

Dit document beschrijft hoe bruikbare kennis en assets uit het oude
Soul Casters-project gecontroleerd naar het nieuwe Unity-project worden
overgebracht.

De gekozen strategie is een **clean start**:

- het doelproject is een nieuw Unity-project op **Unity 6000.4.8f1**;
- het oude project is uitsluitend een read-only bron voor gedrag, content,
  assets en historische ontwerpkeuzes;
- oude scripts worden niet als basis van de nieuwe runtime gebruikt;
- nieuwe online opslag gebruikt vanaf de eerste implementatie
  **Supabase PostgreSQL**;
- SQLite, obsolete code en tijdelijke kopieën horen niet in het doelproject;
- iedere migratie-eenheid wordt klein, traceerbaar en afzonderlijk
  gevalideerd.

`AGENTS.md`, het actuele GDD en goedgekeurde ADR's blijven leidend. Dit
document versoepelt die regels niet.

## 2. Niet-onderhandelbare uitgangspunten

### 2.1 Bron en doel blijven gescheiden

| Onderdeel | Oude project | Nieuwe project |
| --- | --- | --- |
| Functie | Read-only gedrags- en assetreferentie | Enige actieve productcode |
| Unity-versie | Historische context | Alleen Unity 6000.4.8f1 |
| Scripts | Lezen om gedrag te begrijpen | Opnieuw ontwerpen en implementeren |
| Database | SQLite-prototype hoogstens bestuderen | Supabase PostgreSQL |
| Packages | Inventariseren en licenties controleren | Alleen opnieuw goedgekeurde, gepinde packages |
| Assets | Bron voor selectieve migratie | Alleen gevalideerde, benodigde assets |
| Versiebeheer | Historisch bewijs | Actieve, reviewbare Git-geschiedenis |

Het oude project wordt niet:

- als lokale UPM-package aan het nieuwe project gekoppeld;
- als runtimeassembly gerefereerd;
- onder `Assets/Legacy`, `Assets/Old` of een vergelijkbare archiefmap
  gekopieerd;
- tijdens builds, tests of CI als verborgen dependency gebruikt;
- aangepast om migratieproblemen in het doelproject te omzeilen.

Git en de read-only bron bewaren de historie. De actieve codebase is geen
archief.

### 2.2 Terminologie

- Gebruik in code en documentatie **Soul**, niet *Monster*.
- Gebruik officiële termen uit het GDD en goedgekeurde ADR's.
- Codex verzint geen naam, regel, categorie, valuta, raritygedrag,
  beloningswaarde of andere productterm wanneer die nog niet is besloten.
- Gebruik bij ontbrekende informatie in een inventaris of plan een expliciete
  aanduiding zoals `Besluit nodig` of `[Productterm nog vaststellen]`.
- Voeg zo'n placeholder niet toe aan productiecode, spelerzichtbare tekst,
  persisted contracts of databasekolommen. Stop daar en vraag eerst om een
  productbesluit.

Een technisch werklabel mag alleen intern in migratiedocumentatie worden
gebruikt wanneer:

1. duidelijk staat dat het geen productterm is;
2. het niet in een extern contract terechtkomt;
3. een eigenaar en beslismoment zijn vastgelegd.

## 3. Wat wel en niet wordt gemigreerd

### 3.1 Mogelijke migratiekandidaten

Een onderdeel is alleen kandidaat wanneer het de huidige scope ondersteunt en
de herkomst en licentie duidelijk zijn:

- waarneembaar gameplaygedrag dat overeenkomt met het actuele GDD;
- first-party art, audio, animaties, VFX en authored content;
- scenes, prefabs of ScriptableObject-data waarvan de afhankelijkheden
  beheersbaar zijn;
- goedgekeurde Asset Store-assets die opnieuw volgens hun leverings- en
  licentievoorwaarden kunnen worden geïmporteerd;
- IDs en authoringdata die een bewust, stabiel contract vormen;
- meetresultaten, screenshots, video's en testscenario's die huidig gedrag
  aantonen;
- algoritmische kennis die opnieuw als schone Domain- of Application-code kan
  worden geïmplementeerd.

Een kandidaat is nog geen goedkeuring. Iedere kandidaat krijgt eerst een
eigenaar, reden, doelmodule, afhankelijkheidsanalyse en verificatieplan.

### 3.2 Wat nooit wordt meegenomen

Neem niet over:

- oude scripts of complete scriptmappen via bulk copy;
- SQLite-packages, SQLite-DLL's, databasebestanden, repositories, queries,
  schemahelpers of providerabstractions;
- een SQLite/PostgreSQL-dual-provider;
- code met `[Obsolete]` of calls naar obsolete APIs;
- uitgecommentarieerde implementaties;
- ongebruikte, dubbele of niet-herleidbare assets;
- mappen of bestanden met permanente labels als `Old`, `Backup`, `Copy`,
  `Temp`, `Final`, `V1` of `V2`;
- globale managers, service locators of mutable singletonstate;
- hardcoded spelertekst, verspreide technische strings of magic values;
- oude buildoutput, `Library`, `Temp`, `Obj`, logs en IDE-output;
- API-keys, tokens, aankoopbewijzen, gebruikersdata of andere secrets;
- generated vendorcode die door het project handmatig is aangepast;
- scripts waarvan het enige doel is een ontbrekende reference stil te houden.

Een oud script mag worden gelezen voor begrip. Bruikbare regels worden daarna
als nieuw gedrag beschreven en op de juiste architectuurlaag geïmplementeerd.

### 3.3 Third-party packages

Een package uit het oude project wordt niet gekopieerd alsof het first-party
code is. Per package:

1. leg product, leverancier, versie, bron en licentie vast;
2. bepaal of de huidige GDD-scope het package nodig heeft;
3. controleer compatibiliteit met Unity 6000.4.8f1, Android, iOS en IL2CPP;
4. vraag vooraf toestemming voor installatie;
5. importeer een schone, officiële versie;
6. plaats gebruik achter een eigen adapterassembly;
7. valideer de package-update afzonderlijk.

Dit geldt in ieder geval voor Easy Save 3, Joystick Pack van Fenerax Studios,
Dialogue System en Quest Machine van Pixel Crushers en de Supabase C# SDK.

## 4. Migratieregister

Maak vóór de eerste overdracht een versieerbaar migratieregister. Iedere rij
beschrijft één kleine, reviewbare eenheid.

| Veld | Verplicht doel |
| --- | --- |
| `MigrationId` | Stabiele, unieke referentie |
| `GddFeatureId` | Herkomst in het GDD |
| `SourcePath` | Exact read-only bronpad |
| `SourceType` | Gedrag, content, asset, data of package |
| `TargetPath` | Beoogde locatie in het nieuwe project |
| `Owner` | Verantwoordelijke voor inhoud en validatie |
| `Decision` | Rebuild, import, transform of reject |
| `Dependencies` | Scripts, assets, packages, GUIDs en contracts |
| `LicenseStatus` | Bevestigd, niet van toepassing of geblokkeerd |
| `Verification` | Tests en handmatige controles |
| `Status` | Proposed, approved, in progress, verified of rejected |
| `RemovalEvidence` | Bewijs dat tijdelijke migratietools zijn verwijderd |

Regels voor het register:

- één rij vertegenwoordigt geen volledige feature wanneer die in kleinere,
  onafhankelijke eenheden kan worden opgesplitst;
- een onbekende dependency blokkeert import totdat deze is onderzocht;
- `approved` vereist een GDD-match en een concreet verificatieplan;
- `verified` vereist geslaagde tests en asset-/serializationcontrole;
- afgewezen kandidaten blijven alleen als registerregel bestaan, niet als
  bestand in het doelproject.

## 5. Stapsgewijze migratie

### 5.1 Fase 0 — bron bevriezen en bewijs vastleggen

Voordat iets wordt overgebracht:

1. maak het oude project read-only voor deze migratie;
2. leg de gebruikte Unity-versie en packageversies vast;
3. exporteer geen secrets of gebruikersdata;
4. inventariseer first-party scripts, scenes, prefabs, ScriptableObjects,
   Addressables, art, audio en packages;
5. inventariseer serialized references en assetdependencies;
6. leg relevante schermen en gedragingen vast met screenshots, video,
   reproduceerbare stappen of tests;
7. koppel ieder relevant gedrag aan een GDD-feature en acceptatiecriterium;
8. markeer conflicten met de huidige scope als besluitpunt;
9. registreer alles wat expliciet niet wordt meegenomen.

Het doel van deze fase is bewijs bewaren, niet het oude project opschonen of
repareren.

### 5.2 Fase 1 — schoon doelproject opzetten

Zet eerst de nieuwe fundering neer:

1. maak een nieuw project met Unity 6000.4.8f1;
2. configureer `Visible Meta Files`, `Force Text` en
   `Reduce Version Control Noise`;
3. voeg de afgesproken rootmappen, asmdefs en namespaces toe;
4. houd Domain, Application, Presentation, Infrastructure en Composition
   volgens de toegestane dependencyrichting gescheiden;
5. voeg alleen goedgekeurde packages toe;
6. configureer aparte Edit Mode- en Play Mode-testassemblies;
7. initialiseer de Supabase CLI-root en PostgreSQL-migrations;
8. leg local/development-, staging- en productionomgevingen gescheiden vast;
9. voeg quality gates voor compilerwarnings, analyzers, tests en builds toe;
10. maak een werkende minimale Bootstrap-scene.

Pas na een groen fundament start featuremigratie.

### 5.3 Fase 2 — gedrag karakteriseren

Karakterisering beschrijft wat behouden moet blijven, niet hoe de oude code het
deed.

Per gedrag:

1. beschrijf Given–When–Then of Arrange–Act–Assert;
2. noteer zichtbare input, output, stateovergang en foutgedrag;
3. koppel het scenario aan een bestaand acceptatiecriterium;
4. markeer historisch gedrag dat niet door het GDD wordt bevestigd;
5. automatiseer het scenario op de laagste zinvolle testlaag;
6. laat een producteigenaar eventuele verschillen besluiten;
7. implementeer de nieuwe variant zonder runtime-afhankelijkheid van de bron.

Voorbeelden van geschikte karakterisering:

- Momentum verandert volgens een reeds bevestigd combat-event;
- een Soul krijgt alleen de door zijn definitie toegestane skills;
- offline campaignstate blijft lokaal beschikbaar;
- een gast kan geen Arena- of premiumactie uitvoeren;
- Supabase-state wint van een afwijkende Easy Save-cache.

Deze voorbeelden mogen geen ontbrekende percentages, prijzen, rarityregels of
andere productwaarden invullen. Gebruik uitsluitend bevestigde waarden.

### 5.4 Fase 3 — functionaliteit opnieuw implementeren

Implementeer per verticale, kleine slice:

1. pure invarianten in Domain;
2. één doelgerichte use-case in Application;
3. consumer-owned ports voor benodigde opslag of externe diensten;
4. adapters in Infrastructure;
5. dunne Unity-presentatie;
6. koppeling in Composition;
7. bijbehorende Edit Mode-, Play Mode-, database- en functietests;
8. validatie tegen acceptatiecriteria.

De nieuwe implementatie:

- gebruikt geen namespaces, types of assemblies uit het oude project;
- gebruikt geen algemene `LegacyAdapter` als permanente escape hatch;
- houdt vendor-SDK's achter gerichte adapters;
- maakt geen abstractions uitsluitend om oud en nieuw tegelijk te ondersteunen;
- verwijdert tijdelijke migratiecode in dezelfde slice zodra de overdracht is
  voltooid.

Omdat dit een clean start is, hoort `SoulCasters.Legacy` niet in het
doelproject. Als later toch een tijdelijke runtimebridge noodzakelijk blijkt,
is dat een architectuurwijziging die eerst expliciete toestemming en een ADR
vereist.

### 5.5 Fase 4 — assets selectief migreren

### Beslisvolgorde

Gebruik per asset deze volgorde:

1. **Opnieuw importeren:** voor vendorassets uit de officiële bron.
2. **Selectief kopiëren met metadata:** voor first-party assets waarvan GUID en
   onderlinge references bewust behouden moeten blijven.
3. **Transformeren via Editor-tool:** voor serialized data die naar een nieuw
   contract moet worden omgezet.
4. **Opnieuw authoren:** voor kleine assets met complexe of vervuilde legacy-
   dependencies.
5. **Afwijzen:** wanneer waarde, licentie of afhankelijkheden onvoldoende
   duidelijk zijn.

### Regels voor `.meta` en GUIDs

- Behoud bij selectieve first-party migratie asset en bijbehorend
  `.meta`-bestand als één eenheid wanneer bestaande onderlinge references
  behouden moeten blijven.
- Regenereer een bestaand `.meta`-bestand nooit om een fout te verbergen.
- Controleer vooraf op GUID-conflicten in het doelproject.
- Verplaats of hernoem geïmporteerde Unity-assets daarna via de Unity Editor.
- Kopieer niet blind alle dependencies wanneer daardoor scripts, packages of
  ongebruikte content meekomen.
- Valideer iedere batch op ontbrekende references en onverwachte duplicaten.
- Laat Unity de batch volledig importeren voordat validatie begint.

### Scenes, prefabs en ScriptableObjects

Een scene, prefab of ScriptableObject met oude scriptreferences wordt niet
zonder analyse overgezet.

Kies één van deze veilige routes:

- bouw het object opnieuw met nieuwe componenten;
- importeer alleen de scriptloze visuele hiërarchie;
- exporteer relevante waarden naar een neutraal, versieerbaar
  migratiecontract;
- gebruik een tijdelijke Editor-only migratietool die brondata leest en nieuwe
  assets aanmaakt.

Een tijdelijke migratietool:

- staat in een Editor-only assembly;
- draait niet in een Player-build;
- valideert input en rapporteert iedere niet-gemapte waarde;
- ondersteunt preview of dry run;
- overschrijft geen handgemaakte content zonder bevestiging en herstelpad;
- heeft een migratietaak en verwijdercriterium;
- wordt verwijderd zodra alle bijbehorende assets zijn geverifieerd.

### 5.6 Fase 5 — serialized data veilig overzetten

Unity-serialization vraagt expliciete controle. Een succesvolle compile is
geen bewijs dat data intact is.

Controleer per batch:

- MonoBehaviour-scriptreferences;
- serialized fields en objectreferences;
- nested prefabs en prefab overrides;
- ScriptableObject-references;
- managed references via `[SerializeReference]`;
- animation events en clipbindings;
- UnityEvents en persistent callbacks;
- Input Actions, tags, layers en scene-IDs;
- Addressables-groepen, labels, keys en dependencies;
- Dialogue System- en Quest Machine-content;
- buildprofielen en scenevolgorde.

Gebruik `[FormerlySerializedAs]` alleen voor een echte serialized-fieldrename.
Het attribuut migreert geen class, namespace of assembly.

Gebruik `[MovedFrom]` alleen wanneer een ondersteunde typeverplaatsing binnen
de nieuwe implementatie dat vereist. Gebruik het niet als reden om oude
runtimecode mee te nemen.

Wanneer attributen niet volstaan:

1. maak een expliciete Editor-migratie;
2. maak vooraf een Git-checkpoint;
3. voer een dry run uit;
4. migreer een kleine batch;
5. reserializeer bewust;
6. inspecteer de diff;
7. open en valideer ieder geraakt assettype;
8. verwijder de tool na voltooiing.

Handmatige massale YAML search-and-replace is geen standaard
migratiestrategie.

### 5.7 Fase 6 — data en backend

Het oude SQLite-prototype is alleen een bron voor:

- bestaande use-cases;
- historische veldbetekenissen;
- noodzakelijke invarianten;
- testscenario's voor Arena-PvP.

Het SQLite-schema wordt niet automatisch het PostgreSQL-domeinmodel. Ontwerp
PostgreSQL opnieuw vanuit het actuele GDD, beveiligingsregels en
server-authority.

Voor het nieuwe project:

1. maak iedere schemawijziging als nieuwe file in
   `supabase/migrations/`;
2. voeg primary keys, foreign keys, constraints, indexes, grants, RLS,
   policies en tests samen met de tabel toe;
3. houd server-only data in een niet-exposed schema;
4. laat waardevolle mutaties via geauthenticeerde Edge Functions en atomische
   serveroperaties lopen;
5. valideer met een schone lokale reset, database-tests en lint;
6. promoveer pas daarna naar staging;
7. gebruik geen SQLite-driver, `.db`-bestand of SQLite-importcode in de Unity-
   client of releasepipeline.

Wanneer historische data werkelijk moet worden overgezet, vereist dit vooraf
een apart, goedgekeurd datamigratieplan. Dat plan bevat bronclassificatie,
mapping, validatie, idempotency, privacy, proefrun, reconciliatie en rollback.
Een dergelijk besluit volgt niet automatisch uit dit document.

## 6. Batchgrootte en change control

Een migratie-PR bevat bij voorkeur één samenhangende slice:

- één klein gedrag met tests;
- één assetfamilie met bekende dependencies; of
- één gecontroleerde datatransformatie.

Combineer niet:

- package-upgrades met grote assetmigraties;
- Unity-upgrades met featuremigraties;
- brede reserialisatie met nieuwe gameplay;
- databasecontractwijzigingen met ongerelateerde clientrefactors;
- meerdere productbesluiten zonder afzonderlijke goedkeuring.

Iedere PR vermeldt:

- migratie-ID en GDD-feature-ID;
- waarom het onderdeel wordt behouden;
- wat bewust niet is meegenomen;
- oude en nieuwe waarneembare werking;
- geraakte assets, assemblies en contracts;
- uitgevoerde tests;
- serialization- en platformcontrole;
- open risico's en terugvalpad.

## 7. Verificatie per migratie-eenheid

Een eenheid is pas `verified` wanneer alle relevante punten slagen:

### Code en architectuur

- geen oude runtimecode of legacyreference;
- geen SQLite-reference;
- dependencyrichting en asmdefs zijn geldig;
- geen nieuwe warning, obsolete API of onbeheerde TODO;
- publieke contracts bevatten geen vendortypes;
- nieuwe code voldoet aan `Docs/Standards/CodeStyle.md`.

### Gedrag

- alle gekoppelde acceptatiecriteria hebben bewijs;
- characterization- en regressietests slagen;
- afwijkingen zijn expliciet besloten;
- geen onbesliste productregel is door de implementatie ingevuld.

### Unity-assets

- geen Missing Scripts;
- geen ontbrekende serialized references;
- prefabs en overrides zijn intact;
- scenes en ScriptableObjects openen zonder relevante fouten;
- Addressables Analyze en Build Layout zijn gecontroleerd wanneer geraakt;
- asset en `.meta` zijn correct gekoppeld;
- vendorlicentie en herkomst zijn vastgelegd.

### Data en online diensten

- migrations werken vanaf een schone lokale database;
- grants, RLS, constraints en serverfuncties zijn getest;
- stagingcontracten werken met de clientadapter;
- waardevolle state blijft server-authoritative;
- geen secrets of productiegegevens zijn gemigreerd.

### Platform

- relevante Edit Mode- en Play Mode-tests slagen;
- Android Development Build slaagt;
- iOS-build of compilecontrole slaagt wanneer platformcode is geraakt;
- IL2CPP en vendorintegraties zijn gecontroleerd waar relevant;
- gewijzigde mobile hot paths zijn geprofiled.

## 8. Stopcriteria

Stop de betreffende migratie-eenheid en vraag om een besluit wanneer:

- het GDD en oud gedrag elkaar tegenspreken;
- een productterm, waarde of stateovergang niet is besloten;
- eigendom of licentie van een asset onduidelijk is;
- een asset onverwacht oude scripts of ongewenste packages vereist;
- behoud van GUIDs tot een conflict leidt;
- een migratie publieke contracts of saveformaten moet breken;
- data met economy-, aankoop-, account- of PvP-waarde niet betrouwbaar kan
  worden gevalideerd;
- een package niet aantoonbaar werkt met Unity 6000.4.8f1 of de doelplatforms;
- migratie alleen mogelijk lijkt door SQLite of obsolete code mee te nemen.

Maak zulke blokkades zichtbaar. Voeg geen stilzwijgende fallback of
verzonnen standaard toe.

## 9. Herstelstrategie

Herstelbaarheid komt uit kleine commits en reproduceerbare importstappen:

- maak vóór reserialisatie of geautomatiseerde assettransformatie een
  Git-checkpoint;
- houd migratiebatches klein en zelfstandig terug te draaien;
- bewaar oorspronkelijke bronassets alleen in de read-only bron;
- documenteer de exacte importer- en packageversie;
- verwijder of overschrijf de bron nooit als onderdeel van doelmigratie;
- gebruik bij een fout een gereviewde correctie of draai de betreffende
  migratiecommit terug;
- gebruik geen dubbele actieve implementatie als permanente rollback.

Voor databasewijzigingen geldt het migration- en releasebeleid uit
`AGENTS.md`; geïmproviseerde productie-edits zijn verboden.

## 10. Definitieve clean-start-gate

De clean-start migratie is voltooid wanneer:

- alle releasefeatures uitsluitend nieuwe first-party runtimecode gebruiken;
- het doelproject geen `Legacy`, `Old`, `Backup`, `Copy`, `Temp`, `V1` of
  `V2`-archiefzone bevat;
- geen SQLite-package, namespace, query, databasebestand of buildartifact
  resteert;
- geen obsolete API of obsolete callsite resteert;
- alle tijdelijke Editor-migratietools zijn verwijderd;
- alle benodigde assets een bekende eigenaar, bron en licentiestatus hebben;
- alle scenes, prefabs, ScriptableObjects en Addressables vrij zijn van
  ontbrekende references;
- Supabase PostgreSQL en Edge Functions de online contracts leveren;
- Easy Save 3 alleen device-instellingen, cache en toegestane offline
  voortgang beheert;
- acceptatiecriteria traceerbaar zijn getest;
- Android- en iOS-releaseprofielen uitsluitend goedgekeurde content bevatten;
- het oude project niet nodig is om het nieuwe project te bouwen, testen of
  draaien.

## 11. Praktische checklist voor Codex

Vóór een migratietaak:

- [ ] Lees GDD-feature, acceptatiecriteria, `AGENTS.md` en relevante ADR's.
- [ ] Zoek de migratie-ID en controleer eigenaar en licentie.
- [ ] Inspecteer bron uitsluitend read-only.
- [ ] Breng asset-, package-, script- en serialized dependencies in kaart.
- [ ] Leg onbesliste producttermen voor aan de projecteigenaar.
- [ ] Kies rebuild, import, transform of reject.

Tijdens de taak:

- [ ] Houd de slice klein.
- [ ] Schrijf gedrag opnieuw op de juiste architectuurlaag.
- [ ] Neem geen oud script, SQLite of obsolete code mee.
- [ ] Behoud relevante `.meta`/GUID-relaties bewust.
- [ ] Valideer iedere transformatie en rapporteer niet-gemapte data.
- [ ] Voeg tests toe op de laagste zinvolle testlaag.

Na de taak:

- [ ] Controleer compile- en analyzerwarnings.
- [ ] Draai relevante Edit Mode-, Play Mode-, database- en functietests.
- [ ] Scan op Missing Scripts en ontbrekende references.
- [ ] Open en controleer geraakte assets en scenes.
- [ ] Bouw voor de relevante platformen.
- [ ] Profileer geraakte hot paths.
- [ ] Werk het migratieregister en bewijs bij.
- [ ] Verwijder tijdelijke migratiecode en tooling.
