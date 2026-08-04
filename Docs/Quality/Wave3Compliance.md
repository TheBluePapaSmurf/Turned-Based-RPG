# Wave 3 compliance

## Scope en bewijsgrens

`AcceptanceCriteriaTraceability.csv` bevat voor de directe Wave-3-scope exact
311 acceptatiecriteria uit 35 GDD-features:

- 13 SOU-features met 124 criteria;
- 7 SUM-features met 53 criteria;
- 9 GEM-features met 91 criteria;
- 6 REW-features met 43 criteria.

De deliveryset voegt daarnaast `AC-PLY-001-08` t/m `AC-PLY-001-13` toe voor
Soulcasterlevel 1 t/m 40, zes Gem Slots en de expliciete afwezigheid van
Soul-rarity/evolutie. Daarmee bevat Wave 3 **317 nieuwe traceabilityrijen over
36 FeatureId's**. De directe MoSCoW-verdeling is 28 Must-features met 258
criteria, 6 Should-features met 46 criteria en 1 Could-feature met 7 criteria.
De zes PLY-extensies horen bij de bestaande Must-feature PLY-001.

`GEM-010` en `ECO-001` behoren niet tot de directe Wave-3-scope. Beperkte
resourcebalance- en ledgerprimitieven die SOU/SUM/GEM/REW technisch nodig
hebben, bewijzen of voltooien `ECO-001` niet.

Deze snapshot registreert requirements, architectuur, implementatie en de
huidige bewijsgrens. De lokale slice is gebouwd en structureel gevalideerd,
maar er is voor de 317 nieuwe rijen nog geen compleet criteriumspecifiek
bewijs. Daarom blijven alle rijen `Deferred`, is `Evidence` leeg en gebruikt
iedere rij een unieke `W3-PLAN-*`-TestId. De uitgevoerde controles en hun
beperkingen staan in `Evidence/Wave3Verification-2026-08-02.md`.

## Huidige status

- **Pass: 0.** Er is geen criterium gepromoveerd op basis van alleen code,
  documentatie, compileerbaarheid of gedeeltelijke tests.
- **Deferred: 317.** Het volledige vereiste lokale,
  database-, Function-, staging-, Play Mode-, device- of failurebewijs
  ontbreekt nog.
- **Blocked: 0.** Bekende later-wavegrenzen zijn bewust Deferred en gelden niet
  als onverwachte blokkade in deze planningssnapshot.

Voor de volledige repository resulteert dit samen met de ongewijzigde
Wave-0/1/2-status in **105 Pass / 867 Deferred / 15 Blocked = 987 criteria**.

## Autoriteits- en productgrenzen

- `SoulData` is de enige immutable blueprint voor dezelfde Soul als ally,
  enemy, boss of summonresultaat. Een permanent account bezit per SoulData
  maximaal één `SoulInstance`; duplicates leveren geen tweede instance.
- De officiële rollen zijn Attacker, Defender, Support en Controller.
- De Soulcaster blijft een apart profiel met level 1 t/m 40 en zes Gem Slots,
  maar zonder Soul-rarity, stars, fragments, evolutie, duplicate-conversie of
  Soul-skillgradeprogressie.
- Officiële Souls, Soul-/Soulcaster-XP, fragments, currencies, Gems,
  summoning en rewards bestaan uitsluitend voor permanente accounts en worden
  niet uit gueststate geïmporteerd.
- Campaignrewards vereisen een immutable server-issued ticket en volledige
  deterministic serverreplay. De client dient alleen beslissingen en QTE-input
  in; een lokale `Victory` is nooit rewardbewijs.
- Campaigntickets worden niet voor Arena hergebruikt. Arena, PvP-resultaten,
  MMR en modebalancing blijven buiten deze Wave-3-complianceclaim.
- De vastgelegde Gemkosten, upgradepercentages, collectioncap, sellwaarden en
  normal/Bone-Dragon-rewardtabellen zijn expliciete tijdelijke
  developmentconfiguratie en geen canonieke live balance.

## Expliciete deferrals

- `GEM-010` blijft Future en wordt niet door Gem-instance-, upgrade- of
  cataloginfrastructuur als voltooid beschouwd.
- `ECO-001` blijft later; de beperkte Wave-3-ledger ondersteunt alleen de
  goedgekeurde SOU/SUM/GEM/REW-use-cases.
- Een replayprotocol, gedeelde seed of gedeeltelijke simulator bewijst geen
  volledige client/server-resolverpariteit. Rewardgrants blijven Deferred tot
  dezelfde ticketvectoren, AI, RNG, QTE, effecten, limits, rollback en
  exactly-once verwerking end-to-end slagen.
- Alle staging-, RLS-, grant-, concurrency-, accountisolatie-, guestrejectie-
  en late-responsecriteria blijven Deferred zonder werkelijk bewijs uit de
  bedoelde omgeving.
