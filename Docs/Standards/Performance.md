# Performance — mobile Unity- en PostgreSQL-standaard voor Soul Casters

## 1. Doel

Soul Casters is mobile-first, landscape en wordt ontwikkeld met
Unity 6000.4.8f1. Deze standaard beschrijft hoe performance wordt begroot,
gemeten, verbeterd en tegen regressie beschermd.

De kernregel is:

> Optimaliseer een vastgesteld probleem met meetbaar bewijs.

Een optimalisatie die complexiteit toevoegt zonder gemeten voordeel wordt niet
doorgevoerd.

## 2. Geen verzonnen budgetten

Codex stelt niet zelfstandig een target-FPS, framebudget, geheugengrens,
downloadlimiet, laadtijd, querylatency of minimumdevice vast.

Wanneer een benodigd budget ontbreekt:

1. meet de huidige baseline;
2. leg device, build en scenario vast;
3. rapporteer de meetwaarden;
4. vraag de projecteigenaar om het doel en ondersteunde deviceprofiel te
   besluiten;
5. voeg pas daarna een harde quality gate toe.

Gebruik per releaseprofiel een goedgekeurd budgetregister:

| Budgetveld | Voorbeeld van bewijs, geen standaardwaarde |
| --- | --- |
| Doelplatform | Android of iOS |
| Deviceklasse | Expliciet model, chipset, RAM en OS |
| Renderdoel | Besloten FPS en afgeleide frametijd |
| CPU main thread | Gemeten frame- of scenarioresultaat |
| GPU | Gemeten frame- of scenarioresultaat |
| GC Alloc | Bytes per frame en allocatiebron |
| Total/managed memory | Baseline, piek en waarde na unload |
| Startup | Cold en warm start |
| Scene-/gebiedload | Begin- en eindmarker |
| Download/payload | Grootte per use-case |
| API-latency | Percentielen per endpoint en omgeving |
| Databasequery | Plan, executietijd, buffers en datavolume |
| Buildgrootte | Platform en deliveryvorm |
| Eigenaar | Persoon of team dat het budget besluit |
| Datum/versie | Geldigheidsmoment |

Als het besloten renderdoel `F` frames per seconde is, is de theoretische
frametijd:

$$
\text{framebudget in ms} = \frac{1000}{F}
$$

Reserveer binnen dat budget ook ruimte voor OS-, driver- en runtimevariatie;
Codex kiest die marge niet zonder projectbesluit.

## 3. Meetdiscipline

### 3.1 Representatieve omgeving

Profileer gewijzigde hot paths:

- in een Development Build;
- op minimaal één representatief fysiek doelapparaat;
- met dezelfde quality- en buildconfiguratie als het bedoelde profiel;
- met representatieve Souls, teams, UI-lijsten, wereldcontent en data;
- na een vastgelegde warm-up;
- over een reproduceerbaar scenario;
- zonder de meting te vervormen met overmatige logging.

De Unity Editor is nuttig voor diagnose, maar geen bewijs voor mobiele
performance.

Profileer bij releases en platform-, rendering-, IL2CPP-, engine- of
packagegevoelige wijzigingen zowel Android als iOS.

### 3.2 Te registreren context

Iedere performancecapture vermeldt:

- commit of build-ID;
- Unity-versie;
- platform en buildprofiel;
- scripting backend;
- development-/profilinginstellingen;
- apparaatmodel, chipset, RAM en OS;
- schermresolutie en actieve quality-instellingen;
- thermische toestand voor zover beschikbaar;
- netwerkconditie en backendomgeving wanneer relevant;
- scenario, beginmarker, eindmarker en duur;
- aantal herhalingen;
- CPU, GPU, GC Alloc en geheugen;
- afwijkingen ten opzichte van baseline.

Vergelijk alleen metingen die voldoende vergelijkbaar zijn.

### 3.3 Baseline en regressie

Voor iedere geraakte hot path:

1. maak een baseline vóór de wijziging;
2. voer één representatief scenario meerdere keren uit;
3. bewaar ruwe capture en samenvatting;
4. implementeer de kleinste gerichte verbetering;
5. meet hetzelfde scenario opnieuw;
6. vergelijk centrale waarde, pieken en spreiding;
7. controleer visuele en functionele regressie;
8. leg de trade-off vast.

Een eenmalige beste run is geen betrouwbaar bewijs. Rapporteer meerdere runs en
waar passend mediaan en relevante percentielen. Gebruik pas een statistische
grens nadat de meetmethode en het budget zijn goedgekeurd.

