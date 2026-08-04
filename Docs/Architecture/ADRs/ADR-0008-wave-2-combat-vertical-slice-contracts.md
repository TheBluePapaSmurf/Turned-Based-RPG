# ADR-0008 — Wave-2 Combat vertical-slice-contracten

- Status: Accepted
- Datum: 2026-08-01
- GDD: CMB-001, CMB-002, CMB-004 t/m CMB-023, QTE-001 t/m QTE-004,
  MOM-001 t/m MOM-006 en BOS-001 t/m BOS-005
- Criteria: alle 283 criteria van de 37 Wave-2-features; officiële
  waarde-, Arena-, story-, reward-, persistent-world- en devicecriteria blijven
  expliciet deferred totdat hun volledige bewijsgrens bestaat

## Context

Wave 2 levert een lokale campaign-combatslice met teamsamenstelling,
Speed-gebaseerde beurten, skills, targets, effecten, AI, QTE's, Momentum,
bossfases, victory en defeat. Wave 3 bezit de canonieke Soulcollectie en
progressie, Wave 4 de officiële wereld- en storycompletion en Wave 5 de
server-authoritative Arena-resultaten. Combat mag deze latere
data-autoriteiten daarom niet vooruit ontwerpen of lokaal simuleren als
officiële voortgang.

De bestaande Campaign-module publiceert encounterintenties via
`IEncounterRequestSink`. Dit contract moet bruikbaar blijven zonder Campaign
afhankelijk te maken van Combat en zonder de tijdelijke Wave-1-adapter te
verwijderen.

## Besluit

### Module- en contractgrenzen

- Combat is een bounded context met `SoulCasters.Combat.Domain`,
  `SoulCasters.Combat.Application` en `SoulCasters.Combat.Presentation`.
  Domain en Application zijn pure C#-assemblies met `No Engine References`.
- Domain bezit de encounteraggregate, turnqueue, target-, skill-, damage-,
  effect-, Momentum-, AI- en bossregels plus een encounter-lokale typed
  eventqueue. Er komt geen globale eventbus.
- Application bezit start- en action-use-cases, read models en de publieke
  `StartCombatCommand`, `CombatActionCommand`, `CombatTeamSnapshot`,
  `CombatReadModel`, `CombatResult` en `CombatOutcome`-contracten.
- Technische behoeften lopen via kleine ports voor content, device-settings,
  monotone tijd, seeded randomness en presentatie-acknowledgements. Unity-,
  Easy Save- en vendorimplementaties blijven buiten Domain/Application.
- `IEncounterRequestSink`, `EncounterRequest` en `EncounterRequestStatus`
  blijven ongewijzigd. Een Bootstrap-owned coordinator implementeert de
  bestaande sink en vertaalt area plus encounterbron naar gevalideerde
  prototypecontent. De tijdelijke Wave-1-sink blijft fail-safe fallback.
- De coordinator is global single-flight: een tweede request geeft
  `AlreadyActive`; ongeldige brondata geeft `Rejected`; een veilig
  teruggedraaide load/init/cleanupfout geeft `Unavailable`. `Accepted` wordt
  pas geretourneerd nadat CombatShell is gesloten en Campaign volledig is
  hersteld. Cancellation wordt na idempotente cleanup gepropageerd.

### Scene-, input-, sync- en lifetimecontract

- `CombatShell` wordt exact eenmaal als zesde buildscene geregistreerd en
  additief geladen. Bootstrap, CampaignShell en de actieve area blijven
  geladen maar worden tijdens Combat gesuspendeerd.
- De overgang is uitsluitend `Campaign → Blocked → Combat ↔ QTE → Combat →
  Blocked → Campaign`. De gedeelde Fenerax-inputbron en het enige EventSystem
  blijven eigendom van Bootstrap; CombatShell voegt geen tweede inputroot,
  EventSystem of audioroot toe.
- Een additief `ITouchActionSink`-contract in Input.Application maakt
  Combat-/QTE-touchknoppen mogelijk zonder een vendordependency buiten de
  Fenerax-adapter.
