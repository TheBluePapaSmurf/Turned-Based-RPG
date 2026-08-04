# Testing — verificatiestandaard voor Soul Casters

## 1. Doel

Deze standaard beschrijft hoe Soul Casters bewijst dat een feature voldoet aan
haar user story, acceptatiecriteria, beveiligingsregels en technische
kwaliteitsgrenzen.

Tests zijn geen losse eindcontrole. Zij vormen een traceerbare keten:

```text
GDD-feature -> user story -> acceptatiecriterium -> test -> bewijs
```

`AGENTS.md`, het GDD en goedgekeurde ADR's blijven leidend. Dit document
verzint geen ontbrekend productgedrag of ontbrekende productwaarden.

## 2. Terminologie en beslisgrenzen

- Gebruik **Soul**, niet *Monster*.
- Testnamen, fixtures en testdata gebruiken officiële domeintermen.
- Codex maakt geen test “waar” door zelf een onbesliste regel, waarde,
  productterm of foutmelding te kiezen.
- Wanneer een acceptatiecriterium dubbelzinnig of niet meetbaar is, stop het
  betreffende testdeel en vraag om verduidelijking.
- Een test mag een technisch contract vastleggen, maar creëert geen nieuw
  gameplay-, economy-, account- of PvP-besluit.

Voorbeelden van ontbrekende informatie die eerst een besluit vereist:

- een niet-vastgesteld limiet;
- een niet-vastgestelde fouttekst;
- een niet-vastgesteld raritygedrag;
- een niet-vastgestelde fallback bij een conflict;
- een niet-vastgestelde mobiele performancebudget.

## 3. Acceptatiecriteria traceerbaar maken

### 3.1 Verplicht traceerbaarheidsregister

Iedere feature houdt een traceerbaarheidsrecord bij in het relevante testplan.
Gebruik bestaande feature- en criterium-ID's. Wanneer het GDD nog geen stabiel
ID heeft, laat de projecteigenaar dat eerst vaststellen.

| Veld | Inhoud |
| --- | --- |
| `FeatureId` | Stabiele GDD-feature-ID |
| `UserStoryId` | Stabiele user-story-ID |
| `AcceptanceCriterionId` | Eén concreet criterium |
| `Risk` | Gameplay, economy, security, data, platform of UX |
| `VerificationType` | Automated, manual of mixed |
| `TestId` | Unieke, doorzoekbare testreferentie |
| `TestLayer` | Edit, Play, Player, Database, Function, Integration of Manual |
| `Environment` | Local, staging of deviceprofiel |
| `Evidence` | Testresultaat, rapport, screenshot of profilerbestand |
| `Status` | Not covered, failing, passing of blocked |
| `Notes` | Alleen relevante uitzonderingen of risico's |

Het GDD bevat per feature precies één user story, maar geeft die stories geen
afzonderlijk ID. Totdat het GDD expliciete story-ID's introduceert, is
`UserStoryId` daarom gelijk aan `FeatureId` (bijvoorbeeld `SAV-003`). Dit
verzint geen tweede identifier en verandert inhoud of prioriteit niet.

Een criterium kan meerdere tests nodig hebben. Iedere test wijst terug naar
minimaal één criterium of naar een expliciet technisch kwaliteitsrisico.

### 3.2 Een goed acceptatiecriterium

Een criterium is testbaar wanneer het:

- een duidelijke beginsituatie heeft;
- één actie of gebeurtenis beschrijft;
- een waarneembaar resultaat noemt;
- relevante fout- en grenssituaties bevat;
- geen subjectieve term als “snel”, “goed” of “intuïtief” zonder maatstaf
  gebruikt.

Vertaal een criterium bij voorkeur naar Given–When–Then:

```text
Given: bevestigde beginsituatie
When: één actie of gebeurtenis
Then: waarneembare state, output of fout
```

Vul geen ontbrekend getal of gedrag in tijdens deze vertaling.

### 3.3 Dekking is meer dan één happy path

Controleer per criterium waar relevant:

