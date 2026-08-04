# Unity-architectuur — Soul Casters

## 1. Doel en status

Dit document beschrijft de beoogde clientarchitectuur voor Soul Casters in
Unity **6000.4.8f1**. Het is het verdiepende ontwerp achter de beknopte
instructies in:

- `Assets/_SoulCasters/AGENTS.md`;
- `Assets/_SoulCasters/Runtime/AGENTS.md`;
- `Assets/_SoulCasters/Editor/AGENTS.md`.

De client wordt mobile-first ontwikkeld voor Android en iOS in landscape.
Beweging gebruikt een virtuele joystick; toetsenbord en muis blijven bruikbaar
voor ontwikkeling en ondersteunde desktopinvoer. Controllerondersteuning is
geen onderdeel van de huidige scope.

Dit is een nieuw Unity-project. De architectuur hoeft het oude project niet
compatibel te houden. Bestaande code, scenes en assets worden alleen gericht
overgenomen nadat zij aantoonbaar nodig, begrijpelijk, compatibel en schoon
zijn. Zie `Docs/Architecture/LegacyMigration.md`.

## 2. Ontwerpprincipes

1. **Featurecohesie:** code die om dezelfde spelreden verandert, staat bij
   dezelfde module.
2. **Afhankelijkheden naar binnen:** spelregels kennen Unity, Supabase,
   opslagproviders en UI niet.
3. **Expliciete grenzen:** asmdefs dwingen architectuur af; een mapnaam alleen
   doet dat niet.
4. **Dunne Unity-laag:** MonoBehaviours vertalen lifecycle en presentatie naar
   testbare use-cases.
5. **Adapters voor leveranciers:** first-party code is niet verspreid
   afhankelijk van Asset Store- of backend-SDK's.
6. **Authoring is geen runtime:** Editor-tools ondersteunen contentproductie,
   maar bevatten geen noodzakelijke gameplay.
7. **Meetbare mobile performance:** optimalisaties volgen profilerdata op
   doelapparaten.
8. **Git is het archief:** vervangen of ongebruikte code blijft niet als
   permanente legacy in de actieve codebase.

## 3. Unity-projectstructuur

Maak mappen pas wanneer zij inhoud krijgen. De doelstructuur is:

```text
Assets/
├── _SoulCasters/
│   ├── AGENTS.md
│   ├── Runtime/
│   │   ├── AGENTS.md
│   │   ├── Core/
│   │   ├── Accounts/
│   │   │   └── Application/
│   │   ├── SaveSync/
│   │   │   └── Application/
│   │   ├── Input/
│   │   │   └── Application/
│   │   ├── Presentation/
│   │   ├── Infrastructure/
│   │   └── Composition/
│   ├── Editor/
│   │   └── AGENTS.md
│   ├── Tests/
│   │   ├── EditMode/
│   │   └── PlayMode/
│   ├── Content/
│   ├── Scenes/
│   ├── Settings/
│   └── Sandbox/
├── ThirdParty/
│   └── <Vendor>/<Product>/
├── Editor Default Resources/  # gedocumenteerde vendoruitzondering
└── Gizmos/                    # gedocumenteerde vendoruitzondering

Packages/
ProjectSettings/
```

De featuremappen direct onder `Runtime/` zijn bounded contexts. Iedere feature
voegt alleen de lagen toe die zij werkelijk nodig heeft; Wave 0 bevat daarom
bijvoorbeeld `Accounts/Application/`, `SaveSync/Application/` en
`Input/Application/` zonder lege laagmappen. `Runtime/Presentation/` bevat de
kleine, module-overstijgende Bootstrap-presentatie.
`Runtime/Infrastructure/` bevat alleen gedeelde technische providers en
leveranciersadapters. Feature-eigen presentatie of infrastructuur blijft bij
de feature wanneer zij nergens anders wordt gebruikt.
De genoemde modules zijn start-bounded-contexts, geen volledige
featurechecklist. Voeg of wijzig een modulegrens alleen op basis van actuele
GDD-behoefte en leg een architectuurwijziging vast in een ADR.

Een grote module mag intern worden gesplitst in:

```text
<Feature>/
├── Domain/
├── Application/
├── Presentation/
├── Infrastructure/
└── Tests/
```

Maak deze lagen niet automatisch voor iedere kleine feature. Begin met de
kleinste samenhangende assembly en splits pas wanneer een dependency-,
testbaarheid- of compilegrens dit rechtvaardigt.

## 4. Lagen en dependencyrichting

De pijlen hieronder betekenen: de bronassembly mag de doelassembly als
compile-time dependency refereren.

```mermaid
flowchart TD
    Composition --> Presentation
    Composition --> Infrastructure
    Composition --> Application
    Composition --> Domain
    Presentation --> Application
    Infrastructure --> Application
    Infrastructure -->|mapping| Domain
    Application --> Domain
```

| Laag | Verantwoordelijkheid | Kent niet |
| --- | --- | --- |
| Domain | Entities, value objects, invarianten, berekeningen en domeinevents | Unity, UI, Supabase, Easy Save en vendor-SDK's |
| Application | Use-cases, commands, queries, orchestration en providerports | Concrete providers, MonoBehaviours en vendor-SDK's |
| Presentation | Views, presenters, input, animatie, audio en visuele feedback | Concrete persistence, backend en aankopen |
| Infrastructure | Implementaties van Application-ports, DTO-mapping en providers | UI en gameplaybesluiten |
| Composition | Startup, lifetimes en het koppelen van ports aan implementaties | Nieuwe businessregels |
| Editor | Authoring, inspectie, validatie, import en eenmalige migratie | Verplichte Player-functionaliteit |

Domain en Application zijn pure C# met `No Engine References`. Infrastructure
mag Domain alleen gericht kennen voor mapping naar bestaande value objects;
nieuwe spelregels horen daar niet. Presentation publiceert intentie naar
Application en vertaalt resultaten naar beeld en geluid. Presentation-facing
commands en resultaten zijn Application-eigen contractmodellen; zij exposen
geen Domain-types die alsnog een directe Presentation-naar-Domain-reference
vereisen.

## 5. Featuremodules en contracteigenaarschap

Een module bezit haar eigen:

- domeinbegrippen en invarianten;
- use-cases;
- publieke commands, queries en events;
- technische ports die zij nodig heeft;
- tests;
- presentatie en feature-eigen configuratie.

Een producer bepaalt niet automatisch het consumercontract. Een
repositoryinterface staat bijvoorbeeld in Application, omdat die laag de
behoefte definieert; de Supabase- of cacheadapter implementeert het contract.

Modules communiceren niet via elkaars interne classes en ook niet via een
globale string- of object-eventbus. Gebruik een klein openbaar contract of een
sterk getypeerd event wanneer echte samenwerking nodig is. Vermijd
bidirectionele moduledependencies. Trek een contract alleen naar `Core` wanneer
het een stabiel, dependencyvrij begrip is dat daadwerkelijk door meerdere
modules wordt gedeeld.

## 6. Assembly Definitions

First-party productiecode mag niet in `Assembly-CSharp` of
`Assembly-CSharp-Editor` terechtkomen. Gebruik naam en Root Namespace:

```text
SoulCasters.<Feature>[.<Layer>]
```

Een mogelijke startset:

| Assembly | Doel |
| --- | --- |
| `SoulCasters.Core` | Kleine dependencyvrije, gedeelde primitieve contracts |
| `SoulCasters.<Feature>.Domain` | Pure regels van een grote feature |
| `SoulCasters.<Feature>.Application` | Use-cases en ports |
| `SoulCasters.<Feature>.Presentation` | Unity-presentatie |
| `SoulCasters.Combat.Domain` | Pure encounter-, turn-, damage-, effect-, Momentum-, AI- en bossregels |
| `SoulCasters.Combat.Application` | Combat-use-cases, read models en technische ports |
| `SoulCasters.Combat.Presentation` | CombatShell, HUD, QTE, camera, animatie en feedback |
| `SoulCasters.Stats.Domain` | Pure statformules en gedeelde, dependencyvrije statprojecties |
| `SoulCasters.Souls.Domain` | `SoulData`, `SoulInstance`, collectie-invarianten en Soul-progressieregels |
| `SoulCasters.Souls.Application` | Soulcollectie-use-cases, read models en persistenceports |
| `SoulCasters.Gems.Domain` | `GemData`, `GemInstance`, slots, sets, upgrades en bearerregels |
| `SoulCasters.Gems.Application` | Geminventory-, equip-, upgrade-, lock- en sell-use-cases en ports |
| `SoulCasters.Inventory.Application` | Resource- en inventory-readmodels voor feature-use-cases |
| `SoulCasters.Summoning.Application` | Summoncommands, resultaten, historie en gatewaycontract |
| `SoulCasters.Rewards.Application` | Encountertickets, transcripts, rewardsummary en rewardgateway |
| `SoulCasters.WaveThree.Presentation` | Soul-, Gem-, summon- en rewardpresentatie voor Wave 3 |
| `SoulCasters.Infrastructure.Supabase` | Supabase-client, DTO's en mapping |
| `SoulCasters.Infrastructure.LocalPersistence` | Providerneutrale lokale identifiers en technische primitives |
| `SoulCasters.Infrastructure.EasySave3` | Enige directe Easy Save 3-adapter |
| `SoulCasters.Infrastructure.PixelCrushers` | Dialogue System- en Quest Machine-adapters |
| `SoulCasters.Infrastructure.FeneraxJoystick` | Joystickadapter |
| `SoulCasters.Composition` | Expliciete composition root |
| `SoulCasters.Editor` | Projectbrede Editor-tools |
| `SoulCasters.Tests.EditMode` | Pure en Edit Mode-tests |
| `SoulCasters.Tests.PlayMode` | Lifecycle-, scene- en frametests |

Gebruik GUID-referenties voor first-party asmdefs. Schakel `No Engine
References` in voor Domain en Application. Editorassemblies gebruiken
`Include Platforms: Editor`; platformadapters beperken hun platforms
expliciet. Zet `Allow Unsafe Code` niet aan zonder gemeten en goedgekeurde
reden.

Maak niet één assembly per script. Een assembly is een echte compile- en
dependencygrens. Gebruik Version Defines of asmdef constraints voor optionele
package- en platformgrenzen in plaats van verspreide `#if`-blokken.

## 7. Composition en startup

De Bootstrap-scene is de zichtbare entry point van de client:

1. valideer de vereiste configuratie;
2. maak provideradapters en langlevende services;
3. koppel concrete implementaties aan Application-ports;
4. start profiel-, sessie- en syncuse-cases;
5. laad de eerste frontend- of gameplay-scene.

Gebruik geen verborgen `RuntimeInitializeOnLoadMethod` als composition root en
geen verspreide `DontDestroyOnLoad`-singletons. Een persistent object heeft één
eigenaar, lifetime en disposal-/resetpad. Bij een scenechange annuleert de
eigenaar scenegebonden async werk.

`RuntimeInitializeOnLoadMethod` met `SubsystemRegistration` mag alleen een
kleine, deterministische reset van onvermijdelijke static state uitvoeren. Het
mag ontbrekende startuparchitectuur niet maskeren.

## 8. Unity-objecten en configuratie

MonoBehaviours zijn adapters voor lifecycle, input, physics en presentatie.
Complexe gameplayregels blijven in pure C#-objecten. Verplichte scene- en
assetreferences worden via private serialized fields of Composition geleverd.
Globale `Find*`-calls zijn geen dependencymechanisme.

ScriptableObjects bevatten authoringdata en immutable definitions, bijvoorbeeld
`SoulDataAsset`, `SkillDataAsset` en `MomentumRules`. Owned `SoulInstance`-data,
combatstate, voortgang, premium currency en officiële accountstate zijn
runtimedata en worden nooit in bronassets teruggeschreven.

Designerwaarden kunnen uit ScriptableObjects komen. Waarden die economie,
aankopen, summoning of Arena beïnvloeden en server-authoritative moeten zijn,
komen uit gevalideerde backenddata.

### Wave-3 content- en runtimeprojectie

`SoulData` is de enige canonieke blueprint voor een Soul als ally, enemy, boss
of summonresultaat. Een permanent account bezit per `SoulData` maximaal één
`SoulInstance`; een enemy gebruikt dezelfde blueprint met afzonderlijke
encounterstate en maakt geen owned instance. De officiële rollen zijn
`Attacker`, `Defender`, `Support` en `Controller`.

