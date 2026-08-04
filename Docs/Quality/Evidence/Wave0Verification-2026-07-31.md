# Wave 0-verificatiebewijs — 2026-07-31

## Doel en beslisgrens

Dit document registreert uitsluitend controles die op 31 juli 2026 werkelijk
zijn uitgevoerd voor de Wave 0-implementatie. Het is geen verklaring dat Wave
0 als geheel gereed is. De gezaghebbende criteria staan in
`Docs/Quality/AcceptanceCriteriaTraceability.csv`.

Na koppeling van uitsluitend volledig gedekte lokale criteria bevat de matrix:

- `Pass`: 16;
- `Deferred`: 157;
- `Blocked`: 15.

Een groen technisch contract bewijst alleen het gedrag dat die controle direct
observeert. De geslaagde Android-build vervangt geen installatie of runtimecheck
op een fysiek apparaat. De iOS-Xcode-export vervangt geen Xcode-compile,
codesigning of runtimecheck op een fysiek apparaat. Ook een stagingroundtrip,
clean-checkouttest, herhaalde Editor-lifecyclecheck en mobiele
performancecontrole ontbreken nog.

## Uitgevoerde controles

### W0-EVID-STATIC-20260731

Statische Wave 0-contractgate.

Commando:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\CI\Validate-Wave0Contracts.ps1
```

Resultaat: **geslaagd, 11 van 11 validatiegroepen**.

De geslaagde groepen waren:

1. Unity editor version;
2. Unity package pins;
3. Supabase CLI pin;
4. Wave-0 CI workflow contract;
5. GDD v1.1 authority;
6. Acceptance-criteria traceability;
7. Repository governance placement;
8. Unity root-only special folders;
9. SoulCastersInput contract;
10. No SQLite in first-party or backend code;
11. No SQL or secrets in first-party Unity assets.

De gate vereist geen Unity-installatie, licentie, netwerkverbinding of secrets.
De bron van de controle is `Tools/CI/Validate-Wave0Contracts.ps1`; CI voert
dezelfde standalone gate uit via `.github/workflows/wave0-contracts.yml`.

Een mutation smoke test tegen opzettelijk ongeldige fixtures meldde **16
overtredingen**. Dit was een negatieve controle van de gate en geen wijziging
aan de repository-inhoud.

### W0-EVID-DB-20260731

Schone lokale Supabase-database.

Reproduceerbare commando's uit het project:

```powershell
npm ci
npm run backend:start
npm run backend:reset
npm run backend:test:db
npm run backend:lint:db
npm run backend:stop
```

Uitgevoerde omgeving: lokale Supabase-stack met project-scoped Supabase CLI
`2.110.0`; geen staging- of productieomgeving.

Resultaat:

- schone `supabase db reset`: **geslaagd**;
- pgTAP: **41 van 41 geslaagd** (`28` in
  `001_wave0_foundation_test.sql` en `13` in
  `002_account_profiles_test.sql`);
- `supabase db lint --local --level warning`: **`[]`**, dus geen meldingen op
  het gekozen warningniveau;
- de lokale stack is na de verificatie gestopt.

De tests controleren onder meer het minimale accountprofiel, Auth-trigger,
constraints, minimale grants, geforceerde RLS, own-profile-read, afwijzing van
clientwrites, private-schema-afscherming en het niet-gevoelige health-RPC-
contract. Zij bewijzen geen hosted staginggedrag en geen nog niet bestaande
economy-, purchase-, Soul- of Arena-tabellen.

### W0-EVID-AUTH-REST-20260731

Lokale Auth/PostgREST-smoke.

Er is tegen de schone lokale stack een ad-hoc integratiereeks uitgevoerd via de
lokale Auth- en REST-endpoints:

1. `POST /auth/v1/signup` met synthetische accountgegevens;
2. bevestiging en e-mail/wachtwoordlogin via lokale Auth;
3. lezen van de eigen expliciete profielprojectie via
   `GET /rest/v1/account_profiles`;
4. aanroepen van `POST /rest/v1/rpc/backend_health_v1` met de verkregen
   gebruikerssessie.

Resultaat: **geslaagd**. De signup activeerde de databasetrigger en maakte
precies één profiel voor de Auth-identiteit. De bevestigde gebruiker kon na
login uitsluitend de eigen expliciete profielprojectie lezen en de health-RPC
gaf het stabiele v1-resultaat terug.

Deze smoke is niet als herbruikbaar script of runnerreport gecommit. Hij geldt
daarom als aanvullend lokaal integratiebewijs, niet als zelfstandig bewijs voor
de stagingcriteria van `ACC-002`, `ACC-003`, `ONL-001` of `SAV-002`.

### W0-EVID-DENO-20260731

Edge Function-contracten.

Uitgevoerde toolversie: Deno `2.9.4`. De controles volgen exact de stappen in
`.github/workflows/backend.yml`:

```text
deno fmt --check (alle .ts- en deno.json-bestanden onder supabase/functions en supabase/tests/functions)
deno lint supabase/functions supabase/tests/functions
deno check --frozen (health-v1, profile-v1, progress-sync-v1 en guest-link-v1 met hun eigen lockfile)
deno test --frozen --config supabase/tests/functions/deno.json --lock supabase/tests/functions/deno.lock supabase/tests/functions
```

Resultaat:

- formatting: **geslaagd**;
- lint: **geslaagd**;
- frozen typecheck: **4 van 4 entrypoints geslaagd**;
- functietests: **31 van 31 geslaagd**.

De 31 tests dekken Auth-afwijzing en actorafleiding, expliciete
databaseprojecties, health/profile-responses, requestgrenzen, de lege
productieallowlist voor progress-sync, revisionsconflicten en het veilige
guest-linkpreviewcontract. De handlers zijn hierbij met gecontroleerde fakes
getest. De lokale Edge Runtime-container is niet end-to-end via HTTP getest,
omdat de eerste image-pull niet binnen de beschikbare verificatietijd
voltooide.

### W0-EVID-STAGING-DEPLOY-20260731

Hosted development deployment voor het Supabase-project
`bswgmxhqtxnzhciqypjs`.

Uitgevoerd:

```powershell
npm.cmd exec -- supabase link --project-ref bswgmxhqtxnzhciqypjs
npm.cmd exec -- supabase db push --dry-run
npm.cmd exec -- supabase db push
npm.cmd exec -- supabase secrets set SB_PUBLISHABLE_KEY=<lokale publishable key>
npm.cmd exec -- supabase functions deploy --project-ref bswgmxhqtxnzhciqypjs
npm.cmd exec -- supabase functions list --project-ref bswgmxhqtxnzhciqypjs
```

Resultaat:

- projectstatus: **ACTIVE_HEALTHY**;
- de Wave-0-migration is toegepast;
- een aansluitende `supabase db lint --linked --level warning` gaf `results: []`
  en geen schemafouten;
- een tweede `supabase db push --dry-run` meldde dat de remote database up-to-date
  is;
- `guest-link-v1`, `health-v1`, `profile-v1` en `progress-sync-v1` staan
  **ACTIVE** met `verify_jwt=true`;
- een unauthenticated request naar `health-v1` gaf correct HTTP **401**.

Dit is deployment- en boundarybewijs, geen volledige stagingroundtrip. Een
synthetische signup/verification/login, authenticated health/profile/sync-flow,
SMTP-controle en Unity-client tegen deze hosted omgeving moeten nog worden
uitgevoerd. Daarom blijven alle stagingcriteria hun bestaande `Deferred`- of
`Blocked`-status houden.

### W0-EVID-PLATFORM-PURE-20260731

Secure-session- en callbackcontracten.

Een tijdelijke lokale reflection-harness voerde de pure tests voor Auth en het
platformcontract uit vanuit:

- `AuthContractTests`;
- `CryptographicAuthCallbackMaterialSourceTests`;
- `AuthCallbackStateCodecTests`;
- `InMemoryAuthCallbackStateStoreTests`;
- `InMemorySecureSessionStoreTests`.

Resultaat: **19 van 19 geslaagd**. Daarnaast zijn de Accounts- en
Platform-bronnen met Unity's Roslyn-referenties voor de Editor-, Android- en
iOS-compilatiecontext gecontroleerd.

Dit resultaat bewijst de pure RFC 7636 S256-vorm, begrensd callbackmateriaal,
eenmalige en gelijktijdig veilige state-consumptie, providerneutrale
authresultaten en de niet-persistente Editorstore. De tijdelijke harness is
niet gecommit en dit is nadrukkelijk geen Unity Test Runner-resultaat, geen
Android/iOS-playerbuild, geen IL2CPP-linktest en geen Keystore/Keychain-test op
een fysiek apparaat. De later uitgevoerde iOS-export levert afzonderlijk
IL2CPP- en Xcode-exportbewijs, maar nog steeds geen native Xcode-link- of
devicebewijs.

### W0-EVID-UNITY-20260731

Finale Unity Test Runner-suites.

Uitgevoerd met Unity `6000.4.8f1` op Windows 11 in batchmode tegen de actuele
werkboom:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe' `
  -batchmode -nographics `
  -projectPath 'D:\Soul Casters Legends Reborn' `
  -runTests -testPlatform EditMode `
  -testResults 'D:\Soul Casters Legends Reborn\TestResults\Wave0EditModeFinal.xml' `
  -logFile 'D:\Soul Casters Legends Reborn\Logs\Wave0EditModeFinal.log'