- happy path;
- onder- en bovengrens;
- ongeldige input;
- ontbrekende dependency;
- cancellation en timeout;
- retry en idempotency;
- offline of verbroken verbinding;
- unauthorized en forbidden;
- state van een andere gebruiker;
- duplicate request;
- corrupte cache;
- scene unload of object lifecycle;
- Android-, iOS- of IL2CPP-afwijking.

## 4. Testlagen en verantwoordelijkheden

| Testlaag | Primair doel | Draait tegen |
| --- | --- | --- |
| Pure unit/Edit Mode | Domaininvarianten, value objects, use-cases, mapping | In-memory dependencies |
| Unity Edit Mode | Editorlogica, importers, assetvalidatie, serializationtools | Unity Editor |
| Unity Play Mode | MonoBehaviour-lifecycle, scenes, UI, input, physics, frames | Editor of Player |
| Target Player | Platform-, IL2CPP-, device- en buildgedrag | Android/iOS-build |
| Database | Schema, constraints, grants, RLS, triggers en databasefuncties | Schone lokale Supabase |
| Edge Function | Auth, autorisatie, validatie, idempotency en providerfouten | Lokale/staging function stack |
| Adapterintegratie | Mapping en contract met Supabase/Easy Save/vendor | Gecontroleerde echte of lokale provider |
| End-to-end | Enkele kritieke gebruikersflows over lagen | Staging en testaccount |
| Performance | Frame-, memory-, allocatie- en querygedrag | Representatief apparaat/data |
| Manual | Alleen gedrag dat niet stabiel te automatiseren is | Vastgelegde omgeving |

Automatiseer op de laagste zinvolle laag. Een Play Mode-test vervangt geen
snelle pure test wanneer dezelfde regel zonder scene kan worden bewezen.

## 5. Unity-teststructuur

Gebruik minimaal:

```text
Assets/_SoulCasters/Tests/
├── EditMode/
└── PlayMode/
```

Voor grote modules mogen tests naast hun module staan, zolang de asmdefgrenzen
duidelijk blijven.

Regels:

- Edit Mode en Play Mode hebben afzonderlijke testasmdefs.
- Edit Mode-testasmdefs zijn Editor-only.
- Play Mode-testasmdefs noemen expliciet de bedoelde Player-platforms.
- Beide zijn echte testassemblies met de juiste Unity Test Framework-
  references.
- Productieassemblies refereren testassemblies nooit.
- Testcode komt niet in een releasebuild.
- Domain- en Application-tests vereisen geen echte Unity-scene, Supabase of
  Easy Save-installatie.
- Third-party SDK's worden via de eigen adaptergrens vervangen of gecontroleerd
  geïntegreerd getest.

## 6. Edit Mode-tests

### 6.1 Pure Domain-tests

Test:

- entities en value objects;
- invarianten;
- stateovergangen;
- skills en combatregels;
- team- en equipregels;
- Momentumregels;
- progressionregels;
- grenswaarden en ongeldige input;
- deterministische berekeningen.

Een Domain-test:

- maakt geen Unity-object;
- gebruikt geen wall clock;
- gebruikt geen netwerk, disk of database;
- injecteert een randombron wanneer randomness onderdeel is van het contract;
- verifieert publiek waarneembaar gedrag, niet private fields.

Illustratief patroon:

```csharp
[Test]
public void Add_WhenMaximumIsReached_ReportsCompletion()
{
    MomentumRules rules = MomentumRulesFixture.ConfirmedRules();
    Momentum momentum = new(rules);

    bool reachedMaximum = momentum.Add(
        rules.AmountNeededToReachMaximum);

    Assert.That(reachedMaximum, Is.True);
    Assert.That(momentum.Percentage, Is.EqualTo(rules.MaximumPercentage));
}
```

De fixture haalt waarden uit bevestigde testconfiguratie. Het voorbeeld
introduceert geen nieuwe Momentumpercentages.

### 6.2 Application-tests

