# ADR-0009 — Wave-3 collection, progression en rewardautoriteit

- Status: Accepted
- Datum: 2026-08-02
- GDD: PLY-001, SOU-001 t/m SOU-013, SUM-001 t/m SUM-007,
  GEM-001 t/m GEM-009 en REW-001 t/m REW-006 in GDD v1.2
- Criteria: 311 directe criteria van 35 Wave-3-features plus
  AC-PLY-001-08 t/m AC-PLY-001-13; totaal 317 deliverycriteria
- Buiten deze wave: GEM-010 en ECO-001

## Context

Wave 2 levert een deterministische lokale combatresolver, maar bezit geen
canonieke Soulcollectie, accountprogressie of rewardautoriteit. Wave 3 moet
Souls, summoning, Soul- en Soulcasterprogressie, Gems en campaignrewards
toevoegen zonder dezelfde Soul tweemaal te authoren, zonder clientresultaten
te vertrouwen en zonder de toekomstige Arena- of volledige economyfeature
vooruit als voltooid te claimen.

De projecteigenaar heeft daarnaast besloten dat officiële Wave-3-waarde alleen
voor permanente accounts bestaat. Een guest kan de offline campaign blijven
spelen, maar krijgt geen officiële Soul Collection, summoning, XP, Gems,
currencies of rewards en kan deze waarde niet via guestlink importeren.

## Besluit

### SoulData, SoulInstance en combatprojectie

- `SoulData` is de enige immutable, versieerbare blueprint van een Soul. Zij
  bevat de stabiele contentidentiteit, base rarity, geprojecteerde stats, element,
  officiële rol, skills, evolutieconfiguratie, presentatie en lore.
- De officiële rollen zijn exact `Attacker`, `Defender`, `Support` en
  `Controller`.
- Dezelfde `SoulData` kan worden gebruikt als owned teamlid, enemy, boss of
  summonresultaat. Een enemy of boss gebruikt `SoulData` plus encounterstate;
  daarvoor wordt geen account-owned instance gemaakt en geen tweede Orc-,
  Bone Dragon- of andere combatdefinitie geauthord.
- Een permanent account bezit per `SoulData` maximaal één `SoulInstance`.
  Deze instance bezit level, XP, evolution stage, skillgrades, favorite/lock
  en uitgeruste Geminstance-ID's. Een duplicate maakt nooit een tweede
  instance maar volgt de server-authoritative fragmentconversie.
- `SoulData` en `SoulInstance` zijn geen Combat-domainmodellen. Composition
  projecteert hun gevalideerde snapshot naar het bestaande immutable
  `CombatantSnapshot`; Combat wordt niet afhankelijk van collection-,
  Supabase- of Unity-authoringtypen.
- `CombatantId` blijft encounter-lokale resolveridentiteit, maar wordt niet op
  SoulData of encounter-slots geauthord. De projectie maakt deze deterministisch
  uit team en SoulData-slug (`player.orc` of `enemy.orc`); herhaalde Souls aan
  dezelfde zijde krijgen een oplopend suffix.

### Unity-modules en publieke contracts

- Pure regels zijn verdeeld over `SoulCasters.Stats.Domain`,
  `SoulCasters.Souls.Domain` en `SoulCasters.Gems.Domain`.
- Use-cases en ports staan in `SoulCasters.Souls.Application`,
  `SoulCasters.Gems.Application`, `SoulCasters.Inventory.Application`,
  `SoulCasters.Summoning.Application` en `SoulCasters.Rewards.Application`.
  Wave-3-presentatie staat in `SoulCasters.WaveThree.Presentation`.
- De publieke modellen omvatten minimaal `SoulData`, `SoulInstance`,
  `SoulCollectionReadModel`, `GemData`, `GemInstance`,
  `GemBearerReference`, `GemInventoryReadModel`, `SummonCommand`,
  `SummonResult`, summonhistorie, encounterticket, combattranscript en
  rewardsummary. Providerbehoeften lopen via gerichte Application-ports.
- ScriptableObjects en backend-DTO's worden bij Composition/Infrastructure
  naar deze immutable modellen gemapt. Geen vendor-, transport- of
  ScriptableObjecttype wordt een Domain-model.
- Een optioneel Soulportrait wordt op `SoulDataAsset` geauthord en een
  optioneel skillportrait op `SkillDataAsset`. Deze Unity-Sprites
  blijven presentatiedata en worden via een Presentation-contract op content-ID
  opgezocht; ze worden niet onderdeel van Domain-, Combat- of account-snapshots.
  Hetzelfde Soulportrait wordt in SoulHub en Combat gebruikt; er bestaat geen
  afzonderlijke Combatportrait-authoring.