& 'C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe' `
  -batchmode -nographics `
  -projectPath 'D:\Soul Casters Legends Reborn' `
  -runTests -testPlatform PlayMode `
  -testResults 'D:\Soul Casters Legends Reborn\TestResults\Wave0PlayModeFinal.xml' `
  -logFile 'D:\Soul Casters Legends Reborn\Logs\Wave0PlayModeFinal.log'
```

Resultaat:

- Edit Mode: **102 van 102 geslaagd**, 0 failed, 0 skipped,
  `1.0025871 s`;
- Play Mode: **12 van 12 geslaagd**, 0 failed, 0 skipped,
  `2.7892676 s`.

Aanvullende gegenereerde-projectcompilatie:

```powershell
dotnet build SoulCasters.Editor.csproj --no-restore
```

Resultaat: **exitcode 0, 0 errors en 0 first-party sourcewarnings**. De enige
meldingen zijn de bestaande vendor-DOTween `MSB3274`/`MSB3275`-
referentiewaarschuwingen: de vendorassemblies richten zich op .NET Framework
4.7.2, terwijl het door Unity gegenereerde project 4.7.1 target. Het volledige
resultaat staat lokaal in `Logs/DotnetEditorBuildAuditFinal.log`.

De Play Mode-suite bevat vier Bootstrap-tests en acht inputtests. Daarmee is de
eerdere gerichte inputdiagnose volledig opgevolgd; het eerdere tussenresultaat
van 5/8 is niet meer de finale toestand. De auditfinale regressiedekking omvat
aanvullend:

- de volledige inputcontextmatrix van toegestane en geweigerde acties;
- synchrone ES3-initialisatie op de aanroepende Unity-thread;
- behoud van een gearchiveerde guest en creatie van een nieuw actief profiel;
- bescherming tegen een stale session-restore die een nieuwere deeplink-
  callbacksession zou overschrijven;
- healthresponses `401` en `403` als verlopen/ongeldige sessie waarvoor
  herauthenticatie nodig is;
- Bootstrap met een verlopen sessie: herauthenticatie wordt gevraagd terwijl
  de syncstatus veilig `SyncIdle` blijft.

De suite bevat daarnaast de pure Domain/Application-contracten, Easy Save-
adaptertests, Auth/callbacktests, Supabase-gatewaytests en de Android-
manifestpostprocessor-regressietest.

`Logs/` en `TestResults/` zijn lokale, genegeerde werkbestanden. De aantallen,
duur, omgeving en relevante testnamen zijn daarom duurzaam in dit rapport
vastgelegd.

### W0-EVID-BOOTSTRAP-20260731

Bootstrap- en assetvalidatie.

Commando:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe' `
  -batchmode -nographics -quit `
  -projectPath 'D:\Soul Casters Legends Reborn' `
  -executeMethod SoulCasters.Editor.BootstrapProjectValidator.ValidateForBatchMode `
  -logFile 'D:\Soul Casters Legends Reborn\Logs\BootstrapValidationFinal.log'
```