Test use-cases met fakes of handgeschreven test doubles voor:

- repositories;
- gateways;
- `IClock`;
- `IRandomSource`;
- sessionstate;
- save authority;
- connectivity;
- pending-operation store.

Controleer:

- welke dependency wordt aangeroepen;
- met welk doelgericht contract;
- welke state wordt opgeslagen;
- welke fout of result naar de caller gaat;
- dat een afgewezen stap geen gedeeltelijke side effect uitvoert;
- cancellation wordt doorgegeven.

Mock geen interne implementatiedetails. Gebruik een fake wanneer state en
interactie daarmee leesbaarder worden.

### 6.3 Mapping- en serializationtests

Infrastructure-mappers krijgen tests voor:

- DTO naar domeinmodel;
- domeincommand naar transportcontract;
- onbekende enum- of contractwaarde;
- ontbrekend verplicht veld;
- versioned cache envelope;
- backwards-compatible save-/cachemigratie;
- corrupte of gedeeltelijke data;
- UTC en numerieke grenzen.

DTO-tests bewijzen niet dat RLS of servervalidatie werkt; daarvoor zijn aparte
database- en functietests verplicht.

### 6.4 Editor-tests

Gebruik Unity Edit Mode voor:

- custom inspectors en authoringvalidators;
- tile-world tooling;
- migratietools;
- prefab- en ScriptableObjectvalidatie;
- buildprofielvalidatie;
- assetdependency- en Missing Script-scans;
- Addressables-configuratie wanneer die feature wordt gebruikt.

Een Editor-migratietool krijgt minimaal:

- dry-run test;
- geldig inputscenario;
- niet-gemapte data;
- herhaalbaarheid of expliciete idempotency;
- fout zonder gedeeltelijke overschrijving;
- verificatie dat generated output gescheiden blijft.

## 7. Play Mode-tests

Gebruik Play Mode wanneer gedrag afhankelijk is van:

- `Awake`, `Start`, `OnEnable`, `OnDisable` of `OnDestroy`;
- frames, coroutines of Unity `Awaitable`;
- physics;
- animatiecallbacks;
- scene load/unload;
- Input System;
- virtuele joystick;
- UI-presentatie;
- prefabinstantiatie;
- UnityEvents;
- lifecycle-cancellation.

Controleer waar relevant:

- event subscriptions worden niet dubbel;
- subscriptions verdwijnen bij disable/unload;
- sceneherladen laat geen globale state achter;
- de Bootstrap-scene initialiseert één composition root;
- ontbrekende serialized references falen vroeg en duidelijk;
- UI toont loading, offline, retry, rejected en conflict als verschillende
  states;
- een verdwenen view ontvangt geen late async callback;
- input wordt niet verwerkt wanneer de feature disabled is.

Gebruik geen willekeurige `WaitForSeconds` om race conditions te verbergen.
Wacht op een expliciete toestand, event, frame of testbare completion.

## 8. Target Player-tests

Editor-tests bewijzen geen mobiele compatibiliteit. Gebruik Player-tests of
gerichte builds voor:

- IL2CPP stripping en reflection;
- Android- en iOS-platformadapters;
- secure session storage;
- file paths en permissions;
- pauze, resume en app termination;
- netwerkverlies en herstel;
- virtuele joystick en touchinput;
- landscapeweergave;
- platformaankopen;
- memory- en framegedrag;
- vendor-SDK-initialisatie.

Bij iedere release en bij platform-, rendering-, IL2CPP-, package- of
enginegevoelige wijzigingen:

- compileer Android;
- compileer iOS op een geschikte runner;
- voer relevante flows uit op representatieve apparaten;
- leg model, OS, buildprofiel en resultaat vast.

Controllergedrag wordt niet getest als releasefeature zolang het buiten scope
blijft. Toetsenbord en muis worden getest waar de huidige platformscope dit
vereist.

## 9. Supabase PostgreSQL-databasetests

Plaats tests onder:

```text
supabase/tests/database/
```