## 4. Bekende hot paths

Onderzoek in Soul Casters in ieder geval:

- `Update`, `FixedUpdate` en `LateUpdate`;
- turn-based combatberekeningen;
- Momentum-events en statusupdates;
- effect-, damage- en skillresolutie;
- physicsqueries;
- animatiecallbacks;
- virtuele joystick en touchinput;
- UI-lijstbinding voor Souls, inventory, Soul Book, shop en Arena;
- world- en scene-streaming;
- dungeoncontent;
- save-, cache- en syncserialisatie;
- Supabase-requests en DTO-mapping;
- scene load/unload;
- VFX, projectielen en damage numbers;
- audio-instantiatie;
- lokalisatie en dynamische tekst.

De lijst bepaalt onderzoeksprioriteit, geen vooraf aangenomen bottleneck.

## 5. CPU en main thread

### 5.1 Framecallbacks

- Voeg alleen een framecallback toe voor state die werkelijk ieder frame moet
  veranderen.
- Verplaats sporadische wijzigingen naar gerichte typed events.
- Houd `FixedUpdate` uitsluitend voor physics.
- Houd `LateUpdate` uitsluitend voor aantoonbaar post-updatewerk.
- Voer geen netwerk, database, disk of synchrone assetload uit in een
  framecallback.
- Gebruik geen runtime `Find*`-search als dependencymechanisme.
- Cache stabiele component-, UI- en hashreferences buiten hot paths.
- Log niet ieder frame.
- Beperk per-frame iteratie tot de werkelijk actieve verzameling.

Een custom update manager of aangepaste Player Loop wordt alleen overwogen als
de profiler een betekenisvolle callbackoverhead aantoont en een
architectuurreview de extra lifecyclecomplexiteit goedkeurt.

### 5.2 Combat

Turn-based combat is meestal eventgedreven. Daarom:

- bereken acties bij command- of turnresolutie, niet continu in `Update`;
- houd combatregels pure C# waar mogelijk;
- gebruik compacte, duidelijk owned snapshots voor UI;
- herbereken afgeleide waarden alleen wanneer hun input wijzigt;
- vermijd herhaald doorlopen van alle combatants voor één Soul-event;
- maak multi-hit-, crit- en Momentumresolutie deterministisch testbaar;
- cache alleen als invalidatie expliciet en aantoonbaar correct is;
- meet grote effectketens en teams met representatieve skillsets.

Introduceer Jobs of Burst alleen wanneer profiling aantoont dat pure
combatberekening werkelijk CPU-bepalend is en de datavorm geschikt is.

### 5.3 Physics en beweging

- Gebruik passende layermasks.
- Beperk queryfrequentie en queryafstand.
- Vermijd brede physicsqueries wanneer een gerichte collider of event volstaat.
- Gebruik allocatiearme queryvarianten waar de actuele Unity API dat veilig
  ondersteunt.
- Stem physics timestep en collision-instellingen af op het besloten
  kwaliteitsdoel; wijzig ze niet zonder projectbrede meting.
- Meet beweging met virtuele joystick op device.
- De vaste camera is geen reden om camera- of cullingkosten niet te meten.

## 6. Managed allocations en garbage collection

Streef in een stabiele gameplayloop naar `0 B GC Alloc` per frame of zo dicht
mogelijk daarbij. Een afwijking is alleen toegestaan wanneer:

- de bron is gemeten;
- de frequentie en impact begrensd zijn;
- het onderhoudsvoordeel aantoonbaar zwaarder weegt;
- de reden is vastgelegd.

Onderzoek in gemeten hot paths:

- LINQ;
- closures en lambdacaptures;
- boxing;
- reflection;
- stringconcatenatie en interpolatie;
- tijdelijke arrays, lists en dictionaries;
- enumerators;
- herhaald formatteren van UI-tekst;
- logging;
- JSON-serialisatie.

Praktische regels:

- hergebruik collections alleen met duidelijke ownership en reset;
- kies vooraf passende capaciteit als die uit bevestigde data bekend is;
- gebruik `StringBuilder` alleen waar meting herhaalde stringopbouw als
  probleem aanwijst;
- cache Animator- en shaderproperty-IDs;
- maak geen globale cache zonder lifetime- en invalidatieregel;
- verminder allocaties niet door onveilige objectreuse of gedeelde mutable
  state.