De Soulcaster blijft een eigen profielbegrip. Zij krijgt level 1 t/m 40 en zes
persistente Gem Slots, maar geen Soul-rarity, fragments, evolutie of
duplicate-conversie. `GemBearerReference` adresseert daarom expliciet een
`SoulInstance` of het Soulcasterprofiel zonder beide modellen samen te voegen.

Composition vertaalt `SoulData` plus een eventuele `SoulInstance`, of het
Soulcasterprofiel, naar het bestaande immutable `CombatantSnapshot`. Combat
kent geen collectionrepositories, Supabase-DTO's, ScriptableObjects of
accountmutaties. Een encounter bevriest de projectie; latere collection- of
Gemwijzigingen muteren de actieve encounter niet.

De publieke Wave-3-contracten wonen in de toepasselijke Application-assembly:
`SoulCollectionReadModel`, Soulcommands en -ports; `GemInventoryReadModel`,
Gemcommands en -ports; `SummonCommand`, `SummonResult`, summonhistorie en
`ISummoningGateway`; plus encounterticket-, transcript-, rewardsummary- en
`IRewardGateway`-contracts. Presentation spreekt geen provider direct aan.
Zie ADR-0009 voor ownership, Gembeleid, rewardreplay en de permanente-
accountgrens.

Nieuwe Soulcontent wordt centraal geauthord in `SoulDataAsset`; nieuwe skills
in `SkillDataAsset` met een inline effectenlijst. De designer kiest vaste
Passive-, Basic-, Normal- en Special-slots en Evo 0-5 model-/portraitvarianten.
Eenzelfde evolutionportrait wordt zowel in SoulHub als Combat gebruikt.
Combatant-ID's zijn geen designerdata: Combat projecteert ze deterministisch uit
team en SoulData, met een suffix wanneer dezelfde Soul meermaals voorkomt.
Basisstats en de stat-specifieke levelcurve zijn centrale Domain-regels en
worden in de SoulData Inspector alleen-lezen getoond. Rarity volgt daarna voor
de vier primaire stats; evolution en level verhogen uitsluitend HP, Attack en
Defense. Gem-/runemodifiers worden als laatste toegepast. Rolemultipliers zijn
tot een afzonderlijk balansbesluit neutraal.
`SoulCatalogAsset` en `SkillCatalogAsset` worden bij assetwijzigingen
deterministisch gesynchroniseerd en blokkeren dubbele stabiele IDs. Zij zijn
designerindexen; `WaveThreeCatalogAsset` blijft het gevalideerde
release-manifest voor backend- en accountcontracten.

Combat ontvangt uitsluitend immutable snapshots. `VisualContentId` selecteert
het actuele evolutiemodel via een project-owned adapter, terwijl `ContentId`
de Soulidentiteit behoudt. Ruwe vendorprefabs worden alleen als runtime-instance
gewrapt en vendorbestanden worden niet gewijzigd. Soul- en skillnamen,
omschrijvingen en lore gebruiken uitsluitend de `Souls` Localization Table;
skillnamen en skillomschrijvingen gebruiken uitsluitend `SkillTable`;
algemene Combat-UI blijft in `CombatPrototype`.

## 9. Scenes en wereldcontent

Gebruik één Bootstrap-scene. Andere scenegroepen zijn:

- Frontend voor hoofdmenu, Soul Book, team, inventory en shop;
- Campaign voor de lineaire open wereld;
- Dungeons voor authored dungeonwerelden;
- Arena voor asynchrone PvP-presentatie.

Een scene-set is zelfstandig laadbaar en bevat geen tweede Bootstrap,
EventSystem, inputroot of audioroot. Cross-scenecommunicatie gebruikt stabiele
IDs, Application-state of doelgerichte events, nooit directe serialized
references tussen scenes.

Grote campaigngebieden mogen worden verdeeld in Environment, Gameplay en
Lighting scenes als streaming of samenwerking dat vereist. Leg zo'n set vast
in een `AreaSceneSet`-manifest met child scenes, laadvolgorde, active scene en
handle-eigenaar.