Start iedere databaseverificatie vanaf een schone lokale reset. Test niet
tegen productie.

### 9.1 Schema en integriteit

Test per tabel of aggregate:

- primary key;
- foreign keys;
- `NOT NULL`;
- `UNIQUE`;
- `CHECK`;
- toegestane delete- en updateactie;
- integergebruik voor currency en aantallen;
- idempotency key uniqueness;
- providertransactie-ID uniqueness;
- geldige serverrevision of versioning;
- noodzakelijke indexes.

Test zowel acceptatie als afwijzing. Een constraint die alleen in
documentatie staat, is geen databasegarantie.

### 9.2 Grants en exposed schemas

Verifieer:

- `anon` heeft alleen expliciet noodzakelijke toegang;
- `authenticated` heeft alleen expliciet noodzakelijke toegang;
- server-only schemas zijn niet via de Data API exposed;
- economy-ledgers, purchasevalidatie, antifraude en Arena-authority niet
  rechtstreeks muteerbaar zijn;
- `PUBLIC` geen onbedoelde function- of tableprivileges heeft;
- exposed views `security_invoker = true` gebruiken en via onderliggende RLS
  worden beschermd;
- uitzonderingsviews buiten exposed schemas blijven of geen clientgrants
  hebben.

### 9.3 RLS-matrix

Iedere exposed tabel krijgt minimaal deze rollenmatrix:

| Actor | Verwachting |
| --- | --- |
| Unauthenticated | Alleen expliciet publieke reads; anders deny |
| Eigenaar | Alleen toegestane eigen rijen en handelingen |
| Andere authenticated gebruiker | Geen toegang tot andermans private data |
| Gemanipuleerde owner-ID | Insert/update wordt geweigerd |
| Serverrol | Alleen de serveroperaties waarvoor expliciet privilege bestaat |

Test afzonderlijk `SELECT`, `INSERT`, `UPDATE` en `DELETE` voor zover de
Data API die operatie überhaupt mag ontvangen.

Voor `INSERT` en `UPDATE` wordt ook `WITH CHECK` expliciet getest.

RLS-tests gebruiken realistische JWT-claims of lokale rolcontext; een test als
databaseowner omzeilt beveiliging en bewijst niets over clienttoegang.

### 9.4 Databasefuncties

Test:

- standaard `SECURITY INVOKER`;
- `SECURITY DEFINER` alleen wanneer gedocumenteerd;
- lege, veilige `search_path`;
- volledig schema-qualified objectnamen;
- ingetrokken `EXECUTE` voor `PUBLIC`, `anon` en `authenticated`;
- expliciete grant aan uitsluitend de serverrol;
- atomiciteit bij een fout halverwege;
- idempotency bij dezelfde operation-ID;
- concurrency waar dezelfde waardevolle mutatie tegelijk kan binnenkomen.

### 9.5 Migrationtests

Bij iedere databasewijziging:

1. voer een schone lokale reset uit;
2. voer alle database-tests uit;
3. voer `supabase db lint` uit;
4. controleer migration history;
5. test expand–migrate–contractcompatibiliteit met ondersteunde clientvormen;
6. valideer in staging;
7. voer geen productiondeploy uit als onderdeel van alleen een testtaak.

Een gedeployde migration wordt niet aangepast om een test groen te maken.
Voeg een nieuwe migration toe.

## 10. Edge Function-tests

Plaats tests onder:

```text
supabase/tests/functions/
```

Test iedere waardevolle servermutatie op:

- ontbrekende API-key;
- ontbrekende, verlopen of ongeldige user JWT;
- geldige identiteit;
- identiteit uit token in plaats van `user_id` uit requestbody;
- verkeerde eigenaar;
- malformed en grensoverschrijdende input;
- businessvalidatie;
- idempotency bij retry;
- databasefout en atomiciteit;
- timeout en providerfout;
- response zonder secrets of interne details;
- logging zonder token, receipt of persoonsgegevens.

Voor purchasefuncties:

- mock of sandbox de aankoopprovider;
- test geldig, ongeldig, verlopen en reeds verwerkt receipt;
- test unieke providertransactie;
- test dat geen beloning ontstaat wanneer validatie faalt.

Voor summoning:

- test dat randomkeuze en duplicateconversie server-side gebeuren;
- stuur nooit een gewenst summonresultaat vanuit de testclient;
- injecteer of beheers de randombron zodat tests deterministisch zijn;
- test atomische kosten en uitkomst.

Voor Arena:

- test dat de client geen win, loss, rank of MMR direct kan schrijven;
- test de goedgekeurde verificatiestrategie;
- test replay of duplicate submission;
- test ownership van team- en battledata;
- verzin geen Arena-validatieregel die nog niet in een ADR is besloten.

## 11. SaveAuthority-, cache- en offlinetests

### 11.1 Cache envelope

Test minimaal:

- ondersteunde `schemaVersion`;
- verkeerde of ontbrekende `accountId`;
- oudere en nieuwere `serverRevision`;
- ongeldige `cachedAtUtc`;
- corrupte payload;
- migratie van ondersteunde cacheversies;
- cacheverwijdering zonder verlies van authoritative data.

### 11.2 Startupvolgorde

Test de vastgelegde volgorde:

1. device-instellingen laden;
2. stale cache tonen;
3. sessie veilig herstellen;
4. Supabase-state ophalen;
5. toegestane pending operations indienen;
6. definitieve serverstate ophalen;
7. cache vervangen;
8. uitsluitend definitief verwerkte operations verwijderen.

Varianten:

- snelle geldige sync;
- geen netwerk bij startup;
- timeout;
- verlopen sessie;
- serverstate verschilt van cache;
- cache is corrupt;
- operation wordt accepted;
- operation wordt rejected;
- operation geeft conflict;
- app sluit tijdens sync;
- retry na herstart.

### 11.3 Autoriteitsconflicten

Bewijs:

- Supabase wint voor account, economy, Souls, paid inventory, aankopen,
  progression, timers en Arena;
- Easy Save 3 wint alleen voor device-instellingen;
- een Supabase-refresh verwijdert geen pending queue;
- accountcache en queue zijn per account geïsoleerd;
- accountwisseling toont nooit state van het vorige account;
- een timeout is geen definitieve afwijzing;
- lokale encryptie maakt gemanipuleerde data niet authoritative.

### 11.4 Offlinebeperkingen

Test dat offline niet definitief mogelijk is:

- premium currency uitgeven;
- purchasebeloning toekennen;
- online summonen met betaalde resources;
- betaalde inventory wijzigen;
- daily reward definitief claimen;
- Arena spelen of resultaat registreren;
- rank of MMR aanpassen.

Test dat toegestane cached campaignstate wel bruikbaar blijft en dat shop,
summoning en Arena duidelijk disabled zijn.

### 11.5 Gastprofiel

Test:

- gast is uitsluitend lokaal;
- offline campaign werkt;
- Arena, real-money purchase en premium spend zijn disabled;
- permanente accountkoppeling gebruikt een whitelisted migration DTO;
- raw Easy Save nooit wordt geüpload;
- onbekende velden en ongeldige content-IDs worden afgewezen;
- premium, purchase, Arena en paid items niet worden geïmporteerd;
- één doelaccount maximaal één guestimport accepteert;
- retry met dezelfde operation-ID hetzelfde resultaat geeft;
- Supabase na succesvolle koppeling authoritative wordt.

## 12. Integratie- en end-to-endtests

Gebruik integratietests voor contractgrenzen, niet om unit tests te vervangen.

Minimale kritieke stagingflows:

- permanent account aanmaken of sessie herstellen;
- profiel laden en cache verversen;
- offline starten en later synchroniseren;
- toegestane guest-to-accountmigratie;
- servergevalideerde aankoopflow in provider-sandbox;
- server-side summoning;
- asynchrone Arena-opponent en resultaatflow;
- accountwisseling zonder datalek.

Gebruik:

- geïsoleerde testaccounts;
- niet-productie storeconfiguratie;
- reproduceerbare seeddata;
- unieke run-ID's;
- cleanup die alleen de eigen testdata raakt.

Gebruik nooit productieaccounts, productiedata of een service-role key in de
Unity-clienttest.

## 13. Testontwerp

### 13.1 Structuur

Gebruik Arrange–Act–Assert of Given–When–Then. Eén test verifieert één
waarneembaar gedrag.

Testnaam:

```text
MethodOrAction_WhenCondition_ExpectedResult
```

Voorbeelden:

- `Equip_WhenSlotCategoryDiffers_ReturnsCategoryMismatch`
- `Refresh_WhenServerRevisionIsNewer_ReplacesCachedSnapshot`
- `Submit_WhenOperationIdIsRepeated_ReturnsOriginalResult`

De namen beschrijven gedrag zonder nieuwe productwaarden te introduceren.

### 13.2 Determinisme

- Injecteer `IClock`; gebruik geen wall clock in pure tests.
- Injecteer `IRandomSource`; gebruik geen ongecontroleerde randombron.
- Gebruik geen willekeurige sleeps.
- Isoleer locale, timezone en culture wanneer parsing of presentatie daarvan
  afhangt.
- Reset static state tussen tests.
- Geef iedere test eigen data.
- Testvolgorde mag de uitkomst niet beïnvloeden.
- Gebruik vaste, betekenisvolle fixturebuilders.

### 13.3 Assertions

- Assert op publiek resultaat, state, uitgaand contract of zichtbaar gedrag.
- Assert niet op private methodes.
- Gebruik exacte assertions voor identifiers, counts en status.
- Gebruik benoemde tolerantie voor floats.
- Controleer bij exceptions het eigen fouttype en noodzakelijke context, niet
  een volledige vendorboodschap.
- Maak failure messages voldoende specifiek om de oorzaak te vinden.

### 13.4 Test doubles

Kies bewust:

- **stub:** levert gecontroleerde input;
- **spy:** legt een relevante interactie vast;
- **fake:** bevat eenvoudige bruikbare state;
- **mock:** verifieert een strikt interactiecontract.

Mock niet iedere interne call. Overmatige mocking maakt refactoring onnodig
breekbaar.

## 14. Regressietests

Bij een bugfix:

1. reproduceer de fout;
2. voeg waar praktisch eerst een falende test toe;
3. implementeer de kleinste correctie;
4. laat de nieuwe test en bestaande suite slagen;
5. leg vast welk acceptatiecriterium of technisch contract werd geraakt.

Wanneer de bug alleen op device, in staging of door een externe provider
optreedt, voeg een zo laag mogelijke geautomatiseerde contracttest toe en
documenteer aanvullend reproduceerbaar bewijs.

## 15. Handmatige tests

Handmatig testen is toegestaan voor gedrag dat niet betrouwbaar of rendabel
te automatiseren is, zoals bepaalde visuele kwaliteit, gevoel of store-
sandboxstappen.

Een handmatig testgeval bevat:

- test-ID en acceptatiecriterium;
- exacte build en commit;
- device, OS en omgeving;
- precondities en testdata;
- genummerde stappen;
- verwacht resultaat;
- werkelijk resultaat;
- screenshot, video of log waar passend;
- tester en datum.

“Handmatig gecontroleerd” zonder stappen en bewijs is geen geldige dekking.

## 16. Performance- en stabiliteitstests

Volg voor budgetten en profiling `Docs/Standards/Performance.md`.

Test waar relevant:

- stabiele frame loop;
- GC Alloc per frame;
- piekgeheugen en scene unload;
- lange sessie;
- herhaald openen en sluiten van UI;
- world streaming;
- save- en syncpayload;
- netwerkverlies en retry;
- PostgreSQL-queryplan met representatieve data;
- concurrency en idempotency van waardevolle mutaties.

Een performanceassertie gebruikt alleen een goedgekeurd budget en een
vastgelegd deviceprofiel. Codex verzint geen grens.