### Centrale designerauthoring

- `SoulDataAsset` en `SkillDataAsset` zijn de enige nieuwe designer-entrypoints
  voor Souls en herbruikbare skills. Een skill bevat haar effecten inline;
  losse Combat-effectassets en authored AI-profielen zijn deprecated
  compatibility-input en worden niet vereist voor nieuwe content.
- Beide assets bewaren uitsluitend localization keys. Soultekst staat in de
  `Souls` String Table Collection en skillnamen en -omschrijvingen staan in de
  afzonderlijke `SkillTable`, beide voor `en` en `nl`. Validatie leest de tabel
  die bij het assettype hoort, maar schrijft of repareert nooit automatisch.
  Deprecated `prototype.skill.*`- en `prototype.combat.*`-keys blijven tijdens
  de niet-destructieve migratie uit de bestaande `Souls`-tabel lezen.
- `SoulDataAsset` bezit vaste Passive-, Basic-, Normal- en Special-slots en
  Evo 0-5 model-/portraitprojectie. Lege evolutievelden vallen terug op Evo 0.
  `CombatantSnapshot.VisualContentId` kiest additief de actuele variant zonder
  `ContentId`, ownership of serverreferenties te veranderen.
- `SoulCatalogAsset` en `SkillCatalogAsset` zijn deterministisch op stabiele ID
  gesorteerde designerindexen. `WaveThreeCatalogAsset` blijft de release- en
  manifestgrens; server-authoritative catalogpublicatie verandert niet.
- De CombatSandbox en CombatShell bewaren geen handmatige default-team-ID's.
  De teameditor start automatisch met de Soulcaster en vervolgens maximaal drie
  Souls in de volgorde van de selecteerbare roster; de speler mag daaruit een
  team van één tot vier leden kiezen.
- Gewone enemies krijgen bij projectie een centrale, deterministische en
  effectbewuste AI. Bossfases en telegraphs blijven encounter-specifiek.
- Migratie `W3-SOUL-AUTHORING-001` werkt niet-destructief: eerst preview,
  daarna nieuwe `SkillDataAsset`-assets en vaste Soul-slots. Legacy-assets
  blijven compatibility-input totdat referentie- en regressievalidatie groen is.
  Er is geen Supabase-schema- of accountdatamigratie.

### Centrale Soul-statprojectie

- Iedere `SoulData` gebruikt dezelfde vaste basis: 600 HP, 140 Attack,
  65 Defense, 90 Speed, 15% Critical Rate, 50% Critical Damage,
  85% Accuracy en 15% Resistance. Dodge blijft afzonderlijk geauthord totdat
  daarvoor een productregel is vastgesteld.
- De projectievolgorde is basis, role, rarity, evolution, level en daarna Gems
  (de huidige runes). Role is voorlopig neutraal (`x1,00`) omdat er nog geen
  rolemultipliers zijn vastgesteld.
- Rarity gebruikt exact `x1,00`, `x1,15`, `x1,35`, `x1,65` en `x2,00`.
  Evolution gebruikt exact `x1,00`, `x1,12`, `x1,27`, `x1,45`, `x1,68` en
  `x2,00`, uitsluitend voor HP, Attack en Defense.
- Level 1-20 groeit HP met 4%, Attack met 6% en Defense met 3% per extra level.
  Vanaf level 21 komt voor deze drie stats 2% per level bij boven op de
  level-20-multiplier. Speed en secundaire kansstats schalen niet met level.
- De Soulcaster blijft buiten deze centrale Soulcurve en behoudt zijn eigen
  expliciete profielprojectie.

### Soulcasterprogressie

- De Soulcaster blijft een eigen profielbegrip en wordt geen `SoulInstance`.
- Een permanent account heeft één authoritative Soulcasterlevel van 1 t/m 40,
  start op 1 en kan 40 niet overschrijden. Encounter-XP wordt server-side
  verwerkt, draagt resterende XP over en verwerpt XP op level 40.
- De Soulcaster gebruikt dezelfde authored levelcurve als Souls voor haar
  combatbasestats. De tijdelijke developmentcurve is
  `1 + 0,02 × (level - 1)` en wordt vóór Gems en tijdelijke effecten toegepast.