- Voor het laden worden actieve scene, area, spelerpositie en -rotatie
  vastgelegd. Speler, Campaign-camera/listener, HUD en interacties worden
  gesuspendeerd. Terugkeer annuleert callbacks, herstelt de vorige active
  scene en exacte Campaigncontext en activeert Campaign als laatste.
- `RequestAsync` blijft open tijdens teamselectie, retries, resultaat en
  cleanup. Retry hergebruikt team- en contentsnapshot, maakt een nieuwe
  runtime-seed en reset dezelfde CombatShell.

### Combat camera presentation

- Combat Presentation kent uitsluitend de vendor-neutrale
  `CombatCameraController.IRig`-grens. De Composition-owned
  `CinemachineCombatCameraRig` is de enige Cinemachine 3.1.7-consument en
  bezit de outputcamera/listener, Brain, virtual cameras en critical-hit
  impulses. Combatregels, QTE-timing en input kennen geen camerastate.
- CombatSandbox laadt dezelfde CombatShell-rig; er bestaat geen tweede
  Sandbox-cameraimplementatie.
- Generatie-ID's maken late scene-, QTE-, result- en presentatiecallbacks
  onschadelijk. Logout, accountwissel, sessie-invalidatie en Campaign-unload
  wachten op `CancelAndWaitAsync`.
- Een actieve account-sync blokkeert de start. Automatische of handmatige sync
  wordt tijdens Combat uitgesteld en direct daarna opnieuw aangeboden; het
  oorspronkelijke syncsignaal gaat niet verloren.

### Resultaat- en data-autoriteit

- `CombatOutcome` bevat uitsluitend `Victory`, `Defeat`, `Abandoned` en
  `Error`. Resultaatpublicatie is encounter-lokaal en exactly-once.
- Wave 2 schrijft geen rewards, enemy-defeats, respawns, storyprogressie,
  accountdata, canonieke Souls, economy of Arena-resultaten. Er komen daarom
  geen Supabase-migrations, Edge Functions, RLS-wijzigingen of officiële
  pending operations voor Combat.
- Return herstelt de pre-encounterpositie. Patrol en boss sentinel blijven
  bestaan; een nieuwe trigger vereist eerst spelerseparatie. Een app-kill
  bewaart geen actieve encounter.
- Alleen devicevoorkeuren zijn lokaal duurzaam: QTE-moeilijkheid,
  combatsnelheid, haptiek en master/music/effects-volume. De bestaande
  `DeviceSettings`-envelope wordt additief en backward-compatible gelezen en
  geschreven. Onbekende of nieuwere secties blijven behouden; corrupte of
  niet-ondersteunde secties krijgen alleen tijdelijke in-memorydefaults en
  worden niet stilzwijgend overschreven.

### Deterministische combatregels

- Iedere ronde bevat alle levende combatants op aflopende actuele Speed.
  Speedties gebruiken de centrale seeded RNG; wijzigingen gelden vanaf de
  volgende ronde. Tests injecteren tijd en randomness.
- Hit chance is `clamp(Accuracy - Dodge, 0, 100%)`. Dezelfde roll onderscheidt
  Hit, Dodge en Miss; Crit krijgt na Hit een aparte roll. Iedere multi-hit
  heeft eigen hit- en crit-rolls.
- Damage volgt het GDD-contract: scaling stat maal skillmultiplier, daarna
  Crit, element, offensive QTE, DEF-reductie en de actieve Momentum-
  damagemodifier. Berekeningen gebruiken vaste precisie/64-bit tussenwaarden;
  uiteindelijke damage/healing wordt naar beneden afgerond. Een geldige,
  positieve, niet-immune hit doet vóór shieldabsorptie minimaal één damage.
- Shields gebruiken priority, oudste/FIFO en effect-ID. Provoke gebruikt
  priority, oudste/FIFO en source-ID. Cleanse gebruikt dispelpriority, oudste
  en effect-ID.
- Targetverlies vóór commit kost niets en keert terug naar selectie. Na commit
  blijven beurt/cooldown verbruikt en worden alleen ongeldige targets
  overgeslagen, tenzij de skill expliciet dynamic retarget ondersteunt.