- Windows-, Android- en iOS-builds zijn op verzoek niet onderdeel van deze
  iteratie. Geen criterium ontleent daarom player-, platform-, touch-, safe-
  area-, device- of performancebewijs aan een niet-uitgevoerde build.
- UI-, localization-, presentation-, grote-list-, lifecycle- en fysieke-
  devicecriteria blijven Deferred totdat hun exacte criteriumtekst in de
  vereiste omgeving is vastgelegd.

## Vereist bewijs vóór promotie

- **Edit Mode/pure tests:** SoulData-/SoulInstance-invarianten, one-instance,
  statcurves, Soulcastergrenzen, Gemslots, Gem Sets, upgradekansen, afronding,
  caps, AI/RNG-transcriptvectoren en rewardverdeling.
- **Database:** schema, constraints, one-instance uniqueness, ownership,
  balances/ledger, atomicity, idempotency, first clear, pending delivery, RLS,
  minimale grants en concurrency.
- **Functions/integratie:** permanent-accountcapability, summoning, duplicate-
  conversie, Gemmutaties, ticket issuance, replaylimits, `pending_review`,
  exactly-once grants, retries en cache-/revisionconflicten.
- **Play Mode:** collection-, detail-, team-, Gem-, summon- en rewardflows;
  dezelfde Soul/Soulcaster-combatprojectie; scene/focus/retry/lifecycle en
  correcte pending/offlinepresentatie.
- **Failure/security:** twee devices, dubbele taps, app-kill, verloren response,
  gewijzigd retrypayload, guestmisbruik, accountwissel, late callbacks,
  corrupte cache, verlopen ticket en campaignticket aangeboden aan Arena.
- **Player/device:** alleen waar het criterium dit vereist en pas nadat de
  later afgesproken platformbuilds en representatieve apparaten werkelijk zijn
  uitgevoerd.

## Count check

| Feature | Pass | Deferred | Blocked | Total |
| --- | ---: | ---: | ---: | ---: |
| PLY-001 (alleen AC-08..13) | 0 | 6 | 0 | 6 |
| SOU-001 | 0 | 12 | 0 | 12 |
| SOU-002 | 0 | 12 | 0 | 12 |
| SOU-003 | 0 | 12 | 0 | 12 |
| SOU-004 | 0 | 10 | 0 | 10 |
| SOU-005 | 0 | 12 | 0 | 12 |
| SOU-006 | 0 | 10 | 0 | 10 |
| SOU-007 | 0 | 11 | 0 | 11 |
| SOU-008 | 0 | 8 | 0 | 8 |
| SOU-009 | 0 | 9 | 0 | 9 |
| SOU-010 | 0 | 8 | 0 | 8 |
| SOU-011 | 0 | 8 | 0 | 8 |
| SOU-012 | 0 | 6 | 0 | 6 |
| SOU-013 | 0 | 6 | 0 | 6 |
| SUM-001 | 0 | 8 | 0 | 8 |
| SUM-002 | 0 | 8 | 0 | 8 |
| SUM-003 | 0 | 7 | 0 | 7 |
| SUM-004 | 0 | 7 | 0 | 7 |
| SUM-005 | 0 | 8 | 0 | 8 |
| SUM-006 | 0 | 9 | 0 | 9 |
| SUM-007 | 0 | 6 | 0 | 6 |
| GEM-001 | 0 | 12 | 0 | 12 |
| GEM-002 | 0 | 9 | 0 | 9 |
| GEM-003 | 0 | 10 | 0 | 10 |
| GEM-004 | 0 | 8 | 0 | 8 |
| GEM-005 | 0 | 11 | 0 | 11 |
| GEM-006 | 0 | 13 | 0 | 13 |
| GEM-007 | 0 | 7 | 0 | 7 |
| GEM-008 | 0 | 14 | 0 | 14 |
| GEM-009 | 0 | 7 | 0 | 7 |
| REW-001 | 0 | 8 | 0 | 8 |
| REW-002 | 0 | 7 | 0 | 7 |
| REW-003 | 0 | 7 | 0 | 7 |
| REW-004 | 0 | 7 | 0 | 7 |
| REW-005 | 0 | 7 | 0 | 7 |
| REW-006 | 0 | 7 | 0 | 7 |
| **Wave 3 delivery total** | **0** | **317** | **0** | **317** |

Structurele validatie vereist daarnaast 317 unieke Wave-3-criterium-ID's,
317 unieke `W3-PLAN-*`-TestIds, exact 311 criteria uit de 35 directe features,
exact zes PLY-extensies, gelijkheid van `UserStoryId` en `FeatureId`, lege
`Evidence` voor Deferred en nooit een `Pass` zonder duurzaam evidenceanker.
