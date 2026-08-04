# Wave 2 compliance

## Scope en bewijsgrens

`AcceptanceCriteriaTraceability.csv` bevat voor Wave 2 precies 283
acceptatiecriteria verdeeld over 37 GDD-features. `UserStoryId` is gelijk aan
`FeatureId` en iedere rij heeft een stabiele `W2-PLAN-*`-TestId. De scope is:

- 22 CMB-features met 168 criteria;
- 4 QTE-features met 32 criteria;
- 6 MOM-features met 48 criteria;
- 5 BOS-features met 35 criteria.

Daarbinnen zijn 31 features met 242 criteria `Must` en 6 features met 41
criteria `Should`. Beide groepen horen bij de goedgekeurde Wave-2-scope.

Deze eerste Wave-2-snapshot registreert planning en verificatiegrenzen. Er is
nog geen Wave-2-test- of runtimebewijs uitgevoerd of beoordeeld. Daarom zijn
alle 283 nieuwe criteria `Deferred` en is hun `Evidence` leeg. Implementatie,
een groene compile of een geslaagde test mag een rij pas naar `Pass`
promoveren wanneer het volledige criterium in alle genoemde omgevingen is
bewezen en het duurzame evidenceanker is ingevuld.

## Huidige status

- **Pass: 0.** Er is nog geen uitgevoerd Wave-2-bewijs geregistreerd.
- **Deferred: 283.** Implementatie en/of vereist runtime-, staging-, player-,
  device- of performancebewijs ontbreekt.
- **Blocked: 0.** Bekende later-wave- en devicegrenzen zijn bewust Deferred;
  zij zijn geen onverwachte implementatieblokkade in deze snapshot.

Voor de volledige repository resulteert dit samen met de ongewijzigde Wave
0/1-status in **105 Pass / 550 Deferred / 15 Blocked = 670 criteria**.

## Autoriteits- en deferralgrenzen

Wave 2 publiceert alleen een lokaal `Victory`, `Defeat`, `Abandoned` of
`Error`-resultaat. Geen enkele Wave-2-rij mag bewijs ontlenen aan een lokale
reward-, defeated-, story-, account-, Soul-, economy- of Arena-mutatie. Er
zijn voor deze wave geen Supabase-migrations, Edge Functions of RLS-wijzigingen
voorzien.

De volgende criteria blijven ook na een complete lokale combatslice Deferred
totdat de genoemde latere eigenaar bestaat:

- `AC-CMB-012-07`: gelijk gedrag voor servergevalideerde Arena-AI;
- `AC-CMB-015-07`: koppeling naar reward-, progression- of Arena-systeem;
- `AC-CMB-016-07`: servergevalideerde Arena-defense-teamdata;
- `AC-CMB-018-03`: niet-manipuleerbare officiële Arena-resultaatverwerking;
- `AC-BOS-001-06`: integratie met de canonieke Soulcollectie;
- `AC-BOS-001-07`: officiële story- en rewardtransactie;
- `AC-BOS-005-04`: presentation skip versus officieel rewardresultaat;
- `AC-BOS-005-06`: exactly-once storyprogressie en bossrewards;
- `AC-BOS-005-07`: officiële completionstate in de wereld.

De volgende criteria vereisen representatieve fysieke apparaten en/of een
goedgekeurd performancebudget en blijven tot dat bewijs Deferred:

- `AC-CMB-019-06`;
- `AC-CMB-021-05..07`;
- `AC-QTE-004-07`.

Andere landscape-, touch-, focus-, audio-, haptiek- of performancecriteria
worden eveneens alleen gepromoveerd als hun exacte criteriumtekst door de
vastgelegde simulator-/player-/deviceomgeving wordt gedekt.

## Vereist bewijs vóór promotie

- **Edit Mode:** formules, fixed-pointgrenzen, RNG, turnqueue, targets,
  effects, cooldowns, Momentum, QTE-grenzen, AI en bossfases.