- De Soulcaster heeft exact zes persistente Gem Slots en gebruikt dezelfde
  ownership-, equip-, remove-, replace-, kosten-, set- en combatprojectieregels
  als een Soul-bearer.
- De Soulcaster heeft geen Soul-rarity, stars, fragments, evolutie,
  duplicate-conversie of Soul-skillgradeprogressie. Mutaties uit die systemen
  wijzen een Soulcastertarget af.
- `profile-v1` blijft compatibel. `profile-v2` voegt level, XP en de zes Gem
  Slot-koppelingen additief toe.

### Summoning en waardevolle mutaties

- Summoning is online-only, permanent-account-only en server-authoritative.
  De server valideert Soul Stone, actieve catalog/pool, limieten en actor,
  bepaalt RNG en verwerkt Stone, resultaat, one-instance-invariant,
  duplicatefragments, ledger en historie in één idempotente transactie.
- Soul-, fragment-, Gem-, equip-, upgrade-, sell- en rewardmutaties gebruiken
  een operation-ID, canonieke payloadhash, serverrevision, minimale grants en
  een atomaire PostgreSQL-operatie. De Unity-client krijgt geen directe write
  op de authoritative tabellen.
- De beperkte resourcebalance- en ledgerprimitieven die deze Wave-3-use-cases
  nodig hebben zijn enabling infrastructure. Zij bewijzen of voltooien
  `ECO-001` niet; generieke economy-, shop-, aankoop- en commerceflows blijven
  buiten Wave 3.

### Gembeleid

- Iedere `SoulInstance` en de Soulcaster hebben zes Gem Slots. Equip van een
  unequipped Gem naar een leeg passend slot is in de tijdelijke
  developmentbalans gratis; Remove en Replace kosten 50 Soul Coins.
- Een Gemupgrade kost `25 × targetlevel` Soul Coins. De succeskans is 100% op
  targetlevels 1-3, 90% op 4-6, 75% op 7-9, 60% op 10-12 en 40% op 13-15.
  Falen verbruikt de Coins maar verlaagt of vernietigt de Gem niet.
- Na succes is de main stat `floor(BaseRoll × 1,05^GemLevel)`. Op levels
  3/6/9/12/15 vindt één substat-event plaats, met maximaal vier substats.
- De tijdelijke collectiecap is 500. Overschrijdende rewards blijven als
  pending delivery aan hun rewardtransactie gekoppeld. Sell levert per rarity
  Common/Rare/Heroic/Legendary/Ancient respectievelijk 10/25/50/100/250 Soul
  Coins plus `5 × GemLevel`; bulk Sell bevat maximaal 50 Gems.
- De officiële 2-piece statsets zijn Vitality (+15% HP), Fortify (+15% DEF),
  Precision (+12 procentpunt Critical Chance), Focus (+20 procentpunt
  Accuracy) en Resolve (+20 procentpunt Resistance). De officiële 4-piece
  statsets zijn Power (+35% ATK), Velocity (+25% Speed) en Impact
  (+40 procentpunt Critical Damage).
- De teamsets Command, Formation, Fellowship, Coordination en Solidarity geven
  respectievelijk +8% team-ATK, +8% team-DEF, +8% team-HP, +8 procentpunt
  team-Accuracy en +8 procentpunt team-Resistance, met maximaal twee stacks
  per team.
- Rebound geeft na positieve HP-damage +20% Speed, maximaal eenmaal per ronde,
  tot de volgende reguliere eigenaarbeurt. Aegis geeft bij combatstart een
  shield van 15% Max HP voor twee eigenaarbeurten. Retaliation heeft 20% kans
  op een chain-safe `0,50 × ATK`-counter, maximaal eenmaal per inkomende skill.
  Erosion heeft 20% kans op -10% van oorspronkelijke Max HP, cap -20%, is
  dispellable en bosses zijn immune.
- Initiative heeft 10% kans op een extra beurt, maximaal eenmaal per ronde;
  bij gelijktijdigheid heeft de Momentum-extra beurt prioriteit. Siphon healt
  15% van directe HP-damage met een cap van 10% eigen Max HP per actie.
  Stagger heeft 15% kans op Stun voor één beurt, maximaal eenmaal per target
  per skill, en bosses zijn immune. Protection geeft immuniteit gedurende de
  eerste reguliere eigenaarbeurt.
- Speciale Gem Set-handlers verwerken een multi-hit maximaal eenmaal per
  globale actie. Setactivering gebruikt het authored piece count; de expliciete
  teamcap blijft twee stacks per team.

