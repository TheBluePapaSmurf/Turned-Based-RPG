# Wave 1-verificatiebewijs — 2026-08-01

## Doel en beslisgrens

Dit document registreert uitsluitend controles die op 1 augustus 2026
werkelijk zijn uitgevoerd tegen de actuele Wave 1-werkboom. Het is geen
verklaring dat alle Wave 1-acceptatiecriteria gereed zijn. De gezaghebbende
criteria en hun status staan in
`Docs/Quality/AcceptanceCriteriaTraceability.csv`.

De matrix is na de finale lokale verificatie conservatief bijgewerkt. De
huidige snapshot bevat 387 criteria:

- `Pass`: 105;
- `Deferred`: 267;
- `Blocked`: 15.

Ten opzichte van de Wave 0-baseline zijn precies 199 criteria toegevoegd; zij
staan op 89 `Pass` en 110 `Deferred`. Alleen volledig lokale criteria zijn
gepromoveerd; een groene playerbuild of Xcode-export promoveert dus niet
automatisch een runtime- of devicecriterium. Vooral fysieke devicechecks,
hosted Supabase-validatie, formele performancegrenzen en cross-wave gameplay
ontbreken nog. De criteriumselectie en exacte telling staan in
`Docs/Quality/Wave1Compliance.md`.

`Logs/`, `TestResults/` en `Artifacts/` zijn lokale, genegeerde
verificatiewerkbestanden. Daarom zijn de finale aantallen, artifactgroottes en
hashes hieronder duurzaam vastgelegd.

## Resultaatoverzicht

| Bewijs-ID | Controle | Resultaat |
| --- | --- | --- |
| `W1-EVID-STATIC-20260801` | statische repositorycontractgate | 11/11 groepen geslaagd |
| `W1-EVID-UNITY-20260801` | finale Unity Edit/Play Mode-suites | 289/289 en 57/57 geslaagd |
| `W1-EVID-BUILDER-20260801` | herhaalbare Wave 1-contentbuilder | 87/87 hashes gelijk, 0 gewijzigd; generatie overgeslagen |
| `W1-EVID-BACKEND-20260801` | lokale Supabase-reset, pgTAP en Edge Functions | 136/136 plus 40/40 geslaagd |
| `W1-EVID-BUILDS-20260801` | Windows, Android en iOS Development-output | alle drie geslaagd en gevalideerd |

## Uitgevoerde controles

### W1-EVID-STATIC-20260801

Uitgevoerd vanuit de repositoryroot:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass `
  -File .\Tools\CI\Validate-Wave0Contracts.ps1
```

Resultaat: **geslaagd, 11 van 11 validatiegroepen**. De gate controleerde de
Unity-versie, package- en Supabase CLI-pins, het Wave 0/1-CI-contract, GDD
v1.1-authoriteit, de Wave 0/1-traceability, governanceplaatsing, Unity special
folders, het inputcontract en het verbod op SQLite, SQL en secrets in
first-party Unity-assets. De gate vereist geen Unity-licentie, netwerk of
secrets.

### W1-EVID-UNITY-20260801

#### Edit Mode

Finale Edit Mode-run met Unity `6000.4.8f1` op Windows:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe' `
  -batchmode -nographics `
  -projectPath 'D:\Soul Casters Legends Reborn' `
  -runTests -testPlatform EditMode `
  -testResults 'D:\Soul Casters Legends Reborn\TestResults\Wave1EditModeFinal7.xml' `
  -logFile 'D:\Soul Casters Legends Reborn\Logs\Wave1\EditModeFinal7.log'