- **Play Mode:** additive scene-lifecycle, team- en actieflow, inputcontexten,
  QTE-presentatie, pause/speed/focus, camera/listener, feedback, retry/return
  en exact Campaignherstel.
- **Statisch/content:** asmdefrichting, publieke contracts, unieke IDs,
  gevalideerde content, scenes/buildindex, localization keys, vendorgrenzen en
  ontbrekende serialized references.
- **Authority/failure:** nul waardevolle persistence- of Supabase-calls,
  exactly-once lokaal resultaat, concurrency, cancellation, late callbacks,
  syncbarrier en corrupte/nieuwere device-settings.
- **Player/device:** Android ARM64 IL2CPP, iOS-export en waar het criterium dat
  vereist echte touch-, focus-, audio-, haptiek- en performancecaptures.

Een Windows-, Android- of iOS-build bewijst packaging/compileerbaarheid, maar
niet automatisch runtime-, device- of performancegedrag.

## Count check

| Feature | Pass | Deferred | Blocked | Total |
| --- | ---: | ---: | ---: | ---: |
| CMB-001 | 0 | 8 | 0 | 8 |
| CMB-002 | 0 | 10 | 0 | 10 |
| CMB-004 | 0 | 10 | 0 | 10 |
| CMB-005 | 0 | 6 | 0 | 6 |
| CMB-006 | 0 | 7 | 0 | 7 |
| CMB-007 | 0 | 7 | 0 | 7 |
| CMB-008 | 0 | 7 | 0 | 7 |
| CMB-009 | 0 | 7 | 0 | 7 |
| CMB-010 | 0 | 7 | 0 | 7 |
| CMB-011 | 0 | 11 | 0 | 11 |
| CMB-012 | 0 | 8 | 0 | 8 |
| CMB-013 | 0 | 8 | 0 | 8 |
| CMB-014 | 0 | 7 | 0 | 7 |
| CMB-015 | 0 | 7 | 0 | 7 |
| CMB-016 | 0 | 8 | 0 | 8 |
| CMB-017 | 0 | 7 | 0 | 7 |
| CMB-018 | 0 | 6 | 0 | 6 |
| CMB-019 | 0 | 7 | 0 | 7 |
| CMB-020 | 0 | 7 | 0 | 7 |
| CMB-021 | 0 | 7 | 0 | 7 |
| CMB-022 | 0 | 8 | 0 | 8 |
| CMB-023 | 0 | 8 | 0 | 8 |
| QTE-001 | 0 | 10 | 0 | 10 |
| QTE-002 | 0 | 8 | 0 | 8 |
| QTE-003 | 0 | 7 | 0 | 7 |
| QTE-004 | 0 | 7 | 0 | 7 |
| MOM-001 | 0 | 8 | 0 | 8 |
| MOM-002 | 0 | 8 | 0 | 8 |
| MOM-003 | 0 | 8 | 0 | 8 |
| MOM-004 | 0 | 8 | 0 | 8 |
| MOM-005 | 0 | 9 | 0 | 9 |
| MOM-006 | 0 | 7 | 0 | 7 |
| BOS-001 | 0 | 7 | 0 | 7 |
| BOS-002 | 0 | 7 | 0 | 7 |
| BOS-003 | 0 | 7 | 0 | 7 |
| BOS-004 | 0 | 7 | 0 | 7 |
| BOS-005 | 0 | 7 | 0 | 7 |
| **Wave 2 total** | **0** | **283** | **0** | **283** |

Structurele validatie vereist daarnaast 283 unieke Wave-2-criterium-ID's,
283 unieke `W2-PLAN-*`-TestIds, exact 37 features, gelijkheid van
`UserStoryId` en `FeatureId`, uitsluitend geldige statuswaarden en niet-lege
`Evidence` voor iedere toekomstige `Pass`-rij.