## 17. CI-volgorde en quality gates

Minimale logische volgorde:

1. formatting-, compiler- en analyzercontrole;
2. asmdef- en dependencyvalidatie;
3. pure/Edit Mode-tests;
4. Play Mode-tests;
5. schone Supabase reset;
6. database-tests en `supabase db lint`;
7. Edge Function-tests;
8. Android compile/build;
9. iOS compile op geschikte runner;
10. gerichte staging- en devicechecks wanneer de wijziging dit vereist.

Een wijziging mag niet worden gemerged wanneer:

- een geraakt acceptatiecriterium geen geldige dekking heeft;
- een relevante test faalt;
- een test stilzwijgend is verwijderd of afgezwakt;
- een nieuwe compiler- of analyzerwarning bestaat;
- RLS-, grant- of securitytests falen;
- een databasewijziging niet vanaf een schone reset werkt;
- een serialized reference ontbreekt;
- een platformbuild door de wijziging breekt.

## 18. Overgeslagen en flakende tests

Een overgeslagen test bevat:

- taak-ID;
- concrete reden;
- eigenaar;
- geplande oplossing of einddatum.

Een flakende test wordt niet onbeperkt opnieuw gedraaid tot hij groen is.

1. markeer de run als onbetrouwbaar;
2. verzamel timing, seed, platform en logs;
3. verwijder verborgen wall-clock-, state- of volgordeafhankelijkheid;
4. isoleer alleen tijdelijk wanneer de taak en risicoacceptatie zijn
   vastgelegd;
5. herstel of vervang de test.

Verlaag geen assertion of timeout uitsluitend om instabiliteit te maskeren.

## 19. Testdata, privacy en secrets

- Seeds zijn herhaalbaar en niet-gevoelig.
- Gebruik synthetische profielen en accountgegevens.
- Commit geen `.env`, tokens, receipts of productiedumps.
- Log geen Authorization-header of sessietoken.
- Gebruik per omgeving aparte keys en testaccounts.
- Een testcleanup verwijdert alleen eigen data via expliciete IDs.
- Gebruik geen brede destructive cleanup op gedeelde stagingdata.
- Guest- en cachefixtures bevatten geen echte persoonsgegevens.

## 20. Rapportage

Rapporteer na iedere wijziging:

- geraakte feature- en acceptatiecriteria-ID's;
- toegevoegde of gewijzigde tests;
- testlaag en omgeving;
- exacte geslaagde commando's of runnerresultaten;
- niet-uitgevoerde tests met reden;
- handmatig bewijs;
- resterende risico's;
- bekende productbesluiten die nog blokkeren.

Vermeld niet alleen “tests slagen”; noem welke suites en platformen werkelijk
zijn uitgevoerd.

## 21. Definition of Done voor tests

- [ ] Iedere geraakte user story is gekoppeld aan acceptatiecriteria.
- [ ] Ieder criterium heeft traceerbare automatische of gemotiveerde handmatige
  verificatie.
- [ ] Domain- en Application-regels zijn op de laagste zinvolle laag getest.
- [ ] Unity-lifecycle en sceneafhankelijk gedrag hebben Play Mode-dekking.
- [ ] Platformgevoelig gedrag is op relevante Player-platformen gecontroleerd.
- [ ] Databaseconstraints, grants, RLS en functies zijn getest.
- [ ] Edge Functions zijn getest op auth, autorisatie, invalid input,
  idempotency en providerfouten.
- [ ] SaveAuthority, offline-, accountwissel- en guestscenario's zijn gedekt
  wanneer geraakt.
- [ ] Bugfixes hebben waar praktisch een regressietest.
- [ ] Tests zijn deterministisch en onafhankelijk.
- [ ] Geen test gebruikt productieaccounts, productiedata of ongecontroleerde
  secrets.
- [ ] Geen test is zonder taak-ID overgeslagen.
- [ ] Resultaten en resterende risico's zijn gerapporteerd.
