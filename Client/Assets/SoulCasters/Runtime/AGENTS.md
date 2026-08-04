# Runtime-regels — Soul Casters

Deze instructies gelden voor alle first-party code die onderdeel kan worden van
de speelbare clientbuild onder deze map. Lees eerst de rootregels,
`Client/AGENTS.md` en `Docs/Architecture/UnityArchitecture.md`.

## Architectuurgrenzen

Gebruik Clean Architecture binnen samenhangende featuremodules:

| Laag | Mag first-party refereren |
| --- | --- |
| Domain | niets |
| Application | Domain |
| Presentation | Application |
| Infrastructure | Application; Domain alleen voor gerichte mapping |
| Composition | Domain, Application, Presentation en Infrastructure |

- Niet genoemde dependencyrichtingen en cyclische asmdef-references zijn
  verboden.
- Domain en Application zijn pure C#-assemblies met `No Engine References`.
- Presentation kent geen concrete persistence-, netwerk-, aankoop- of
  vendorimplementatie.
- Infrastructure implementeert ports uit Application en vertaalt externe DTO's
  naar eigen modellen.
- Composition is de enige plek die concrete implementaties aan ports koppelt.
- Runtimecode referereert nooit `UnityEditor`, ook niet achter
  `#if UNITY_EDITOR`.
- Modules communiceren via kleine publieke contracts, commands, queries of
  sterk getypeerde events. Gebruik geen globale generieke eventbus.
- Plaats gedeelde code alleen in `Core` wanneer minimaal twee modules hetzelfde
  dependencyvrije concept werkelijk bezitten. Gebruik `Core` niet als
  verzamelmap.

## Classes, methods en state

- Iedere class heeft één verantwoordelijkheid en één reden om te veranderen.
- Iedere methode voert één samenhangende bewerking op één abstractieniveau uit.
- Houd validatie en de bijbehorende atomische statewijziging samen.
- Pas SOLID en OOP doelgericht toe; maak geen interface zonder contract-,
  test- of providergrens.
- Geef compositie de voorkeur boven overerving en houd
  MonoBehaviour-overervingsketens vlak.
- Pure C#-classes ontvangen verplichte dependencies via de constructor.
- Domeinobjecten bewaken hun invarianten en publiceren geen mutable fields of
  collections.
- Gebruik gerichte methods zoals `EquipSkill`, `AddSoul` of `SpendCurrency`.
- Globale mutable state, service locators en verborgen registries zijn
  verboden.
- Voeg geen algemene `GameManager`, `DataManager`, `Helper` of `Utils` toe.
- Exceptions zijn voor onverwachte fouten en technische grenzen. Slik
  exceptions nooit in en gebruik geen lege `catch`.

## Namen en bestanden

- Gebruik Engelse identifiers en goedgekeurde Soul Casters-domeintermen.
- Plaats één publiek productietype of Unity-serialized type per `.cs`-bestand;
  de bestandsnaam is gelijk aan de typenaam.
- Namespaces volgen `SoulCasters.<Module>.<Layer>`.
- Types en members zijn standaard zo beperkt mogelijk zichtbaar.
- Inspectorvelden zijn `[SerializeField] private`.
- Methods beginnen met een werkwoord; booleans lezen als vragen.
- Async methods eindigen op `Async`, behalve verplichte Unity-callbacks.
- Namen zijn kort, specifiek en doorzoekbaar, maar nooit vaag of cryptisch.
- Laat geen uitgecommentarieerde implementaties achter.
- Iedere `TODO` of `FIXME` bevat een feature-, issue- of taak-ID.

## Geen magic values of verspreide strings

- Onverklaarde, herhaalde, configureerbare of domeinspecifieke literals zijn
  verboden.
- Designer-tunable gameplaywaarden staan in een domeinspecifiek
  ScriptableObject of immutable configuratieobject.
- Economy-, summon-, aankoop- en PvP-waarden zijn server-authoritative en
  worden geen clientconstants.
- Gebruik `const` alleen voor echte compile-time invarianten en
  `static readonly` wanneer een waarde niet veilig mag worden geïnlined.
- Benoem units, bijvoorbeeld `CooldownSeconds` en `TimeoutMilliseconds`.
- Spelerzichtbare tekst gebruikt Unity Localization String Tables per domein.
- Technische strings staan in kleine catalogi van hun eigenaar, bijvoorbeeld
  `CombatTextKeys`, `SceneIds` of `PurchaseProductIds`. Maak geen globale
  `Strings.cs`-God-class.
- Gebruik enums of value objects voor toestanden en identifiers waar mogelijk.
- Gebruik generated Input System-wrappers en gecachte animator- en
  shaderpropertyhashes.
- Secrets, tokens en service keys worden nooit in clientcode of assets gezet.

## MonoBehaviours