```

Resultaat: **289 van 289 geslaagd**, 0 failed, 0 skipped, in `6.0172413 s`.
De suite omvat onder meer:

- appearance-, content-ID-, creator-, immutable combat-style-, element- en
  loadoutregels;
- movement, safe spawn, interactierangschikking, transitions, patrol/chase en
  de Wave 1-offlineallowlist;
- inputcontext en automatische desktop/mobile-resolutie;
- Easy Save-cache, pending operations, suspend/transition journals,
  coalescing, retries en conflictgedrag;
- account-, sessie-, Auth- en callbackcontracten;
- Supabase gateway- en Soulcaster/Campaign-repositorycontracten;
- scene-, prefab-, serialized-reference- en builddependencyvalidatie.
- de genegeerde Supabase-configresolver, fail-fast playerbuildgrens en
  injectie in uitsluitend de tijdelijke build-scènekopie.

Gerichte regressieruns vóór de finale suite waren eveneens groen:

| Gerichte suite | Resultaat |
| --- | --- |
| `EasySavePersistenceTests` | 21/21 |
| Supabase gateway plus Campaign/Soulcaster repositories | 46/46 |
| `WaveOneOfflineOperationPolicyTests` | 5/5 |
| `WaveOneSceneContentValidationTests` | 10/10 |

De finale 289-test-run bevat deze regressiedekking opnieuw; eerdere
tussentijdse mislukte of afgebroken runs gelden niet als finaal bewijs.

#### Play Mode

Finale Play Mode-run:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe' `
  -batchmode -nographics `
  -projectPath 'D:\Soul Casters Legends Reborn' `
  -runTests -testPlatform PlayMode `
  -testResults 'D:\Soul Casters Legends Reborn\TestResults\Wave1PlayModeFinal5.xml' `
  -logFile 'D:\Soul Casters Legends Reborn\Logs\Wave1\PlayModeFinal5.log'