### Campaignrewardautoriteit

- Vóór een rewarddragende campaignencounter geeft de server een immutable,
  accountgebonden attempt ticket uit. Het ticket bevriest encounter, team,
  relevante revisions, seed, rules-, catalog- en rewardversies plus een
  integriteitshash.
- De client levert na combat uitsluitend de geordende spelerbeslissingen en
  QTE-timing/input. De server voert een volledige deterministische replay uit
  en leidt AI, RNG, outcome en rewards zelf af. Een client-`Victory` is nooit
  rewardbewijs.
- Replay is begrensd op 128 rondes, 1024 globale acties, 512 beslissingen,
  512 QTE-events en 256 KiB submissionpayload. Divergentie, een ongeldige hash
  of grensoverschrijding levert `pending_review` en geen grant.
- Een ticket is single-use en idempotent. Een permanent account mag voor
  offline gebruik maximaal drie ongebruikte tickets per
  encounter/team/contentrelease bezitten; tickets verlopen na zeven dagen.
  Campaigntickets worden nooit voor Arena hergebruikt.
- XP is één encountertotaal, gelijk verdeeld over de vier startparticipants,
  inclusief verslagen participants; een gehele rest volgt stabiele
  teamslotvolgorde. XP op de geldige levelcap vervalt.
- De first-/repeat-tabellen voor de Wave-3-slice zijn expliciet tijdelijke,
  niet-canonieke developmentconfiguratie zoals vastgelegd in GDD v1.2.

### Save-, sync- en guestgrens

- Supabase is de enige officiële bron voor alle Wave-3-state. Easy Save 3 mag
  confirmed snapshots, ongebruikte tickets en pending transcripts cachen, maar
  kan geen officiële instance, balance, summon, upgrade of reward bevestigen.
- Guestlink blijft het in ADR-0006 vastgelegde niet-economische contract.
  Souls, Soulcaster-XP, fragments, Soul Coins, Stones, Gems, summoning en
  rewards worden niet vanuit een gastprofiel geïmporteerd.
- Accountwissel, logout en sessie-invalidatie annuleren accountgebonden
  requests, isoleren caches/queues en negeren late responses op generatie- en
  accountcontext.

## Alternatieven

- Een aparte combatdefinitie naast `SoulData`: verworpen wegens dubbele
  contentauthoring en divergentie tussen ally-, enemy- en summondata.
- Meerdere owned instances per SoulData: verworpen omdat duplicates volgens
  het productbesluit altijd fragments worden.
- De Soulcaster als bijzondere SoulInstance modelleren: verworpen omdat rarity,
  evolutie, fragments en duplicate-conversie niet op de Soulcaster gelden.
- Een client-Victory met plausibiliteitscontroles accepteren: verworpen omdat
  waardevolle rewards dan client-authoritative blijven.
- Het Wave-2-resultaat rechtstreeks laten schrijven: verworpen; Combat blijft
  lokaal en de Rewards-use-case bezit ticket, transcript en serverbevestiging.
- Wave-3-ledgerprimitieven als volledige ECO-001 claimen: verworpen omdat
  commerce-, purchase-, generieke economy- en operationele criteria ontbreken.

## Gevolgen en migratiepad

Wave 3 kan één canonieke Soul authoren voor team, enemy en summoning en die via
een Composition-adapter naar de bestaande combatresolver projecteren. De
one-instance-invariant en alle waardevolle mutaties krijgen een database- en
servergrens; offline rewardpogingen blijven mogelijk zonder de client tot
autoriteit te maken.

De implementatielast stijgt door catalogreleases, revisions, idempotency,
transcripts, replaypariteit, RLS en pending delivery. `profile-v2` wordt
additief naast `profile-v1` uitgerold. Databasewijzigingen volgen
expand-migrate-contract en behouden oudere mobiele clients. Een replayfoundation
of een groene unit-test is geen bewijs van volledige resolverpariteit;
rewardcriteria blijven Deferred tot end-to-end serverreplay, atomische grants,
RLS en failurecases aantoonbaar zijn geverifieerd.

`GEM-010`, `ECO-001`, Arena en canonieke live balance blijven afzonderlijke
latere besluiten. De tijdelijke Gemkosten, upgradepercentages, capaciteit,
sellwaarden en rewardtabellen mogen alleen via een expliciete balansbeslissing
worden gepromoveerd of gewijzigd.