### Wave-2 CombatShell

Wave 2 gebruikt één additieve `CombatShell` achter de bestaande Bootstrap-,
frontend-, CampaignShell- en area-scenes. Bootstrap, CampaignShell en de
actieve area blijven tijdens Combat geladen maar worden gesuspendeerd.
CombatShell bezit arena, combatcamera, HUD, teamselectie, QTE en lokale
resultaatpresentatie; het bevat geen tweede Bootstrap, EventSystem, inputroot
of audioroot.

Een Bootstrap-owned combatcoordinator implementeert het bestaande
`IEncounterRequestSink`-contract. Campaign kent daardoor geen Combat-types.
De coordinator bewaakt single-flight, scenehandles, cancellation en exact
herstel van active scene, spelertransform, Campaign-camera, HUD, interacties
en inputcontext. De toegestane inputtransities zijn uitsluitend `Campaign →
Blocked → Combat ↔ QTE → Combat → Blocked → Campaign`. Een request voltooit
pas na unload en volledig Campaignherstel; retries resetten dezelfde shell.

Combatresultaten zijn in Wave 2 lokaal en niet-authoritative. De shell of
coordinator schrijft geen reward, defeated-worldstate, storyprogressie,
accountdata, Soulcollectie, economy of Arena-resultaat. Alleen additieve
devicevoorkeuren mogen via een Application-port naar de bestaande Easy Save-
adapter. Zie ADR-0008 voor de volledige contract-, timing- en deferralgrens.

Wave 3 verandert die Combatresultaatautoriteit niet. Een aparte Rewards-
use-case kan vóór de encounter een server-issued ticket ophalen en na afloop
het begrensde beslis-/QTE-transcript aanbieden. De serverreplay, niet
`CombatOutcome`, beslist of XP en loot officieel worden toegekend. Ticket- en
transcriptopname blijven buiten Combat.Domain en zijn nooit een directe write
vanuit CombatShell.

Voor lokale visuele en interactionele authoring bestaat daarnaast
`Scenes/Development/CombatSandbox.unity`. Deze development-only scene bevat
geen kopie van arena, HUD, camera of combatregels. Zij bezit uitsluitend een
lokale composition/input-root en één EventSystem, valideert een configureerbare
`SoulDataCombatContentSource` plus encounter en laadt vervolgens de echte
`CombatShell` additief. Daardoor worden UI-, camera-, animatie-, QTE- en
feedbackwijzigingen altijd tegen dezelfde shell getest als Campaign-combat.
De sandbox gebruikt alleen in-memory instellingen/resultaten en staat niet in
release-buildsettings.
De bron bewaart geen foutgevoelige handmatige default-team-ID-lijst: de
teameditor kiest als beginformatie automatisch de Soulcaster en maximaal drie
beschikbare Souls, maar laat daarna altijd één tot vier teamleden toe.

## 10. Assets en Addressables

Gebruik prefabs voor herbruikbare objectstructuren en serialized references
voor vaste dependencies. Addressables is een oplossing voor gemeten
loading-, memory-, lifecycle- of deliverybehoeften, niet een automatische map
voor iedere Soul of dungeon. Voeg Addressables alleen toe nadat packagekeuze
en versie expliciet zijn goedgekeurd en gepind.

Iedere asset- en scenehandle heeft één eigenaar. Voorkom dubbele insluiting via
een directe scene-/prefabreference én Addressables. Controleer Analyze en Build
Layout op duplicate dependencies, bundlegrootte en lifecycle.

`Resources` vereist een expliciet besluit. `StreamingAssets` is alleen bedoeld
voor bestanden die in hun oorspronkelijke formaat beschikbaar moeten blijven.

## 11. Leveranciers en integraties

Bekende leveranciersgrenzen zijn:

- Fenerax Studios Joystick Pack;
- Moodkie Easy Save 3;
- Pixel Crushers Dialogue System en Quest Machine;
- Supabase;
- mobiele aankoopproviders.