```

Resultaat: **57 van 57 geslaagd**, 0 failed, 0 skipped, in `5.3865575 s`.
De suite dekt de Bootstrap-accountscope, de authored Campaign-scenes,
interaction/UI-capture, player/camera/collision-presentatie, conflict- en
transitionlifecycle, desktop/mobile-inputisolatie, joystickgedrag, safe area
en de vierstaps creatorinterface.

### W1-EVID-BUILDER-20260801

De niet-geforceerde batch-entrypoint
`SoulCasters.WaveOnePrototype.Editor.WaveOnePrototypeBuilder.BuildAllBatch`
is opnieuw uitgevoerd nadat de gegenereerde Wave 1-output geldig was.

Resultaat:

- alle 87 voor/na-hashes waren gelijk;
- 0 geselecteerde bestanden wijzigden;
- Unity rapporteerde `new=0, changed=0, moved=0, deleted=0` bij import;
- de validator accepteerde de bestaande output en meldde:
  `Wave 1 prototype output is already valid; generation was skipped.`

De finale run staat in `Logs/Wave1/WaveOneBuilderFinal3.log`. Dit bewijst dat
de normale builderroute gevalideerde project-owned output niet opnieuw
serialiseert. De afzonderlijke force-rebuildroute blijft een expliciete
onderhoudsactie.

### W1-EVID-BACKEND-20260801

#### Lokale database

De additieve Wave 1-migration is tegen een schone lokale Supabase-stack
toegepast en daarna met de projectrunner getest:

```powershell
npm.cmd run backend:reset
npm.cmd run backend:test:db
```

Resultaat: de reset paste beide migrations toe; daarna zijn **3 pgTAP-bestanden
met 136 van 136 controles geslaagd**, 0 failures. De databasecontroles omvatten
de bestaande 41 Wave 0-controles en de Wave 1-configuratie,
Soulcaster-, Campaign-, RLS/grant-, idempotency-, revision-, rollback-,
guesttransfer- en rate-limitgrenzen. De finale regressies bewijzen bovendien
dat element-, checkpoint-, deur-, teleporter- en area-operations alleen vanuit
de authoritative authored area worden geaccepteerd en dat element/checkpoint
achter een gesloten authored blocker fail-closed blijven.

Dit was uitsluitend een lokale reset/test. De Wave 1-migration is niet vanuit
deze verificatie naar hosted staging of productie gepusht.

#### Edge Functions

De Edge Functions en hun tests zijn met de CI-versie Deno `2.9.4` via
`npx.cmd --yes deno@2.9.4` en frozen dependencies gelint, getypecheckt en
getest. Lint controleerde 22 bestanden en typecheck slaagde voor alle 4
productie-entrypoints. De finale testset bevat 40 tests:

- `auth_test.ts`: 5;
- `database_test.ts`: 5;
- `guest_link_test.ts`: 10;
- `progress_sync_test.ts`: 10;
- `read_endpoints_test.ts`: 10.

Resultaat: **40 van 40 geslaagd**; lint en typecheck waren eveneens groen.
De tests gebruiken gecontroleerde adapters/fakes en bewijzen daarmee de
handlercontracten, Auth-afwijzing, actorafleiding, validatie, revisions,
idempotente retry, guestlink en foutmapping. Zij vervangen geen hosted
Edge Runtime- of Unity-naar-stagingroundtrip.

### W1-EVID-BUILDS-20260801

#### Windows Development Player

Uitgevoerd via
`SoulCasters.Editor.WaveOneDesktopDevelopmentBuild.BuildWindowsDevelopment`.

Resultaat: **Build Finished, Result: Success** en door de outputvalidator
geaccepteerd.

- artifact: `Artifacts/Desktop/SoulCasters-Windows-Development.exe`;
- grootte: `667,648` bytes;
- SHA-256:
  `2D86C48EFA37B166A1FEC64E06D74BF9DE33040ED526B59EDE03A5181F2F0216`;
- geïnjecteerde playerdata: `SoulCasters-Windows-Development_Data/level0`,
  57.616 bytes, SHA-256
  `969AB680A936D1FB0776FD750B91A5C43631CEF46A878E6A7202F7D6DC20B237`;
- de publieke host en publishable-keymarker zijn in `level0` aangetroffen;
- finale log: `Logs/Wave1/WindowsDevelopmentBuildFinal3.log`.

Dit levert Windows playercompile- en packagingbewijs, geen volledige
handmatige desktop-playthrough.

#### Android Development Player

Uitgevoerd via `SoulCasters.Editor.MobileDevelopmentBuild.BuildAndroidDevelopment`.

Resultaat: **Build Finished, Result: Success** en door de strikte
outputvalidator geaccepteerd.

- profiel: Development, IL2CPP, ARM64;
- artifact: `Artifacts/Mobile/SoulCasters-Android-Development.apk`;
- grootte: `90,307,447` bytes;
- SHA-256:
  `C65842190CAFC6D66A7F43BB91C21E114F80C3CB9C93EF218674B8E9008C2213`;
- inspectie van `lib/` in de APK: uitsluitend `arm64-v8a`;
- de publieke host en publishable-keymarker zijn in verpakt `data.unity3d`
  aangetroffen;
- finale log: `Logs/Wave1/AndroidDevelopmentBuildConfigured.log`.

De APK is nog niet op een fysiek Android-apparaat geïnstalleerd of gestart.
Deze build bewijst dus geen touch-, lifecycle-, oriëntatie- of
performancegedrag op een echt apparaat.

#### iOS Development Xcode-export

Uitgevoerd via `SoulCasters.Editor.MobileDevelopmentBuild.BuildIosDevelopment`
met de bij Unity `6000.4.8f1` behorende iOS Build Support.

Resultaat: **Build Finished, Result: Success**.

- export: `Artifacts/Mobile/SoulCasters-iOS-Development`;
- 3.334 gegenereerde bestanden;
- 967 gegenereerde `.cpp`-bestanden;
- `Unity-iPhone.xcodeproj/project.pbxproj` aanwezig;
- SHA-256 van `project.pbxproj`:
  `9053CBB8373B498262B345EF0C02E92C82A40148AC10068D83F9FABA3F6B9776`;
- de publieke host en publishable-keymarker zijn in `Data/level0` aangetroffen;
- finale log: `Logs/Wave1/IosDevelopmentExportConfigured.log`.

Alle drie playerbuilds valideerden de genegeerde lokale publieke Supabase-
configuratie vóór compilatie en injecteerden haar uitsluitend in de build-
scènekopie. De gecommitte Bootstrap-scene hield lege URL/keyvelden; de key is
niet in buildlogs afgedrukt.

De export bewijst Unity-scriptcompile, IL2CPP-generatie en vorming van een
Xcode-project op Windows. Windows kan dit project niet met Xcode compileren,
native linken, signen of op een iPhone/iPad uitvoeren.

## Wat het lokale bewijs afdekt

De combinatie van de finale Edit/Play Mode-suites, contentvalidatie,
backendtests en drie playeroutputs levert lokaal bewijs voor de geïmplementeerde
Wave 1-contracten: de creator en Soulcasterinvarianten, automatische exclusieve
desktop/mobile-input, de project-owned CampaignShell/area-content,
verkenningsbeweging en interacties, veilige Campaign-persistence, accountscope,
offline operations en de server-side schema-/writegrenzen.

Dit bewijs toont niet aan dat iedere GDD-gebruikersflow op ieder doelapparaat
gebruiksklaar is. De traceabilitymatrix bewaakt daarom het criterium-niveau:
uitsluitend 89 volledig lokale criteria zijn gepromoveerd en 110 Wave
1-criteria blijven `Deferred`.

## Deferred, blocked en resterende risico's

1. **Fysiek Android en performance.** De APK moet nog handmatig worden
   geïnstalleerd en gespeeld. CPU- en GPU-frametime, GC alloc/frame, geheugen
   en laadtijd zijn nog niet op een fysiek apparaat gemeten.
2. **Device Simulator-matrix.** De voorgeschreven Android/iOS-simulaties voor
   16:9, 20:9 met cutout, iPhone-notch en 4:3-tablet vanaf effectief 1280×720
   zijn nog niet handmatig vastgelegd.
3. **Formele performancegrenzen.** Er is nog geen door de projecteigenaar
   goedgekeurd minimumdevice of budget. Alle criteria die zo'n grens vereisen
   blijven `Deferred`, ook wanneer de lokale bewegingstests groen zijn.
4. **Hosted Supabase.** De Wave 1-migration en Edge Function-wijzigingen zijn
   niet naar hosted staging of productie gedeployed. RLS, Auth, functions,
   sync en guesttransfer hebben nog een authenticated stagingroundtrip nodig.
5. **Apple-toolchain.** macOS/Xcode-compile, native link, signing, IPA,
   Keychain/deeplinkruntime en een echte iOS-devicecheck blijven extern
   geblokkeerd.
6. **Cross-wave gameplay.** Echte combat/skillpresentatie, encounterhandoff,
   victory/defeat/respawn, rewards/shop-skillverlening en verhaal-, NPC-,
   chest-, puzzle- en dungeoncontent horen bij latere waves. Dit raakt in elk
   geval `AC-CHR-005-02..06`, `AC-CHR-006-05`, `AC-CHR-007-04`,
   `AC-CHR-007-06`, `AC-WRL-002-03..05`, `AC-WRL-002-08`,
   `AC-WRL-003-04..05`, `AC-WRL-003-07`, `AC-WRL-004-05`,
   `AC-WRL-004-08`, `AC-WRL-007-08`, `AC-WRL-008-07`,
   `AC-WRL-009-07`, `AC-WRL-013-06`, `AC-WRL-014-04` en
   `AC-WRL-016-01..08`.
7. **Guest-linkrateconfiguratie.** Productwaarden voor de private
   guest-linkratelimit vereisen nog een besluit van de projecteigenaar. Totdat
   die configuratie bestaat faalt de server bewust gesloten met HTTP 503 en
   foutcode `guest_link.rate_limit.configuration_missing`; er zijn geen
   willekeurige defaults ingevuld.
8. **Cold-offline permanent account.** Er blijft een te verifiëren risico dat
   een volledig koude start van een permanent account zonder netwerk niet
   voldoende lokale identiteitscontext heeft en eerst een sessierefresh nodig
   heeft. Dit gedrag is niet als ondersteunde end-to-end deviceflow bewezen en
   blijft daarom een expliciete beperking totdat die test groen is of een
   aanvullend contract is vastgesteld.
9. **Fysieke interaction proximity.** De server valideert contentversie,
   actuele authored area, objectmapping en de door/checkpointketen, maar kan de
   fysieke nabijheid tot een pedestal of deur nog niet onafhankelijk bewijzen.
   Daarvoor bestaat geen goedgekeurd serverbewijs- of bewegingscontract. Deze
   allowlist bevat uitsluitend niet-economische prototypeprogressie; een later
   waardevol interactiecontract moet een sterkere server-issued bewijsgrens
   krijgen.

Controllerondersteuning blijft conform scope buiten Wave 1.
