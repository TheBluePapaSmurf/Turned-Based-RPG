# Wave 2-verificatiebewijs — 2026-08-01

## Doel en huidige bewijsstatus

Dit document is het duurzame bewijsregister voor de Wave-2-combatvertical.
Het aanmaken van de matrix, ADR en dit register is geen gameplay- of
testbewijs. Op deze snapshot is nog geen Wave-2-implementatie geverifieerd en
is geen Wave-2-test, playerbuild, devicecheck of profiler-run als bewijs
geregistreerd.

De gezaghebbende status staat in
`Docs/Quality/AcceptanceCriteriaTraceability.csv` en bevat nu 670 criteria:

- `Pass`: 105;
- `Deferred`: 550;
- `Blocked`: 15.

Wave 2 voegt precies 283 `Deferred`-rijen toe. De criteriumselectie,
later-wavegrenzen en exacte featuretelling staan in
`Docs/Quality/Wave2Compliance.md`.

## Bewijsregister

| Bewijs-ID | Controle | Status | Duurzame uitkomst |
| --- | --- | --- | --- |
| `W2-EVID-STATIC-20260801` | statische repository- en traceabilitygate | Geslaagd | 11/11 validatiegroepen geslaagd; 670/88 totaal en 283/37 voor Wave 2 |
| `W2-EVID-DNP-AUDIT-20260801` | statische Damage Numbers Pro 4.55-import/API/asmdef-audit | Voorwaardelijk geslaagd | Geen vendorstopconditie; integratie blijft Pending voor actuele compile, project-owned prefab, URP/Play Mode, additive cleanup, playerbuilds en devices; zie `Docs/Quality/Wave2DamageNumbersProAudit.md` |
| `W2-EVID-EDIT-20260801` | finale Unity Edit Mode-suite | Niet uitgevoerd | Geen bewijs geregistreerd |
| `W2-EVID-PLAY-20260801` | finale Unity Play Mode-suite | Niet uitgevoerd | Geen bewijs geregistreerd |
| `W2-EVID-CONTENT-20260801` | content-, scene-, prefab- en serialized-referencevalidatie | Niet uitgevoerd | Geen bewijs geregistreerd |
| `W2-EVID-AUTHORITY-20260801` | lokale-resultaat- en persistence-authoriteitscontrole | Niet uitgevoerd | Geen bewijs geregistreerd |
| `W2-EVID-BUILDS-20260801` | Windows, Android ARM64 IL2CPP en iOS-export | Niet uitgevoerd | Geen bewijs geregistreerd |
| `W2-EVID-DEVICE-20260801` | fysieke touch/audio/haptiek/focuschecks | Niet uitgevoerd | Vereiste apparaten ontbreken in deze snapshot |
| `W2-EVID-PERF-20260801` | profilerbaselines normal encounter, boss, QTE en scene-lifecycle | Niet uitgevoerd | Geen goedgekeurde harde budgetten of captures geregistreerd |

Een bewijs-ID mag pas in traceability worden gebruikt nadat de controle
daadwerkelijk is uitgevoerd en deze tabel, waar van toepassing, commit/build,
Unity-versie, commando/scenario, aantallen, failures/skips, omgeving en
relevante artifacthashes of capturelocaties vastlegt.

`W2-EVID-STATIC-20260801` is alleen structureel governancebewijs. Het bewijst
geen combatgedrag en promoveert daarom op zichzelf geen acceptatiecriterium.

`W2-EVID-DNP-AUDIT-20260801` bewijst alleen dat statische inspectie van DNP
4.55 en de geïsoleerde adapter geen vendorincompatibiliteit of huidige
stopconditie vond. Tijdens de audit zijn drie first-party API-, pool- en
tekstrefreshafwijkingen gecorrigeerd zonder vendorcode te wijzigen. Een
actuele adaptercompile, first-party prefab/serialized references, URP-render,
overflowstress, retry/unload-cleanup en platform-/devicebewijs ontbreken nog.
Daarom promoveert ook dit bewijs geen `CMB-020`-criterium.

## Geplande reproduceerbare controles

### Statische contractgate

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass `
  -File .\Tools\CI\Validate-Wave0Contracts.ps1
```

De historische entrypointnaam blijft bestaan voor CI-compatibiliteit, maar de
gate moet na Wave 2 alle 670 rijen, de exacte 283/37-Wave-2-subset, ADR-0008,
compliance/evidence en de bestaande governance-/platformcontracten valideren.

Uitgevoerd op 1 augustus 2026 vanuit de repositoryroot. Resultaat: **geslaagd,
11 van 11 validatiegroepen**, zonder Unity-installatie/licentie, netwerk of
secrets. De gate valideerde onder meer exact 670 unieke criteria, 88 unieke
features, 283 unieke `W2-PLAN-*`-rijen, 37 Wave-2-features, alle verwachte
per-feature-ID-reeksen en de verplichte Wave-2-kwaliteitsdocumenten.
De gecontroleerde werkboom was gebaseerd op `main`-HEAD
`358abbaa631856c552284ce744f52444b685d1bb` plus de actieve Wave-2-wijzigingen;
dit is geen vervanging voor de finale gate op de uiteindelijke commit.

### Damage Numbers Pro-audit

De statische audit is vastgelegd in
`Docs/Quality/Wave2DamageNumbersProAudit.md`. De packageversie, importmetadata,
publieke 4.55-API, asmdef-isolatie, brongebaseerde platformgrens,
poolbegrenzing, additive lifetime en shaders zijn gecontroleerd. De uitkomst
is **voorwaardelijk geschikt, geen stopconditie**. Historische Editor- en
IL2CPP-artifacts ondersteunen alleen de vendorcompatibiliteit en gelden niet
als bewijs voor de actuele Combatadapter.

### Unity-tests

Voer de volledige Edit Mode- en Play Mode-suites uit met Unity 6000.4.8f1.
Registreer de finale XML-resultaten en logs met totaal, geslaagd, failed,
skipped en duur. Gerichte regressieruns zijn ondersteunend; alleen de finale
volledige suites gelden als repositorybreed bewijs.

### Content en authority

Registreer afzonderlijk:

- asmdef-/dependencyrichting en scene/buildindex;
- unieke prototypecontent, skills, effects, bossfases, localization keys en
  project-owned vendorwrappers;
- ontbrekende prefab-/scene-/ScriptableObjectreferences;
- exactly-once lokaal resultaat en afwezigheid van Combat-calls naar rewards,
  Campaign-/Soulcasterrepositories, SaveAuthority, pending operations,
  Supabase, Edge Functions of databasecontracten;
- failure-, cancellation-, late-callback-, sync- en settingsrecovery.

### Builds, device en performance

Een geslaagde build of iOS-export registreert alleen compileerbaarheid en
packaging. Device- en performancecriteria vereisen daarnaast platform,
device/OS, resolutie, buildprofiel, warm-up, runs, meetwaarden en captures.
Zolang minimumdevices en budgetten niet zijn goedgekeurd, worden uitsluitend
baselines vastgelegd en blijven formele performanceclaims Deferred.

## Promotieregel

Promoveer per criterium, nooit per feature of suite. Behoud de oorspronkelijke
GDD-tekst in `Notes`, vervang de pendingmelding door een korte bewijsconclusie
en vul `Evidence` met het exacte duurzame anker. Criteria met een later-wave-,
staging-, player-, device- of performancecomponent blijven Deferred als dat
deel niet volledig is bewezen, ook wanneer hun lokale deel groen is.