Vendorcontent blijft gescheiden onder `Assets/ThirdParty/` of op de door Unity
of de leverancier vereiste vaste locatie. `Assets/Editor Default Resources/`
en `Assets/Gizmos/` zijn de twee geregistreerde uitzonderingen: hun inhoud
blijft vendor-owned, maar Unity zoekt deze speciale mappen alleen direct onder
`Assets/`. Gedeelde first-party adapters staan in
`Runtime/Infrastructure/<Vendor>/`. Alleen zo'n adapter refereert vendortypes;
de rest van de game kent eigen interfaces en modellen.
Beperk plugin-DLL's tot de werkelijk ondersteunde importplatformen. Schakel
`Auto Referenced` uit wanneer dit veilig kan en laat alleen de
adapter-assembly de DLL via `Override References` refereren.

Leg per leverancier versie, bron, licentie, importdatum, lokale afwijkingen en
adapterassembly vast. Test updates afzonderlijk op Editor, Android, iOS en
IL2CPP. Een SDK-update is geen bijzaak binnen een gameplayfeature.

## 12. UI, input en tekst

Presentatie vertaalt Application-state naar views. UI-scripts bevatten geen
economy-, save-, summoning- of combatregels en roepen geen providers direct
aan. Houd schermcontrollers klein en splits complexe schermen in presenters en
gerichte viewcomponenten.

Spelertekst gebruikt Unity Localization String Table Collections per domein,
zoals Combat, Inventory, Shop en Accounts, zodra het package expliciet is
goedgekeurd en geïnstalleerd. Technische keys, scene-IDs, product-IDs en
animatorparameters hebben kleine catalogi bij hun eigenaar. Gebruik geen
globale `Strings.cs` en voeg bij een ontbrekend localizationpackage geen
verspreide hardcoded fallbacktekst toe.

Wave 3 scheidt de `SoulHub`-collectie voor scherm-, actie-, status- en
veldlabels van de `Souls`-collectie voor canonieke Soulnamen, omschrijvingen,
lore, skillnamen en skillomschrijvingen. De SoulHub-builder migreert bestaande
Soulteksten eenmalig, voegt daarna alleen ontbrekende Soulkeys toe en
overschrijft nooit handmatig geschreven vertalingen in `Souls`.

Input loopt via eigen contracts. Het virtuele joystickpakket blijft achter een
adapter, zodat inputregels en tests geen Fenerax-types vereisen. Gebruik
generated Input System-wrappers in plaats van losse actionnamen wanneer het
package is goedgekeurd en geïnstalleerd.
Wave 2 voegt een klein `ITouchActionSink`-contract toe aan Input.Application;
alleen de Fenerax-adapter vertaalt combat- en QTE-touchintenties naar de
gedeelde inputbron. CombatShell maakt geen eigen inputbron aan.

Valideer Canvas-scaling, safe areas en cutouts op representatieve telefoon- en
tabletverhoudingen. Touch targets blijven bruikbaar en geen essentiële flow
mag uitsluitend van hover of muisinvoer afhangen.

## 13. Mobile performance en async

Profileer CPU, GPU, GC Alloc en geheugen in Development Builds op
representatieve apparaten. Belangrijke hot paths zijn framecallbacks,
combatberekeningen, UI-lijstbinding, physics, world streaming en
save-/syncserialisatie.

Streef in stabiele gameplayloops naar geen allocaties per frame. Verwijder
gemeten allocaties door tijdelijke collections, LINQ, closures, boxing,
stringopbouw en overmatig loggen. Gebruik pooling alleen voor aantoonbaar vaak
gemaakte tijdelijke objecten en reset de volledige objectstate bij release.

Netwerk-, opslag- en assetloading blokkeren de main thread niet. Scenegebonden
werk ondersteunt cancellation; fire-and-forget werk heeft een expliciete
eigenaar die exceptions observeert. Gebruik Jobs, Burst, ECS of een aangepaste
Player Loop pas na profilerbewijs en een architectuurbesluit.

Behandel pause/resume, focusverlies, OS-backgrounding en netwerkverlies als
expliciete lifecycletransities. Annuleer of hervat scenegebonden werk veilig en
verlies geen toegestane lokale voortgang. Volg voor recovery en
data-authoriteit `SaveAndSync.md`.

## 14. Editor-tooling