- Periodieke effecten tikken aan het begin van de reguliere targetbeurt en
  snapshotten bronpower bij toepassing. Effectduur en bestaande cooldowns
  dalen aan het einde van een reguliere beurt. Cooldown `N` blokkeert de
  volgende `N` reguliere eigenaarbeurten. Een Momentum-extra beurt tikt geen
  timers, effecten, cooldowns of boss-telegraphs.
- Simultaan verslagen teams leveren Defeat. Na ieder relevant event wordt het
  resultaat gecontroleerd. Verslagen combatants verliezen tijdelijke
  effecten, shields en Momentum; revival herstelt 30% Max HP zonder oude
  tijdelijke effecten.
- De reactionqueue heeft vaste chain-, event- en depthlimieten; een passive of
  parrycounter kan geen onbegrensde reactie- of QTE-keten starten.

### QTE, Momentum en bossregels

- De QTE-klok is monotonic/unscaled: target 1,0 seconde; Perfect ±120 ms,
  Good ±250 ms en OK ±400 ms; Easy vermenigvuldigt windows met 1,25 en Hard
  met 0,80. De prompt sluit op 1,6 seconde. Buiten OK maar vóór sluiting is
  Fail; geen input is Timeout. Inclusieve grenzen kiezen de sterkste match.
- Offensive QTE-multipliers zijn 2,00/1,50/1,20/0,50/0,70 en worden precies
  eenmaal per directe damage-hit toegepast. Defensive Dodge slaagt op
  Perfect/Good. Parry slaagt alleen op Perfect en queued één gegarandeerde,
  niet-kritieke `0,50 × ATK`-counter. Multi-target defensive QTE's lopen
  sequentieel in stabiele teamslotvolgorde.
- Momentum is integer 0–100 per combatant. Single hit geeft +10, single crit
  +20 totaal, dodge +15 en ieder positief ontvangen HP-damage-event −10.
  Multi-hit geeft +5/+10 per hit/crit met +30 per skill als maximum. Iedere
  positieve DoT-tick verlaagt target-Momentum met 10 en geeft de bron geen
  hit-Momentum.
- Thresholds geven bij 25/50/75 respectievelijk +5 Accuracy, aanvullend +10%
  Damage en aanvullend +10 Critical Chance. Bij 100 wordt na de lopende actie
  één extra beurt ingevoegd en Momentum naar nul gereset; nooit na een
  beëindigde encounter.
- Bone Dragon heeft authored fases bij 70% en 35%. Alle nieuw gepasseerde
  thresholds worden na de actie eenmaal in authored order verwerkt; defeat op
  0 HP wint. Telegraphs lossen uitsluitend op een volgende reguliere bossbeurt
  op en alleen de laatste geldige fase-telegraph blijft bij een dubbele
  thresholdcrossing staan.

### Prototypecontent en vendorgrenzen

- De Wave-2-roster, skills, stats en balans zijn expliciet niet-canonieke
  `prototype`-content achter `ICombatContentSource`. Wave 3 kan canonieke Souls
  naar dezelfde immutable combatantsnapshots mappen zonder de resolver te
  herschrijven.
- Project-owned prefabs/controllers mogen naar de reeds goedgekeurde Dungeon
  Mason-modellen verwijzen; vendorbestanden blijven immutable. Productcode
  gebruikt `Flower Guardian` en `Castle Guardian`.
- Damage Numbers Pro wordt alleen via een project-owned Presentation-adapter
  gebruikt na assembly-, Android-, iOS- en IL2CPP-audit. Incompatibiliteit
  blokkeert die integratie voor een nieuw projecteigenaarbesluit; vendorcode of
  een stilzwijgend alternatief is niet toegestaan.
- Placeholderaudio is project-owned en niet-canoniek. Haptiek loopt via een
  capability-adapter met no-opfallback en beïnvloedt nooit combatuitkomsten.

### Verificatie- en deferralgrens

- Alle 283 criteria krijgen een stabiele `W2-PLAN-*`-rij. Een criterium wordt
  alleen Pass als zijn volledige lokale, staging-, player-, device- en/of
  performanceomgeving daadwerkelijk is bewezen.
