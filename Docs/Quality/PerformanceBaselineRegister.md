# Wave-0 performance- en deviceregister

Gekoppeld aan TEC-002, TEC-007 en de algemene niet-functionele vereisten. Wave
0 registreert alleen baselines; er worden geen onbevestigde releasebudgetten
verzonnen.

## Nog te besluiten vóór Wave 1

| Besluit | Status | Eigenaar | Gevolg zolang open |
| --- | --- | --- | --- |
| Android minimumdevice(s), chipset, RAM en OS | Blocked — projecteigenaar/devicebeschikbaarheid | Projecteigenaar | Geen representatieve fysieke Android-performancegate |
| iOS minimumdevice(s), chipset, RAM en OS | Blocked — projecteigenaar/devicebeschikbaarheid | Projecteigenaar | Geen representatieve fysieke iOS-performancegate |
| Doelframerate en qualityprofielen | Deferred naar Wave 1 | Projecteigenaar | Alleen metingen, geen harde FPS-pass/fail |
| Managed/total memorybudget | Deferred naar Wave 1 | Projecteigenaar | Alleen baseline/piek/unloadrapportage |
| Cold/warm startupbudget | Deferred naar Wave 1 | Projecteigenaar | Alleen meetwaarden rapporteren |
| API- en sync-latencybudgetten | Deferred tot stagingdata beschikbaar is | Projecteigenaar/backend | Geen harde latencygate |

## Wave-0 scenario's

| Scenario | Platform/build | Meetvelden | Resultaat |
| --- | --- | --- | --- |
| Bootstrap cold start naar bruikbare guest/offlinestatus | Android Development, ARM64 IL2CPP | duur, main-thread CPU, GC Alloc, managed/total memory | Nog te meten op fysiek doelapparaat |
| Bootstrap warm start met geldige cache | Android Development, ARM64 IL2CPP | duur, cache-deserialisatie, GC Alloc, memory | Nog te meten op fysiek doelapparaat |
| Open/sluit account- en syncpanel herhaald | Android/iOS Development | frametime, canvas rebuild, GC Alloc, retained objects | Nog te meten |
| Lege syncroundtrip en timeout/retry | Staging | payloadbytes, latency, retries, UI-responsiviteit | Geblokkeerd tot stagingconfiguratie |
| Scene unload / Play Mode start-stop-herhaling | Editor en Player | exceptions, retained objects, active tasks | Wordt geautomatiseerd waar mogelijk; devicebewijs blijft nodig |

Iedere ingevulde meting noemt commit/build, Unity-versie, device/OS, resolutie,
buildprofiel, warm-up, aantal runs en ruwe capturelocatie.