## 7. Object pooling

Gebruik pooling voor aantoonbaar vaak aangemaakte tijdelijke objecten, zoals:

- VFX;
- projectielen;
- damage numbers;
- herhaalde tijdelijke UI-items.

Een pool:

- heeft één eigenaar;
- heeft een begrensde groeistrategie;
- maakt zichtbaar wat bij uitputting gebeurt;
- reset bij release alle gewijzigde state;
- verwijdert event subscriptions;
- stopt coroutines, async werk, audio en particles;
- herstelt transform, layer en visibility;
- voorkomt dubbele release;
- ruimt op bij scene- of owner-unload.

Pool niet automatisch ieder object. Langlevende of zelden gemaakte objecten
kunnen zonder pool eenvoudiger en goedkoper zijn.

## 8. Rendering

Het renderpipeline- en qualitybeleid wordt niet in dit document verzonnen.
Meet de werkelijk gekozen pipeline.

Onderzoek waar relevant:

- CPU render thread en GPU frame time;
- draw calls, batches en SetPass calls;
- overdraw, vooral bij transparante mobile UI en VFX;
- shadercomplexiteit en variants;
- licht- en schaduwkosten;
- texturebandbreedte;
- particles;
- post-processing;
- camera stacking indien gebruikt;
- statische en dynamische batching;
- instancing;
- culling;
- UI-canvas rebuilds.

Regels:

- gebruik platform overrides voor textures, meshes en audio op basis van
  kwaliteit en meetresultaat;
- wijzig globale render- of qualitysettings alleen als afzonderlijke,
  goedgekeurde wijziging;
- beperk transparante lagen en schermvullende effecten op mobile;
- verwijder ongebruikte shader variants alleen via een getest proces;
- controleer visuele regressie op beide platformen;
- voeg geen renderfeature toe zonder apparaatmeting.

## 9. UI-performance

Mobile UI kan CPU-, GPU- en allocatiekosten veroorzaken.

- Splits canvassen op wijzigingsfrequentie wanneer profiling rebuildkosten
  aantoont.
- Laat een klein dynamisch element niet onnodig een volledige statische UI
  rebuilden.
- Virtualiseer of pageer lange Soul-, inventory-, shop- en Arena-lijsten.
- Hergebruik cellen alleen met volledige state- en subscriptionreset.
- Cache component- en queryreferences.
- Update tekst en visuals alleen bij statewijziging.
- Gebruik stabiele localization references; laad niet herhaald dezelfde table
  per item.
- Vermijd per-frame layoutrebuilds.
- Meet touchrespons, scrollen en schermovergangen op device.
- Test verschillende ondersteunde resoluties en safe areas.

Shop-UI mag nooit een snellere lokale schijnuitkomst tonen als vervanging van
server- of aankoopvalidatie. Responsiviteit en autoriteit blijven afzonderlijke
eisen.

## 10. Assets en geheugen

### 10.1 Ownership en lifetime

Ieder dynamisch geladen asset heeft:

- één eigenaar;
- een bekende laadreden;
- een lifetime;
- een expliciet release- of unloadmoment;
- een strategie voor scene-overgang en cancellation.

Gebruik serialized references voor vaste, altijd aanwezige dependencies.
Gebruik Addressables alleen wanneer laadtijd, delivery, lifecycle,
remote-updatebeleid of geheugengebruik dit rechtvaardigt en het package is
goedgekeurd.

Een Addressables-handle:

- wordt niet fire-and-forget geladen;
- heeft exact één eigenaar;
- wordt exact eenmaal gereleased of unloaded;
- blijft geldig zolang consumers het asset gebruiken;
- wordt geannuleerd of genegeerd wanneer de owner verdwijnt.

Neem hetzelfde asset niet zowel rechtstreeks als via Addressables in de
Player-build op.

### 10.2 Memory Profiler

Gebruik de Unity Memory Profiler wanneer het package is goedgekeurd en gepind.
Anders gebruikt de meting de beschikbare ingebouwde profilerdata en wordt het
ontbrekende package als beperking gemeld.

Vergelijk snapshots:

- vóór laden;
- na volledig laden;
- na intensief gebruik;
- na scene unload en expliciete release;
- na een herhaalde cyclus.

Zoek:

- retained Unity Objects;
- textures en audio boven verwachting;
- dubbele assets;
- managed collections die blijven groeien;
- event- of static references die sceneobjecten vasthouden;
- Addressables-handles die niet zijn vrijgegeven;
- pools zonder grens;
- caches zonder eviction.