Resultaat: **geslaagd, exitcode 0**. De validator bevestigde buildindex 0,
Localization-tabellen en metadata, de Bootstrap-scene, gegenereerde prefabs,
lokalisatiekeys, Missing Scripts en vereiste serialized references binnen de
gegenereerde Bootstrap-slice. De Play Mode-suite bevestigde daarnaast één
zichtbare composition root, safe-area-ankers, veilige guest/offlinefallback en
exacte Engelse/Nederlandse eerste-startkeuzes.

### W0-EVID-ANDROID-20260731

Android Development Player.

Commando:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe' `
  -batchmode -nographics -quit `
  -projectPath 'D:\Soul Casters Legends Reborn' `
  -buildTarget Android `
  -executeMethod SoulCasters.Editor.MobileDevelopmentBuild.BuildAndroidDevelopment `
  -logFile 'D:\Soul Casters Legends Reborn\Logs\AndroidDevelopmentBuildAuditFinal.log'
```

Resultaat: **geslaagd en door de strikte outputvalidator geaccepteerd**.

- Unity: `6000.4.8f1`;
- configuratie: Development, IL2CPP, ARM64;
- artifact: `Artifacts/Mobile/SoulCasters-Android-Development.apk`;
- grootte: `89,778,844` bytes;
- SHA-256:
  `5DD5BFD8C77165DE1CACDDFA90496E55FA50AC9957FB22E8F08283CAE7B410E7`;
- buildresultaat: `Success`, nul BuildReport-errors;
- finale buildlog: 0 first-party C#-compilerwarnings en 0 Android App
  Info-warnings;
- bekende vendorwaarschuwing: één unieke Pixel Crushers-waarschuwing,
  `InputDeviceManager.cs:281` `CS0184`, is door Unity viermaal afgedrukt;
- callbackroute: precies één geëxporteerde launcherroute met VIEW, DEFAULT en
  BROWSABLE voor `soulcasters://auth/callback`;
- de incrementele manifestpostprocessor-regressie en idempotentie zijn groen in
  de finale Edit Mode-suite en in een gerichte rerun van **1/1**.

De APK is niet op een fysiek Android-apparaat geïnstalleerd of gestart. Deze
build promoveert daarom geen criterium dat een target-device-, touch-,
oriëntatie-, resume- of performanceobservatie vereist.

### W0-EVID-IOS-EXPORT-20260731

iOS Development Xcode-export.

Commando:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.8f1\Editor\Unity.exe' `
  -batchmode -nographics -quit `
  -projectPath 'D:\Soul Casters Legends Reborn' `
  -buildTarget iOS `
  -executeMethod SoulCasters.Editor.MobileDevelopmentBuild.BuildIosDevelopment `
  -logFile 'D:\Soul Casters Legends Reborn\Logs\IosDevelopmentBuildFinal.log'
```

Resultaat: **geslaagd en door de strikte outputvalidator geaccepteerd**.

- Unity `6000.4.8f1` herkende de geïnstalleerde bijpassende iOS Build Support;
- profiel: `iOS Development`, Development, IL2CPP en ARM64;
- export: `Artifacts/Mobile/SoulCasters-iOS-Development`;
- het gegenereerde Xcode-project gebruikt bundle-id
  `com.thebluepapasmurf.soulcasters` en deployment target iOS `15.0`;
- Unity rapporteerde `Build Finished, Result: Success`, nul BuildReport-errors
  en nul first-party C#-compilerwarnings;
- de vijf unieke compilerwaarschuwingen komen uitsluitend uit de bestaande
  vendorcode van Damage Numbers Pro en betreffen het obsolete
  `Object.GetInstanceID()`;
- `Info.plist` bevat precies één registratie voor het URL-scheme
  `soulcasters`, behorend bij het runtimecontract
  `soulcasters://auth/callback`;
- `SoulCastersKeychain.mm` is precies éénmaal als file reference en éénmaal in
  de Xcode Sources-buildfase opgenomen;
- SHA-256 van de gevalideerde `Info.plist`:
  `1C9DCDA740EA043934A030BABC7B54A3FC59A6A841C328827E7CE7522DD9B103`;
- SHA-256 van `project.pbxproj`:
  `8673B727E7188A8ED0F0FD329CA17A8CDAE4E7BD1FF4E32AE5A6128DC4D892A9`;