- Een MonoBehaviour is een dunne adapter voor Unity-lifecycle, input, physics,
  scenereferences, audio, animatie of presentatie.
- Plaats geen complexe combat-, inventory-, economy-, progression-, account-,
  Arena- of saveregels in een MonoBehaviour.
- Gebruik constructors niet voor MonoBehaviour-initialisatie.
- Gebruik `Awake` voor lokale initialisatie en referentievalidatie. Vertrouw
  niet op `Awake`-volgorde tussen GameObjects.
- Abonneer events in `OnEnable` en verwijder exact dezelfde abonnementen in
  `OnDisable`.
- `FixedUpdate` bevat alleen physicswerk; `LateUpdate` alleen noodzakelijk
  post-updatewerk.
- Voeg geen lege Unity-eventmethods toe.
- Runtimegebruik van `GameObject.Find`, `FindObjectOfType`,
  `FindAnyObjectByType`, `FindWithTag` en vergelijkbare globale searches is
  verboden.
- Een gecachte `GetComponent` in `Awake` is toegestaan voor een verplichte
  component op hetzelfde GameObject; gebruik `[RequireComponent]` waar passend.
- Gebruik Script Execution Order niet om dependencies te repareren.
- Gebruik geen `RuntimeInitializeOnLoadMethod` als verborgen composition root.
- Valideer verplichte serialized references vroeg en met objectcontext.
- Gebruik `[FormerlySerializedAs]` bij een veilige serialized-fieldmigratie en
  controleer alle geraakte assets.

## ScriptableObjects

- Gebruik ScriptableObjects voor authoringdata, definitions en gedeelde
  immutable configuratie.
- Behandel definition-assets in runtime als read-only.
- Gebruik ze niet als savegame, officiële accountstate, premium-currencybron of
  backendvervanging.
- Mutable runtimestate staat in een apart runtimeobject of expliciete clone en
  schrijft niet terug naar het bronasset.
- Een ScriptableObject voert geen netwerk-, database-, aankoop- of
  bestandsopslagcall uit.

## Async en externe integraties

- Blokkeer de Unity-main thread nooit met netwerk-, save-, sync- of
  assetloadwerk. `.Result`, `.Wait()` en `.GetAwaiter().GetResult()` zijn
  verboden.
- Langlopende of scenegebonden operaties accepteren een `CancellationToken`.
- Gebruik `async void` alleen voor een verplichte callbacksignature; verplaats
  het werk naar een testbare async methode en handel exceptions af.
- Ongecontroleerde fire-and-forget taken zijn verboden.
- Benader Unity-objecten en de meeste Unity-API's alleen op de main thread.
- Iedere netwerkoperatie heeft caller-cancellation, timeout en doelgerichte
  foutmapping.
- Behandel pause/resume, focusverlies, OS-backgrounding en netwerkverlies
  expliciet: annuleer of hervat scenegebonden werk veilig en verlies geen
  toegestane lokale voortgang. Volg `Docs/Architecture/SaveAndSync.md`.
- Gameplay en UI roepen Supabase, Easy Save 3, Pixel Crushers, Fenerax of een
  aankoop-SDK nooit direct aan.
- Alleen de betreffende Infrastructure-adapter kent vendortypes. Vendortypes
  lekken niet uit het adaptercontract.
- Supabase is authoritative voor account-, economy-, inventory-, aankoop- en
  PvP-data. Easy Save 3 is uitsluitend lokale cache, tijdelijke
  offlinevoortgang en device-instellingen.

## Mobile-first performance

- Optimaliseer pas na meting, maar voorkom evident werk per frame.
- Hot paths bevatten geen netwerk-, disk-, database- of synchrone assetload.
- Cache herhaald gebruikte componenten, UI-elementen, hashes en collections
  wanneer lifetime en invalidatie duidelijk zijn.
- Vermijd gemeten allocaties door LINQ, closures, boxing,
  stringconcatenatie en tijdelijke collections in stabiele gameplayloops.
- Log niet iedere frame.
- Pool aantoonbaar vaak gemaakte tijdelijke objecten; reset bij release alle
  state, subscriptions en actieve processen.
- Introduceer Jobs, Burst, ECS, een custom update manager of aangepaste Player
  Loop alleen na profilerbewijs en architectuurreview.

## Klaar wanneer

- De relevante GDD-acceptatiecriteria zijn traceerbaar getest.
- De dependencyrichting en asmdef-grenzen blijven intact.
- Er zijn geen nieuwe warnings, hardcoded productiestrings, magic values,
  verborgen globals of directe vendorcalls.
- Pure regels zijn gedekt met Edit Mode-tests; lifecycle- of framegedrag met
  Play Mode-tests.
- Serialized references zijn gecontroleerd.
- Een gewijzigde hot path is op een representatief mobiel apparaat gemeten.
- Nieuwe runtimecode hangt niet af van het oude project of legacyassemblies.