Forceer geen garbage collection als structurele oplossing voor een leak.

## 11. Scenes en lineaire open wereld

Voor authored gebieden:

- splits alleen in additieve scenes wanneer streaming, samenwerking of
  onderhoud aantoonbaar verbetert;
- gebruik een versieerbaar `AreaSceneSet`-manifest;
- leg load-/unloadvolgorde en handle ownership vast;
- voorkom dubbele Bootstrap, EventSystem, inputroot en audioroot;
- prefetch alleen wat de volgende bevestigde stap waarschijnlijk nodig heeft;
- release content van verlaten gebieden zodra geen geldige owner resteert;
- meet overgang, piekgeheugen en hitches op device;
- profileer zowel eerste load als terugkeer naar eerder geladen gebied;
- voorkom synchrone loads tijdens zichtbare gameplay.

De eerste releaseomvang en gebiedsindeling komen uit het GDD; Codex maakt daar
geen performancegedreven contentscope van zonder besluit.

## 12. Audio, animatie en VFX

- Meet AudioSource-, clip- en mixerbelasting op device.
- Kies compressed/decompressed/streaming per asset op basis van duur,
  gebruiksfrequentie, memory en CPU.
- Start niet onbeperkt gelijke sounds tegelijk; een limiet vereist een
  bevestigd ontwerp- of audiobesluit.
- Cache Animator-parameterhashes.
- Houd animation events klein; laat ze geen zware use-case uitvoeren.
- Stop particles en audio bij poolrelease.
- Meet overdraw en piekallocaties van VFX.
- Verlaag visuele kwaliteit niet zonder vergelijking en goedkeuring.

## 13. Async, I/O en save/sync

- Netwerk, disk, save en assetloading blokkeren de main thread niet.
- Gebruik cancellation voor scene- en lifecyclegebonden werk.
- Gebruik een timeoutstrategie voor iedere netwerkoperatie.
- Retry met begrensde backoff, nooit iedere frame.
- Serialiseer niet iedere statewijziging onmiddellijk als dat batching veilig
  kan verbeteren; waardevolle mutaties blijven wel direct via de juiste
  serverflow gaan.
- Upload nooit een volledig Easy Save-bestand als officiële progressie.
- Houd cachepayloads versieerbaar en beperkt tot benodigde velden.
- Profileer serialisatie en compressie afzonderlijk; comprimeer niet
  automatisch kleine payloads.
- Verplaats CPU-zwaar pure verwerking alleen van de main thread als Unity-
  objecten niet worden benaderd en de overhead gemeten gunstig is.
- Een late async response mag geen vernietigd Unity-object benaderen.

## 14. Netwerk en Supabase-client

### 14.1 Requests

- Vermijd N+1-requests.
- Vraag alleen benodigde velden op.
- Pageer begrensde lijsten.
- Gebruik een stabiele sortering.
- Batch of gebruik een gerichte RPC/read model wanneer één use-case anders
  veel roundtrips nodig heeft.
- Verstuur commands en intenties, geen door de client berekend waardevol
  eindtotaal.
- Hergebruik dezelfde idempotency key bij een retry.
- Cache alleen volgens SaveAuthority; lokale cache is geen security boundary.
- Meet payloadgrootte, mappingtijd, latency en retrygedrag.

### 14.2 Responsiviteit

Gebruik afzonderlijke UI-status voor:

- cached/stale;
- loading;
- synced;
- offline;
- retrying;
- rejected;
- conflict.

Een snelle stale cache kan startup verbeteren, maar wordt zichtbaar vervangen
door Supabase voor authoritative state. Een timeout wist cache en pending
operations niet.

Prefetch alleen wanneer:

- de use-case waarschijnlijk volgt;
- cancellation en ownership duidelijk zijn;
- datagebruik acceptabel is;
- geen waardevolle mutatie vooraf wordt uitgevoerd.

## 15. PostgreSQL-queryperformance

### 15.1 Queryregels

- `SELECT *` is verboden.
- Selecteer alleen benodigde kolommen.
- Filter en pageer vroeg.
- Gebruik stabiele sortering en een geschikte paginationstrategie.
- Voorkom N+1-querypatronen in Edge Functions en databasefuncties.
- Gebruik set-based SQL waar dit duidelijk en correct is.
- Houd transacties kort.
- Doe geen externe netwerkcall terwijl een database-transactie of lock open
  blijft.