- SHA-256 van de geëxporteerde `SoulCastersKeychain.mm`:
  `CC621C86110CEE162AE1AD2ACF08614272F7FA5F55A46F4E493450600C3FC390`.

De resterende blokkade is nu uitsluitend de Apple-toolchain- en
devicegrens: Windows kan het Xcode-project exporteren, maar niet met Xcode
compileren, native linken, signen, als IPA installeren of op een iPhone/iPad
uitvoeren. Er is bovendien nog geen Apple Development Team ingesteld. Daarom
promoveert deze export geen criterium dat Xcode-, signing-, Keychain-runtime-,
deeplink-runtime-, lifecycle-, oriëntatie- of devicebewijs vereist.

## Naar `Pass` gepromoveerde lokale criteria

Alleen onderstaande criteria zijn gepromoveerd. Iedere rij in de CSV verwijst
naar het relevante bewijs-ID en de concrete test of gate.

| Criteria | Direct lokaal bewijs |
| --- | --- |
| `AC-PLY-004-01`, `AC-PLY-004-02`, `AC-PLY-004-04`, `AC-PLY-004-05`, `AC-PLY-004-06`, `AC-PLY-004-07` | statische inputcontractgate plus de volledig groene inputfixture in Play Mode; de Blocked-context is ook in Edit Mode voor alle vijf Wave-0-acties getest |
| `AC-ONL-002-02`, `AC-ONL-003-01`, `AC-ONL-003-02`, `AC-ONL-003-05` | schone reset en pgTAP-grant/FK/RLS/eigenaarmatrix, 41/41 |
| `AC-ONL-002-06` | `database_test.ts` vereist de expliciete profielprojectie; de vier productie-endpoints typechecken en de functietests zijn 31/31 groen |
| `AC-ONL-003-08` | strikte request-, body-, type-, lengte-, versie-, revision- en UUID-validatietests voor alle huidige Wave-0-endpoints |
| `AC-SAV-004-03` | `SynchronizeAsync_WhenAlreadyRunning_JoinsSingleInFlightTask` |
| `AC-SAV-005-03` | lege productieallowlist in Edit Mode plus server-side afwijzing van iedere niet-lege productiebatch |
| `AC-SAV-007-04` | unsupported contract- en serverconfigversies worden door de huidige write-endpoints afgewezen |
| `AC-ACC-001-01` | `BootstrapScene_FirstStart_LocalizesExactGuestAndAccountChoices` voor Engels en Nederlands |

De volgende groepen blijven bewust niet-Pass:

- `AC-ACC-001-05`: de capability-unit-test is groen, maar integratiebewijs dat
  iedere relevante UI- en use-case-ingang de gate gebruikt ontbreekt;
- `PLY-003` en `TEC-001`: een APK-build vervangt geen target-devicecontrole;
- alle rijen met omgeving `Staging`: geen hosted stagingroundtrip uitgevoerd;
- `TEC-011-08`: geen clean-checkoutreproductie;
- `TEC-011-09`: geen vastgelegde herhaalde open/compile/Play/stop/exit-reeks;
- cross-wavecriteria: de afhankelijke gameplay-, account-, economy- of
  progressionslice bestaat nog niet;
- startup/restart, volledige accountwisseling en end-to-end offlineherstel:
  de huidige pure tests bewijzen deze bredere flows niet volledig.

## Nog uit te voeren exitgates

1. APK installeren en de relevante flows uitvoeren op een goedgekeurd
   representatief Android-deviceprofiel.
2. De geëxporteerde iOS Development-build op een geschikte macOS/Xcode-runner
   compileren en signen; daarna installatie, Keychain en callback op een
   fysiek Apple-device testen.
3. Een authenticated hosted-stagingroundtrip voor Auth, Edge Functions, RLS,
   profiel en sync; de deployment zelf is nu uitgevoerd maar nog niet als
   volledige gebruikersflow bewezen.
4. Een clean checkout volledig herstellen, compileren, testen en bouwen.
5. De vereiste herhaalde Unity lifecyclecycli uitvoeren en vastleggen.
6. De mobiele performancebaseline op een goedgekeurd deviceprofiel meten.
