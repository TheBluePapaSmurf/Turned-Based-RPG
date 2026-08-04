# Wave 0 compliance

## Scope and conventions

`AcceptanceCriteriaTraceability.csv` contains the complete Wave 0 selection
from `Docs/GDD/Soul_Casters_GDD_v1.1.docx`: 25 features and 188 acceptance
criteria. Each criterion appears exactly once.

The GDD gives every feature one user story but no separate story identifier.
Following `Docs/Standards/Testing.md`, `UserStoryId` therefore equals
`FeatureId`. A `W0-PLAN-*` TestId is the stable, unique verification-record
identifier; it is not on its own test evidence. A `Pass` row links concrete
runner-, database- or gatebewijs in `Evidence`. Het finale lokale bewijs staat
in `Docs/Quality/Evidence/Wave0Verification-2026-07-31.md`.

## Progress states

The record prefix in `Notes` distinguishes three planning states:

- **Wave-0 foundation (149 criteria):** 16 criteria have complete local
  evidence and are `Pass`; 133 remain `Deferred` because their full observable
  behavior or required environment is not yet verified.
- **Cross-wave (24 criteria):** a Wave-0 feature contract whose observable
  completion depends on a later gameplay, account, or progression slice. All
  24 remain `Deferred`.
- **External blocker (15 criteria):** verification cannot finish without an
  owner/legal decision, provisioned external environment, approved device
  profile, or equivalent external prerequisite. All 15 remain `Blocked`.

These states describe why evidence is absent; they do not weaken an acceptance
criterion or claim partial compliance.

## Status semantics

- `Pass`: linked evidence proves the criterion in the named layer and
  environment. Current count: **16**.
- `Deferred`: implementation or verification is intentionally pending, but no
  unresolved external decision prevents progress. Current count: **157**.
- `Blocked`: an explicit external or product prerequisite prevents valid
  verification. Current count: **15**.

No criterion is marked `Pass` without a concrete evidence link. `Deferred`
contains 133 foundation records and all 24 cross-wave records. A successful
Android build does not change devicecriteria to `Pass`; staging-, hosted-,
clean-checkout-, lifecycle- and performancecriteria likewise keep their
existing non-Pass state.

## Finale lokale verificatiesnapshot

De auditfinale lokale resultaten zijn vastgelegd in
`Docs/Quality/Evidence/Wave0Verification-2026-07-31.md`:

- statische contractgate: 11/11;
- Unity Edit Mode: 102/102, 0 failed, 0 skipped;
- Unity Play Mode: 12/12, 0 failed, 0 skipped;
- `dotnet build SoulCasters.Editor.csproj --no-restore`: exitcode 0, 0 errors,
  0 first-party sourcewarnings; alleen bestaande vendor-DOTween
  `MSB3274`/`MSB3275` door .NET Framework 4.7.2-assemblies tegenover het door
  Unity gegenereerde 4.7.1-project;
- Bootstrap-validator: geslaagd;
- Android Development: Unity 6000.4.8f1, IL2CPP/ARM64, strikte
  outputvalidatie geslaagd;
- Android-APK: 89,778,844 bytes, SHA-256
  `5DD5BFD8C77165DE1CACDDFA90496E55FA50AC9957FB22E8F08283CAE7B410E7`;
- Android-buildlog: 0 first-party C#-warnings, 0 Android App Info-warnings en
  één unieke bestaande Pixel Crushers `CS0184`-vendorwaarschuwing die viermaal
  is afgedrukt;
- lokale backend: pgTAP 41/41, Deno 31/31 en de Auth/PostgREST-smoke geslaagd.

Deze uitgebreidere regressiedekking verandert de statusverdeling niet:
**16 Pass / 157 Deferred / 15 Blocked**. Zij sluit auditrisico's rond de
inputcontextmatrix, ES3-main-threadinitialisatie, archived guests, stale
restore/deeplinkvolgorde en 401/403-herauthenticatie, maar levert geen nieuw
volledig criteriumbewijs voor een statuspromotie.

## Count check

| Feature | Pass | Deferred | Blocked | Total |
| --- | ---: | ---: | ---: | ---: |
| TEC-011 | 0 | 10 | 0 | 10 |
| PLY-001 | 0 | 7 | 0 | 7 |
| PLY-002 | 0 | 7 | 0 | 7 |
| PLY-003 | 0 | 3 | 4 | 7 |
| PLY-004 | 6 | 1 | 0 | 7 |
| ONL-001 | 0 | 5 | 2 | 7 |
| ONL-002 | 2 | 6 | 0 | 8 |
| ONL-003 | 4 | 4 | 0 | 8 |
| ONL-004 | 0 | 7 | 0 | 7 |
| SAV-003 | 0 | 7 | 0 | 7 |
| SAV-001 | 0 | 7 | 0 | 7 |
| SAV-002 | 0 | 7 | 0 | 7 |
| SAV-004 | 1 | 7 | 0 | 8 |
| SAV-005 | 1 | 7 | 0 | 8 |
| SAV-006 | 0 | 6 | 1 | 7 |
| SAV-007 | 1 | 6 | 0 | 7 |
| SAV-008 | 0 | 8 | 0 | 8 |
| ACC-001 | 1 | 7 | 0 | 8 |
| ACC-002 | 0 | 6 | 2 | 8 |
| ACC-003 | 0 | 6 | 1 | 7 |
| ACC-004 | 0 | 9 | 0 | 9 |
| ACC-006 | 0 | 8 | 0 | 8 |
| TEC-001 | 0 | 7 | 0 | 7 |
| SAV-009 | 0 | 7 | 0 | 7 |
| ACC-005 | 0 | 2 | 5 | 7 |
| **Total** | **16** | **157** | **15** | **188** |

Structural validation also requires 188 unique acceptance-criterion IDs, 188
unique planned TestIds, zero `UserStoryId`/`FeatureId` mismatches, and only the
three allowed status values.