- Gebruik server- of databasetijd voor authoritative timers.

### 15.2 Indexen

Overweeg indexes voor:

- primary en unique constraints;
- foreign-key lookup;
- joincondities;
- veelgebruikte filters;
- sortering/paginering;
- kolommen die in RLS-policies worden gebruikt;
- idempotency en providertransactie-IDs.

Een foreign key maakt niet automatisch in ieder geval de gewenste index op de
refererende kolom. Controleer het querypatroon expliciet.

Voeg geen index toe op basis van intuïtie alleen. Iedere index:

- heeft een concreet query-, constraint- of policygebruik;
- wordt met representatieve data gemeten;
- wordt beoordeeld op write-, storage- en maintenancekosten;
- wordt meegenomen in migration- en lockanalyse.

### 15.3 Queryplannen

Beoordeel kritieke queries in een veilige niet-productieomgeving met:

```sql
EXPLAIN (ANALYZE, BUFFERS)
```

Leg vast:

- representatief datavolume;
- parameters;
- gekozen plan;
- estimated versus actual rows;
- loops;
- scan- en joinsoorten;
- sortering;
- execution time;
- buffer reads/hits;
- resultaat vóór en na wijziging.

`ANALYZE` voert de query uit. Gebruik het niet onvoorbereid op een waardevolle
mutatie of productiedata.

### 15.4 RLS

RLS is verplicht voor exposed tabellen en wordt niet voor snelheid uitgezet.

Voor performance:

- indexeer ownership- en policyfilterkolommen wanneer het querypatroon dit
  vereist;
- houd policyexpressies begrijpelijk en meetbaar;
- test als echte `anon`- en `authenticated`-rol;
- controleer dat views `security_invoker = true` gebruiken;
- vergelijk plannen met representatieve claims en datavolumes;
- verplaats server-only data naar een niet-exposed schema in plaats van RLS te
  omzeilen.

Security gaat vóór een kleine snelheidswinst. Een wijziging van RLS of grants
vereist securitytests en de vereiste toestemming.

## 16. Database-migrations en beschikbaarheid

Performance omvat ook lock- en deployimpact.

- Controleer het lockniveau van `ALTER TABLE`, constraints en indexbuilds.
- Stel bij risicovolle migrations passende `lock_timeout` en
  `statement_timeout` in.
- Gebruik `CREATE INDEX CONCURRENTLY` voor grote actieve tabellen wanneer
  blocking writes onaanvaardbaar is.
- Voer `CREATE INDEX CONCURRENTLY` niet in een transaction block uit.
- Backfill grote datasets begrensd en meetbaar.
- Gebruik expand–migrate–contract voor mobiele backwards compatibility.
- Deploy migrations geserialiseerd; geen gelijktijdige `db push`.
- Test met representatieve data in staging.
- Gebruik een gereviewde forward-fix na een productiefout.

Concrete timeouts en batchgroottes worden per migration besloten op basis van
data en locks; Codex verzint ze niet.

## 17. Logging en observability

- Log geen per-frame informatie.
- Gebruik levels en doelgerichte events.
- Log bij een performanceprobleem scenario-, duur- en correlationcontext.
- Log nooit tokens, receipts, secrets of persoonsgegevens.
- Houd development profiling instrumentation buiten releasehot paths of maak
  de overhead aantoonbaar verwaarloosbaar.
- Gebruik profiler markers voor first-party hot paths wanneer zij de diagnose
  verbeteren.
- Houd markernamen stabiel en domeinspecifiek.
- Meet telemetrykosten, payload en sampling.
- Voeg geen analytics- of monitoringprovider toe zonder goedkeuring.

## 18. Optimalisatievolgorde

Gebruik deze volgorde:

1. bevestig het functionele gedrag;
2. reproduceer het probleem;
3. meet CPU, GPU, allocatie, memory, I/O of queryplan;
4. bepaal de dominante kostenbron;
5. kies de kleinste oplossing;
6. voeg waar mogelijk een regressiemeting toe;
7. meet opnieuw op hetzelfde device en scenario;
8. controleer kwaliteit, security en onderhoudbaarheid;
9. documenteer resultaat en resterend risico.

Voorbeelden van voorkeur:

- verwijder onnodig werk vóór micro-optimalisatie;
- beperk datavolume vóór complexe caching;
- verbeter query en index vóór extra clientroundtrips;
- los ownership op vóór agressief poolen;
- laad minder vóór het toevoegen van een complex streamingframework.

## 19. Technologieën die bewijs vereisen

Voeg deze niet preventief toe:

- Jobs;
- Burst;
- ECS;
- custom Player Loop;
- globale update manager;
- custom objectpoolframework;
- eigen binary serializer;
- extra cachelaag;
- nieuwe networkinglaag;
- nieuwe Addressables-architectuur;
- database-denormalisatie;
- materialized views;
- nieuwe monitoringprovider.

Voor ieder voorstel zijn nodig:

- profiler- of querybewijs;
- verwacht voordeel;
- implementatie- en onderhoudskosten;
- impact op debugging en tests;
- fallback;
- architectuurreview;
- package- of frameworktoestemming waar van toepassing.

## 20. Veelvoorkomende verboden shortcuts

- Een gameplayregel vereenvoudigen om een budget te halen zonder
  productbesluit.
- RLS, autorisatie of servervalidatie uitschakelen voor lagere latency.
- Authoritative data alleen lokaal cachen.
- Een synchrone netwerk- of diskcall in een framecallback.
- Iedere frame `GetComponent`, UI-query of globale objectsearch uitvoeren.
- Onbegrensde pools of caches.
- Een memory leak maskeren met geforceerde garbage collection.
- Een globale mutable cache als optimalisatie.
- `SELECT *`.
- Een index toevoegen zonder query- of constraintreden.
- `EXPLAIN ANALYZE` onvoorbereid op een muterende productiequery.
- Een target alleen in de Editor valideren.
- Een profilerarme “snellere” implementatie accepteren zonder voor/na-meting.

## 21. Performancechecklist per wijziging

### Vooraf

- [ ] Is dit een bekende hot path of raakt de wijziging er één?
- [ ] Bestaat een goedgekeurd budget en deviceprofiel?
- [ ] Zo niet: is baseline gemeten en het ontbrekende besluit gemeld?
- [ ] Is een reproduceerbaar scenario vastgelegd?
- [ ] Zijn functionele acceptatiecriteria duidelijk?

### Unity

- [ ] Geen onnodig per-frame werk toegevoegd.
- [ ] Geen betekenisvolle GC-allocatie in een stabiele hot path toegevoegd.
- [ ] Geen blocking netwerk-, disk- of assetload toegevoegd.
- [ ] Assetownership en release zijn duidelijk.
- [ ] Pooling reset volledige state, indien pooling wordt gebruikt.
- [ ] UI en rendering zijn op device gecontroleerd indien geraakt.
- [ ] Memory vóór en na unload is gecontroleerd indien assets/scenes zijn
  geraakt.

### Netwerk en database

- [ ] Alleen benodigde velden en rijen worden opgehaald.
- [ ] Geen N+1-requests of queries.
- [ ] Pagination en sortering zijn stabiel.
- [ ] Kritieke query is met representatieve data geprofiled.
- [ ] Index heeft een aantoonbare reden.
- [ ] RLS en serverauthority blijven intact.
- [ ] Migrationlock en backwards compatibility zijn beoordeeld.

### Bewijs

- [ ] Voor- en nameting gebruiken hetzelfde scenario.
- [ ] Device, build, configuratie en data zijn vastgelegd.
- [ ] CPU, GPU, GC Alloc en memory zijn gerapporteerd waar relevant.
- [ ] Queryplan en buffers zijn gerapporteerd waar relevant.
- [ ] Functionele tests slagen.
- [ ] Trade-offs en resterende risico's zijn vastgelegd.

## 22. Performance Definition of Done

Een performancegevoelige wijziging is pas klaar wanneer:

- het functionele gedrag ongewijzigd of expliciet goedgekeurd gewijzigd is;
- de relevante user story en acceptatiecriteria slagen;
- de bottleneck met meetgegevens is aangetoond;
- een representatief device en scenario zijn gebruikt;
- voor- en nameting vergelijkbaar zijn;
- de wijziging het vastgestelde budget haalt of de afwijking expliciet is
  geaccepteerd;
- geen security-, RLS-, save-authority- of dataconsistentiegrens is verzwakt;
- geen onnodige architectuur- of frameworkcomplexiteit is toegevoegd;
- relevante Android- en iOS-controles zijn uitgevoerd;
- captures, resultaten en resterende risico's zijn vastgelegd.
