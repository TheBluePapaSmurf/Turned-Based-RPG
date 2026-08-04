# ADR-0007 — Wave-1 Soulcaster- en Campaign-contracten

- Status: Accepted
- Datum: 2026-08-01
- GDD: PLY-005, PLY-006, PLY-007, CHR-001 t/m CHR-009, WRL-002 t/m
  WRL-009, WRL-011 t/m WRL-014, WRL-016 en WRL-019
- Criteria: alle 199 criteria van de 26 Wave-1-features; cross-wavecriteria
  blijven expliciet deferred

## Context

Wave 1 moet een speelbare verkenningsslice leveren zonder combat-, story-,
reward- of economyregels vooruit te ontwerpen. Bootstrap, auth, save/sync en de
vendorimports uit Wave 0 blijven bestaan. Dungeon Mason-, Meshtint- en
Joystick Pack-bestanden zijn vendor-owned en mogen niet worden aangepast.

## Besluit

### Modules en dependencies

- `Soulcaster` en `Campaign` zijn afzonderlijke bounded contexts met Domain,
  Application en Presentation. Infrastructure wordt alleen toegevoegd voor
  concrete externe adapters.
- Domain bevat pure IDs, invarianten en stateovergangen. Application bevat
  use-cases en ports. Presentation bevat Unity-views, input, beweging,
  animatie en feedback. Composition maakt concrete objecten en lifetimes.
- Dependencies wijzen naar binnen. Presentation/gameplay benaderen Supabase,
  Easy Save en vendor-SDK's nooit rechtstreeks.
- De publieke Wave-1-grenzen omvatten typed appearance-, element-, combat-
  style-, skill-, area-, spawn-, interactable- en patrol-Soul-IDs,
  `SoulcasterProfileSnapshot`, `CampaignProgressSnapshot`,
  `ISoulcasterProfileRepository`, `ICampaignProgressRepository`,
  `IPendingOperationWriter` en `IEncounterRequestSink`.
- `IEncounterRequestSink` is uitsluitend een toekomstige integratiegrens. De
  prototypeadapter registreert geen overwinning, reward of defeated-state.

### Scenes en lifetime

- De flow is `Bootstrap → guest/account → CharacterCreator → CampaignShell →
  PrototypeArea01 → PrototypeArea02Stub/terugreis`.
- `Bootstrap` blijft geladen als eigenaar van sessie, synchronisatie en het
  enige EventSystem.
- `CharacterCreator` is een additieve flowscene. `CampaignShell` blijft tijdens
  verkenning geladen en bevat speler, vaste camera, HUD en inputpresentatie.
- Alleen area-scenes worden gewisseld. `AreaSceneSet`-manifesten koppelen een
  area-ID aan scene en geldige spawnreferenties. Een overgang valideert eerst
  doel en spawn, blokkeert dubbele activatie, laadt additief en ontlaadt pas
  daarna de vorige area-scene.
- Wave 1 gebruikt geen Addressables en voegt geen package of globale
  renderpipelinewijziging toe.

### Soulcaster- en contentcontract

- Character creation heeft de stappen uiterlijk, startelement, combat style en
  controle/bevestiging. Een guest bewaart een draft en profiel lokaal; een
  permanent account betreedt Campaign pas na serverbevestigde creatie.
- Combat style is na creatie immutable en staat domein- en datamatig los van
  elementen, skills en stats.
- Er is één actieve loadout met precies de categorieën passive, basic, normal
  en special. Elementwissel toont vooraf ongeldige slots en leegt deze na
  bevestiging zonder automatische vervanging.
- Alle persisted IDs zijn lowercase namespaced slugs. Niet-canonieke Wave-1-
  content gebruikt een expliciet `prototype`-namespace en vereist later een
  contentmigratie om te worden vervangen.
- Project-owned prefabs, configuratieassets, URP-materialen en Animator
  Controllers mogen naar goedgekeurde vendorcontent verwijzen. Vendorprefabs,
  -controllers en -materialen worden niet aangepast. Parameterloze vendor-
  showcasecontrollers worden niet gebruikt.
- Meshtint-content met Built-in-materialen is geen Wave-1-builddependency.
  Opname vereist eerst een project-owned URP-override en builddependency-audit.

### Campaign- en datacontract

- `CampaignShell` bezit speler/camera/HUD; area-scenes bezitten authored
  traversal, spawnpunten, interactables, fading en patrol-Souls.
- Veilige spawnselectie is deterministisch: gevalideerde laatste positie,
  checkpoint en daarna area-default.
- Interacties gebruiken één contract, herbevestigen geldigheid bij activatie en
  rangschikken deterministisch op kijkrichting, afstand, authored
  typeprioriteit en stabiele ID.
- Locatie wordt alleen gepersisteerd bij checkpoint, gebiedsovergang,
  pause/focusverlies en na tien seconden wanneer minimaal één meter is bewogen.
- Supabase is authoritative voor permanente profielen en campaignstate. RLS
  biedt uitsluitend owner-scoped reads; clientrollen hebben geen directe
  writes. Gevalideerde writes lopen via Edge Functions/private RPC.
- Een guest gebruikt ES3 uitsluitend als lokale state. ES3 blijft voor een
  permanent account niet-authoritative cache en pending-operationstore.
- `account_profiles.server_revision` blijft de monotone aggregaterevision.
  Configuratie- en statecontracts zijn versioned en additief.
- Soulcaster en Campaign projecteren uitsluitend strikt gevalideerde,
  account/revision/age-gebonden pending intentions over een confirmed snapshot;
  de geprojecteerde view behoudt altijd de confirmed aggregaterevision.
