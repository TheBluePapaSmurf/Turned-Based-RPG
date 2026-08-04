# Wave 1 compliance

## Scope en bewijsgrens

`AcceptanceCriteriaTraceability.csv` bevat voor Wave 1 precies 199
acceptatiecriteria verdeeld over 26 GDD-features. `UserStoryId` is gelijk aan
`FeatureId` en iedere rij behoudt zijn stabiele `W1-PLAN-*`-TestId.

De status is uitsluitend gebaseerd op werkelijk uitgevoerd bewijs in
`Docs/Quality/Evidence/Wave1Verification-2026-08-01.md`. Een lokale groene
Unity-suite promoveert alleen een criterium waarvan de volledige vereiste
omgeving `Local` is. Een geslaagde playerbuild of iOS-Xcode-export bewijst
compileerbaarheid en packaging, maar niet automatisch runtimegedrag op een
desktop, simulator of fysiek apparaat.

## Status

- **Pass: 89.** Het volledige lokale criterium is bewezen door de finale
  Unity Edit Mode-suite (289/289), Play Mode-suite (57/57) en de toepasselijke
  contentvalidatie.
- **Deferred: 110.** Minimaal een vereiste staging-, player-, simulator-,
  device-, performance- of latere-wavevoorwaarde ontbreekt nog.
- **Blocked: 0.** Externe beperkingen staan in het bewijsrapport, maar geen
  Wave 1-rij is voor deze snapshot van `Deferred` naar `Blocked` gewijzigd.

Voor de volledige repository resulteert dit samen met de ongewijzigde Wave
0-status in **105 Pass / 267 Deferred / 15 Blocked = 387 criteria**.

## Gepromotioneerde lokale criteria

Alleen deze volledig lokaal bewezen criteria zijn naar `Pass` gegaan:

- `AC-CHR-002-01..08`;
- `AC-CHR-003-01..07`;
- `AC-CHR-004-01..08`;
- `AC-CHR-005-01` en `AC-CHR-005-07`;
- `AC-CHR-007-01..03`, `AC-CHR-007-05`, `AC-CHR-007-07..08`;
- `AC-PLY-006-01..07`;
- `AC-CHR-009-01..08`;
- `AC-WRL-008-01..06` en `AC-WRL-008-08`;
- `AC-WRL-009-01..06`;
- `AC-WRL-011-01..08`;
- `AC-WRL-012-01..08`;
- `AC-WRL-013-01..05` en `AC-WRL-013-07..08`;
- `AC-WRL-014-01..03` en `AC-WRL-014-05..08`.

Iedere `Pass`-rij verwijst naar de stabiele Unity-anchor in het bewijsrapport
en noemt de finale `EditMode Final7`- en `PlayMode Final5`-resultaten. De
oorspronkelijke criteriumtekst blijft in `Notes` staan; alleen de onbewezen
pendingmelding is vervangen door de lokale bewijsconclusie.

## Deferred categorieën

De categorieën overlappen en mogen daarom niet als losse aantallen worden
opgeteld.

- **Hosted Supabase/staging:** alle criteria van `CHR-001`, `CHR-006`,
  `WRL-003`, `WRL-019`, `CHR-008` en `WRL-016`. De lokale database- en
  Function-tests vervangen geen authenticated Unity-naar-stagingroundtrip.
- **Mobiel simulator/device:** alle criteria van `PLY-005`, `WRL-002`,
  `WRL-004`, `WRL-005`, `WRL-006` en `WRL-007`. De Android-APK is nog niet op
  een fysiek apparaat uitgevoerd en de voorgeschreven simulatorformaten zijn
  nog niet handmatig vastgelegd.
- **Desktopruntime:** `AC-PLY-007-01..07`. De Windows Development Build is
  aangemaakt, maar de vereiste Game View- en player-playthrough ontbreekt.
- **Formele performance:** `AC-WRL-002-08`, `AC-WRL-004-08` en
  `AC-WRL-007-08`. Er is nog geen goedgekeurd minimumdevice of meetbudget.
- **Latere-wave gameplay:** `AC-CHR-005-02..06`, `AC-CHR-006-05`,
  `AC-CHR-007-04`, `AC-CHR-007-06`, `AC-WRL-002-03..05`,
  `AC-WRL-002-08`, `AC-WRL-003-04..05`, `AC-WRL-003-07`,
  `AC-WRL-004-05`, `AC-WRL-004-08`, `AC-WRL-007-08`,
  `AC-WRL-008-07`, `AC-WRL-009-07`, `AC-WRL-013-06`,
  `AC-WRL-014-04` en `AC-WRL-016-01..08`. Hiervoor ontbreken onder meer echte
  combat/skillpresentatie, encounterhandoff, victory/defeat/respawn,
  rewards/shopverlening en verhaal-, NPC-, chest-, puzzle- en dungeoncontent.

macOS/Xcode-native compile, signing en echte iOS-devicevalidatie blijven als
externe platformbeperking in het bewijsrapport vastgelegd. De Windows-export
van het Xcode-project verandert die grens niet.

## Count check

| Feature | Pass | Deferred | Blocked | Total |
| --- | ---: | ---: | ---: | ---: |
| PLY-005 | 0 | 8 | 0 | 8 |
| PLY-006 | 7 | 0 | 0 | 7 |
| CHR-001 | 0 | 8 | 0 | 8 |
| CHR-002 | 8 | 0 | 0 | 8 |
| CHR-003 | 7 | 0 | 0 | 7 |
| CHR-004 | 8 | 0 | 0 | 8 |
| CHR-005 | 2 | 5 | 0 | 7 |
| CHR-006 | 0 | 8 | 0 | 8 |
| CHR-007 | 6 | 2 | 0 | 8 |
| WRL-002 | 0 | 8 | 0 | 8 |
| WRL-003 | 0 | 7 | 0 | 7 |
| WRL-004 | 0 | 8 | 0 | 8 |
| WRL-005 | 0 | 7 | 0 | 7 |
| WRL-006 | 0 | 7 | 0 | 7 |
| WRL-008 | 7 | 1 | 0 | 8 |
| WRL-009 | 6 | 1 | 0 | 7 |
| WRL-019 | 0 | 8 | 0 | 8 |
| PLY-007 | 0 | 7 | 0 | 7 |
| CHR-008 | 0 | 7 | 0 | 7 |
| CHR-009 | 8 | 0 | 0 | 8 |
| WRL-007 | 0 | 8 | 0 | 8 |
| WRL-011 | 8 | 0 | 0 | 8 |
| WRL-012 | 8 | 0 | 0 | 8 |
| WRL-013 | 7 | 1 | 0 | 8 |
| WRL-014 | 7 | 1 | 0 | 8 |
| WRL-016 | 0 | 8 | 0 | 8 |
| **Wave 1 total** | **89** | **110** | **0** | **199** |

Structurele validatie vereist daarnaast 199 unieke Wave 1-criterium-ID's,
199 unieke `W1-PLAN-*`-TestIds, nul `UserStoryId`/`FeatureId`-verschillen,
uitsluitend de drie toegestane statuswaarden en niet-lege `Evidence` voor
iedere `Pass`-rij.