Editor-tools staan in een Editor-only assembly. Inspectors en windows zijn
dunne views boven testbare services. Assetmutaties ondersteunen Undo,
rapporteren hun bereik en overschrijven handgemaakte content niet
stilzwijgend.

De authored tile-world builder blijft los van campaign-runtimelogica. Hij kan
later een embedded UPM-package worden wanneer hij een eigen lifecycle of
hergebruikgrens heeft. Brondata, previewdata en generated output blijven
gescheiden. Een goedgekeurd embedded package krijgt een eigen scoped
`AGENTS.md` of legt expliciet vast welke Runtime- en Editor-regels het erft.

## 15. Teststrategie

| Testtype | Primair gebruik |
| --- | --- |
| Pure unit-/Edit Mode-test | Domainregels, use-cases, mapping en validators |
| Play Mode-test | MonoBehaviour-lifecycle, input, physics, UI en scenes |
| Target-player-test | Android-/iOS-, IL2CPP- en platformgedrag |
| Handmatige apparaattest | UX, touch, performance, rendering en integraties |

Tests volgen GDD-feature-IDs en acceptatiecriteria. Injecteer tijd,
willekeurigheid en gateways wanneer het gedrag daarvan afhankelijk is. Unit
tests hebben geen echte Supabase- of Easy Save-installatie nodig.

Een scene-, prefab- of serialized-typewijziging vereist naast compiletests ook
referencevalidatie. Een succesvolle compile bewijst niet dat Unity-serialized
data intact is.

## 16. Clean-start- en legacybeleid

Neem uit het oude project alleen een gericht geselecteerd onderdeel over:

1. koppel het aan een actuele GDD-feature;
2. inventariseer dependencies, licentie en serialized data;
3. leg noodzakelijk gedrag vast;
4. ontwerp de bestemming volgens de nieuwe grenzen;
5. migreer of herschrijf de kleinst bruikbare eenheid;
6. voeg tests toe;
7. valideer scenes, prefabs, ScriptableObjects en builds;
8. importeer geen achtergebleven duplicaat of legacyframework.

De standaardkeuze is herschrijven tegen nieuwe contracts, niet het oude
project opnieuw binnenhalen. Gebruik geen permanente mappen met `Old`,
`Backup`, `Copy`, `Temp`, `Final`, `V1` of `V2`.

## 17. Architectuurbesluiten

Maak een ADR vóór een wijziging aan:

- dependencyrichting of module-eigenaarschap;
- engine, renderpipeline of belangrijke packages;
- startup- en lifetimebeheer;
- scene- of assetloadingstrategie;
- save- of netwerkcontracten;
- platformondersteuning;
- een nieuw framework, DI-container, ECS of custom Player Loop.

Een ADR beschrijft context, besluit, alternatieven, gevolgen en migratiepad.
Werk dit document bij wanneer de vastgestelde doelarchitectuur verandert.

## 18. Officiële referenties

- [Unity 6000.4.8f1](https://unity.com/releases/editor/whats-new/6000.4.8f1)
- [Assembly Definitions](https://docs.unity3d.com/6000.4/Documentation/Manual/assembly-definitions-intro.html)
- [Custom package layout](https://docs.unity3d.com/6000.4/Documentation/Manual/cus-layout.html)
- [Unity project organization](https://unity.com/how-to/organizing-your-project)
- [Unity 6 C# style guide](https://unity.com/resources/c-sharp-style-guide-unity-6)
- [ScriptableObject](https://docs.unity3d.com/6000.4/Documentation/Manual/class-ScriptableObject.html)
- [Edit Mode versus Play Mode tests](https://docs.unity3d.com/6000.4/Documentation/Manual/test-framework/edit-mode-vs-play-mode-tests.html)
- [Managed memory](https://docs.unity3d.com/6000.4/Documentation/Manual/performance-managed-memory-introduction.html)
- [Unity Profiler](https://docs.unity3d.com/6000.4/Documentation/Manual/ProfilerWindow.html)
- [Asset metadata en GUIDs](https://docs.unity3d.com/6000.4/Documentation/Manual/AssetMetadata.html)
- [Plug-in Inspector](https://docs.unity3d.com/6000.4/Documentation/Manual/plug-in-inspector.html)