- De full-profilecache is de crash-consistente confirmed bron na sync. De
  dedicated campaigncache wordt bij offline herstel gerepareerd wanneer de
  geldige full-profileprojectie een hogere revision draagt. Pending state wordt
  nooit als confirmed cache opgeslagen.
- De versiegebonden worldconfig bevat expliciete checkpointvereisten en private
  authored traversalcellen/blockers. Element-, checkpoint-, deur-, teleporter-
  en area-intenties moeten overeenkomen met de authoritative contentversie en
  actuele authored source-area. Element/checkpoints achter een blocker vereisen
  bovendien de bevestigde open-state; ontbrekend bewijs faalt gesloten.
- De Wave 1-server bewijst nog geen fysieke nabijheid tot een interactieobject:
  daarvoor bestaat geen goedgekeurd serverbewijs- of bewegingscontract. Deze
  grens geldt alleen voor de niet-economische prototypeallowlist en mag niet
  stilzwijgend voor latere waardevolle interacties worden hergebruikt.
- Guest-linklimieten hebben geen bedachte productdefault. Ontbrekende
  environmentconfiguratie faalt gesloten als tijdelijk unavailable; actor- en
  use-casequota worden server-side en idempotent afgedwongen.

### Duurzame gebiedsovergangen en suspend

- Iedere niet-initiele area-overgang gebruikt een owner- en environment-scoped
  write-ahead journal. De versiegebonden entry bevat een UUIDv4 transition-ID,
  owner, base revision, UTC-tijdstip, de laatst gevalideerde source
  area/spawn/positie en de beoogde target area/spawn.
- De inputcontext wordt direct na de single-flightcheck geblokkeerd. Daarna
  worden eerst het volledige journal en de source-locatie lokaal duurzaam
  opgeslagen; pas wanneer beide writes `Confirmed` of `Pending` opleveren mag
  `LoadSceneAsync` beginnen.
- Na targetvalidatie loopt de target-locatie door dezelfde geordende Campaign-
  repositorywriter. De vorige area blijft geladen totdat deze write
  `Confirmed` of lokaal write-ahead `Pending` is. Alleen daarna wordt exact het
  matching journal via compare-and-clear gewist en mag de target committen.
  `Conflict`, `Rejected` en `Unavailable` wissen het journal niet en activeren
  of ontladen geen area.
- Een laad- of validatiefout laat het journal en de source-area intact. Bij
  appstart wint een confirmed snapshot op de journal-target. Een nieuwere
  confirmed non-target revision maakt het journal stale en wint eveneens.
  Alleen bij exact gelijke base revision mag een reeds server-confirmed
  unlocked source als recovery-current dienen; de bestaande safe-spawnketen
  valideert daarna sourcepositie, checkpoint en area-default.
- Een toekomstige base revision, andere owner/environment of source-area die
  niet in de confirmed unlocks staat is lokaal inconsistent of gemanipuleerd.
  Deze state kan geen unlock verlenen en het confirmed snapshot blijft actief.
- Journalbestanden zijn per environment en account geisoleerd. Opslag vervangt
  een complete entry in een bewerking; clear vergelijkt onder dezelfde lokale
  exclusieve gate de transition-ID, zodat een late commit nooit een nieuwere
  transition wist. Een crash tijdens clear mag hoogstens een veilig opnieuw te
  verwerken journal achterlaten.
- Pause en focusverlies gebruiken de awaited durable repositorygrens. Voor een
  permanent account wordt `campaign.location.update` direct in de lokale,
  coalescende pending queue geschreven zonder eerst op de netwerktime-out te
  wachten; `Pending` draagt de latere delivery over aan de bestaande syncflow.
  Guestwrites worden voor terugkeer direct in de owner-scoped ES3-state
  bevestigd. Dit maakt de lokale write niet authoritative voor cloudprogressie.

### Expliciete Wave-1-grens

Echte skill/combat-presentatie, reward- of shop-skillverlening,
hoofdverhaal/NPC/chest/puzzle/dungeoncontent, echte encounterhandoff,
victory/defeat/respawn en formele performancegrenzen worden niet als geslaagd
gemarkeerd. De prototypepatrol mag één `EncounterRequested` publiceren en keert
via de tijdelijke adapter veilig terug naar patrol.

## Alternatieven

- Eén globale gameplayassembly: verworpen wegens onduidelijke ownership en
  cyclische dependencyrisico's.
- Volledige area plus speler/HUD per scene: verworpen wegens dubbele input,
  EventSystems en state tijdens overgangen.
- Vendorprefabs of -materialen direct aanpassen: verworpen omdat imports
  immutable en herimporteerbaar moeten blijven.
- Addressables voor twee prototypegebieden: verworpen omdat de slice geen
  nieuwe package of distributielaag nodig heeft.
- Combat- of rewardresultaten simuleren als officiële state: verworpen omdat
  de bijbehorende GDD-features pas in latere waves worden geleverd.

## Gevolgen

De slice kan onafhankelijk verkenning, customization, wereldstate en veilige
overgangen bewijzen. Scene- en datacontracten zijn expliciet testbaar, terwijl
latere combat- en contentmodules via kleine ports kunnen aansluiten. Android-
deviceprofiling levert een baseline; zonder goedgekeurd minimumdevice en budget
blijven formele performancecriteria deferred. iOS-scriptcompile en
Xcode-projectexport kunnen op Windows worden gevalideerd, maar signing en echte
iOS-devicevalidatie blijven extern geblokkeerd.