- De Arena-/later-wavegrens houdt AC-CMB-012-07, CMB-015-07, CMB-016-07,
  CMB-018-03, BOS-001-06/07 en BOS-005-04/06/07 Deferred zolang de gevraagde
  Arena-, collectie-, story-, reward- of worldstate-integratie ontbreekt.
- AC-CMB-019-06, CMB-021-05..07 en QTE-004-07 blijven Deferred totdat
  representatieve fysieke apparaten en de vereiste performance-/platform-
  evidence beschikbaar zijn.
- Prototypekalibratie mikt op 3–5 rondes voor de normale encounter en 7–10
  voor Bone Dragon onder de vastgelegde referentiepolicy. Dit is geen
  canonieke Wave-3-balans.

## Alternatieven

- Combat toevoegen aan de bestaande Wave-1-flowcoordinator: verworpen omdat
  dit Campaign-, Combat-, account- en scenelifetimes in één class zou mengen.
- Campaign rechtstreeks laten refereren aan Combat: verworpen omdat het
  bestaande encounterport de dependencygrens al correct omkeert.
- Resultaten meteen als officiële voortgang opslaan: verworpen omdat rewards,
  story/worldstate en Arena elk een latere authoritative eigenaar hebben.
- CombatShell als exclusieve scene laden: verworpen omdat de exacte Campaign-
  context dan opnieuw opgebouwd en mogelijk onbedoeld gemuteerd moet worden.
- Unity-randomness, scaled time of animatiecallbacks als regelautoriteit:
  verworpen omdat deterministische tests, pauze, snelheid en recovery dan niet
  betrouwbaar zijn.

## Gevolgen en migratiepad

Wave 2 kan de volledige lokale combatvertical bewijzen zonder waardevolle
state te vertrouwen of te schrijven. De extra assemblies, scene en contracts
vergroten de validatie- en lifecyclelast, maar houden Domain/Application
deterministisch en herbruikbaar voor campaign, bosses en later Arena-AI.

Een development-only `CombatSandbox` mag zonder Bootstrap worden gestart voor
lokale UI-, camera-, animatie-, QTE- en Soul Data-verificatie. De sandbox
dupliceert geen arena, presentatie of combatregels, maar laadt de echte
`CombatShell` additief via dezelfde loadergrens. Hij bezit één lokale inputbron
en EventSystem, gebruikt alleen in-memory instellingen/resultaten en wordt
nooit aan release-buildsettings toegevoegd.

Projecteigenaaramendement 2026-08-02: lokale Campaign-combat accepteert één
tot vier deelnemers. Geldig zijn één optionele Soulcaster met nul tot drie
unieke Souls, of één tot vier unieke Souls zonder Soulcaster. Vier blijft de
maximumgrootte en bestaande formaties van vier blijven geldig. Het duurzame
Campaign-team- en server-rewardcontract blijven afzonderlijke Wave-3-
autoriteitsgrenzen totdat hun wijziging expliciet is goedgekeurd.

Wave 3 vervangt uitsluitend prototypecontentadapters door canonieke
roster/stat/skillprojecties. Wave 4 voegt via een nieuw authoritative contract
world- en storycompletion toe. Wave 5 voegt servergevalideerde Arena-teams en
resultaatverwerking toe. Iedere uitbreiding van lokale resultaatautoriteit of
ieder nieuw publiek wire/savecontract vereist een volgende ADR en het
bijbehorende migratie-, RLS- en securitybewijs.

ADR-0009 vult het Wave-3-migratiepad in: `SoulData` plus een eventuele
`SoulInstance`, of het Soulcasterprofiel, wordt in Composition naar het
bestaande immutable combatsnapshot geprojecteerd. `CombatOutcome` blijft lokaal
en schrijft nog steeds niets. Een afzonderlijke Rewards-use-case gebruikt een
vooraf server-issued ticket en biedt na combat alleen het begrensde beslis-/QTE-
transcript aan; uitsluitend volledige deterministische serverreplay kan een
officiële rewardtransactie autoriseren.
