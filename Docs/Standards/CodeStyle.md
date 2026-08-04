# CodeStyle — C#- en Unity-standaard voor Soul Casters

## 1. Doel en toepassingsgebied

Deze standaard maakt de regels uit `AGENTS.md` praktisch voor alle
first-party C#-code in Soul Casters:

- pure Domain- en Application-code;
- Unity Presentation en Composition;
- Infrastructure-adapters;
- Editor-tools;
- testcode, waar de productieconventie zinvol blijft.

De standaard geldt niet als reden om generated code of third-party code
handmatig te formatteren of te wijzigen. Vendorcode blijft fysiek en logisch
gescheiden.

Bij een conflict gelden, in deze volgorde:

1. de actuele opdracht van de projecteigenaar;
2. het actuele GDD;
3. goedgekeurde ADR's;
4. `AGENTS.md`;
5. dit document.

## 2. Taal en domeintermen

- Identifiers zijn Engels.
- Gebruik **Soul**, niet *Monster*.
- Gebruik alleen officiële producttermen uit het GDD of een goedgekeurde ADR.
- Codex verzint geen productterm, state, skillcategorie, valuta, rarityregel,
  foutmelding of gameplaywaarde wanneer die nog niet is besloten.
- Een open productvraag wordt als blokkade gemeld voordat zij in een publiek
  type, databasecontract, savecontract of spelerzichtbare tekst terechtkomt.
- Technische termen mogen alleen een implementatiedetail benoemen; zij mogen
  geen nieuw productgedrag impliceren.

Voorbeelden:

| Goed | Niet gebruiken | Reden |
| --- | --- | --- |
| `SoulDefinition` | `MonsterData` | Officiële domeinterm is Soul |
| `EquipSkill` | `ProcessSkillStuff` | Werkwoord en duidelijke intentie |
| `ArenaRating` | `ScoreThing` | Specifiek en doorzoekbaar |
| `[Productterm nog vaststellen]` in een plan | Een zelfbedachte productnaam in code | Productbesluit ontbreekt |

## 3. Basisprincipes

Code is klaar voor review wanneer een lezer:

- de verantwoordelijkheid van ieder type in één korte zin kan noemen;
- de dependencyrichting zonder verborgen lookup kan volgen;
- de betekenis van state en units uit namen kan afleiden;
- fout- en cancellationpaden kan vinden;
- gameplayregels zonder Unity-scene kan testen;
- externe SDK's kan vervangen via één adaptergrens;
- geen verborgen magic value of verspreide contractstring hoeft te zoeken.

Gebruik CLEAN, SOLID en OOP als onderhoudsregels, niet als doel op zichzelf.
Voeg geen interface, laag, base class of patroon toe zonder concrete grens of
variatie.

## 4. Eén verantwoordelijkheid

### 4.1 Classes

Iedere class:

- heeft één eigenaar en één reden om te veranderen;
- werkt binnen één bounded context;
- combineert geen presentatie, use-case, persistence en mapping;
- verbergt geen verzameling ongerelateerde functies achter `Manager`,
  `Helper`, `Utils` of `Common`;
- ontvangt benodigde collaborators expliciet;
- exposeert alleen wat consumers werkelijk nodig hebben.

Praktische controlevraag:

> Kan de verantwoordelijkheid worden beschreven zonder “en”, “ook” of een
> opsomming van onafhankelijke onderwerpen?

Een class hoeft niet kunstmatig klein te zijn. Validatie en statewijziging die
samen één atomische domeinbewerking vormen, blijven juist bij elkaar.

Voorbeeld van gerichte rollen:

```csharp
internal sealed class EquipSoulSkillUseCase
{
    private readonly ISoulRosterRepository _rosterRepository;

    public EquipSoulSkillUseCase(ISoulRosterRepository rosterRepository)
    {
        _rosterRepository = rosterRepository;
    }

    public async Task<EquipSoulSkillResult> ExecuteAsync(
        EquipSoulSkillCommand command,
        CancellationToken cancellationToken)
    {
        SoulRoster roster = await _rosterRepository
            .GetAsync(command.AccountId, cancellationToken);

        EquipSoulSkillResult result = roster.TryEquip(
            command.SoulId,
            command.SkillId,
            command.Slot);

        if (!result.IsSuccess)
        {
            return result;
        }

        await _rosterRepository.SaveAsync(roster, cancellationToken);
        return result;
    }
}
```

Deze use-case orkestreert één bewerking. De repository bewaart state; de
aggregate bewaakt de equipregels; UI-feedback hoort elders.

### 4.2 Methods

Iedere methode:

- voert één samenhangende bewerking uit;
- blijft op één abstractieniveau;
- heeft een naam die het effect of resultaat beschrijft;
- vermijdt boolean flags die meerdere codepaden verbergen;
- heeft geen onverwachte side effects;
- retourneert of werpt volgens een expliciet foutcontract.

Vermijd:

```csharp
UpdateSoul(soul, saveToCloud: true, refreshUi: true);
```

Gebruik gerichte bewerkingen:

```csharp
SoulUpgradeResult upgradeResult = soul.TryUpgrade(request);
await _soulRepository.SaveAsync(soul, cancellationToken);
_soulView.Render(upgradeResult.Snapshot);
```

Splits een lange methode niet mechanisch in `Part1`, `Part2` en `Part3`.
Extraheer een benoembaar concept met eigen verantwoordelijkheid.

### 4.3 Scripts en bestanden

- Eén publiek productietype of Unity-serialized type per `.cs`-bestand.
- De bestandsnaam is exact gelijk aan het type.
- Kleine private of nested supporting types mogen in hetzelfde bestand staan.
- Partial classes zijn alleen toegestaan wanneer tooling, generated code of
  een duidelijk afgebakende technische reden dit vereist.
- Een bestand bevat geen uitgecommentarieerde oude implementatie.
- Tijdelijke duplicaten met `Old`, `Copy`, `Backup`, `Temp`, `Final`, `V1` of
  `V2` zijn verboden.

## 5. CLEAN-laaggrenzen

De toegestane first-party richting is:

```text
Presentation -> Application -> Domain
Infrastructure -> Application
Composition -> Presentation + Application + Domain + Infrastructure
```

Aanvullend:

- Domain kent Unity, Supabase, Easy Save 3 en UI niet.
- Application kent concrete adapters en Presentation niet.
- Presentation roept geen database, Supabase, Easy Save of aankoopprovider
  rechtstreeks aan.
- Infrastructure vertaalt externe DTO's naar eigen contracts en modellen.
- Composition is de enige plaats die concrete implementaties aan ports bindt.
- Editorcode zit in een Editor-only assembly.
- Cyclische assemblyreferences zijn verboden.

Een interface hoort bij de consumerende Application-laag:

```csharp
public interface IArenaGateway
{
    Task<ArenaOpponentSnapshot> FindOpponentAsync(
        CancellationToken cancellationToken);

    Task<ArenaSubmissionResult> SubmitBattleAsync(
        ArenaBattleSubmission submission,
        CancellationToken cancellationToken);
}
```

Het contract noemt geen Supabase-type, HTTP-response of vendor exception.

## 6. SOLID praktisch toegepast

### Single Responsibility Principle

Splits op onafhankelijke redenen tot wijziging. Een `ShopPanel` rendert en
vertaalt input; het berekent geen prijzen en valideert geen aankoopreceipt.

### Open/Closed Principle

Gebruik compositie en kleine strategies wanneer er een echte, ondersteunde
variatie is. Voeg niet vooraf abstractions toe voor hypothetische varianten.

### Liskov Substitution Principle

Gebruik overerving alleen wanneer iedere subtypeconsumer veilig hetzelfde
contract kan gebruiken. Gooi geen `NotSupportedException` voor normale
basismethodes. Geef bij twijfel compositie de voorkeur.

### Interface Segregation Principle

Laat een consumer niet afhankelijk zijn van methods die hij niet gebruikt.
Splits bijvoorbeeld lezen en waardevol muteren wanneer rechten en use-cases
verschillen.

### Dependency Inversion Principle

Gameplayregels zijn afhankelijk van abstractions zoals `IClock`,
`IRandomSource` en gerichte repositories, niet van Unity time, Supabase of
Easy Save 3.

## 7. OOP, state en invarianten

- Een object bewaakt zijn eigen geldige toestand.
- Public fields en publieke setters op domeinstate zijn verboden.
- Mutable collections worden niet rechtstreeks teruggegeven.
- Gebruik read-only views of doelgerichte bewerkingen.
- Houd identity en value semantics expliciet.
- Gebruik een value object voor een domeinwaarde met eigen validatie,
  vergelijking of units.
- Gebruik een entity wanneer identity over statewijzigingen heen belangrijk is.
- Gebruik geen inheritance tree om alleen data te delen.
- Concrete leaf-types zijn `sealed` wanneer extensie geen ondersteund contract
  is.

Voorbeeld:

```csharp
internal sealed class Momentum
{
    private readonly int _maximumPercentage;

    public Momentum(int maximumPercentage)
    {
        if (maximumPercentage <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maximumPercentage));
        }

        _maximumPercentage = maximumPercentage;
    }

    public int Percentage { get; private set; }

    public bool Add(int percentage)
    {
        if (percentage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(percentage));
        }

        Percentage = Math.Min(
            Percentage + percentage,
            _maximumPercentage);

        return Percentage == _maximumPercentage;
    }

    public void Reset()
    {
        Percentage = 0;
    }
}
```

Het voorbeeld toont encapsulation; concrete Momentumwaarden komen uit de
bevestigde configuratie en worden niet door Codex bedacht.

## 8. Naming

### 8.1 Conventies

| Element | Conventie | Voorbeeld |
| --- | --- | --- |
| Namespace | `SoulCasters.<Module>.<Layer>` | `SoulCasters.Combat.Domain` |
| Type | `PascalCase`, zelfstandig naamwoord | `MomentumRules` |
| Interface | `I` + rol | `IProgressRepository` |
| Method | `PascalCase`, werkwoord | `CalculateDamage` |
| Async method | Werkwoord + `Async` | `LoadProfileAsync` |
| Property | `PascalCase` | `IsAvailable` |
| Event | Gebeurtenis in verleden tijd waar passend | `SoulSummoned` |
| Constant | `PascalCase` | `MaximumPartySize` |
| Parameter/lokaal | `camelCase` | `soulId` |
| Private field | `_camelCase` | `_profileRepository` |
| Test | Gedrag en verwachting | `Execute_WhenCacheIsStale_LoadsServerState` |

### 8.2 Naamkwaliteit

Een goede naam is:

- specifiek;
- beknopt maar volledig;
- uitspreekbaar;
- doorzoekbaar;
- consistent met het domein;
- voorzien van units wanneer die relevant zijn.

Gebruik bijvoorbeeld:

- `CooldownSeconds`;
- `RequestTimeoutMilliseconds`;
- `MomentumPercentage`;
- `CachedAtUtc`;
- `ServerRevision`.

Vermijd:

- `GameManager`;
- `DataManager`;
- `Helper`;
- `Utils`;
- `Common`;
- `Thing`;
- `Stuff`;
- `ProcessData`;
- `HandleEverything`;
- afkortingen die alleen de auteur begrijpt.

Goedgekeurde gebruikelijke afkortingen zijn onder andere `UI`, `ID`, `PvP`,
`MMR`, `API`, `DTO`, `RLS` en `RPC`.

### 8.3 Methodesemantiek

- `Get` heeft geen verborgen mutatie of netwerkcall.
- `Load` of `Fetch` maakt externe of potentieel kostbare toegang duidelijk.
- `TryGet` en `TryParse` retourneren `bool` en gebruiken een `out`-resultaat.
- `TryEquip` en `TrySpend` mogen een typed result retourneren als de caller
  foutdetails nodig heeft.
- `Create` maakt een nieuw object; `GetOrCreate` zegt expliciet dat beide
  mogelijk zijn.
- `Validate` verandert geen state.
- Een commandmethode mag state veranderen, maar de naam maakt dat zichtbaar.

## 9. Visibility en API-ontwerp

- Types zijn standaard `internal`.
- Members zijn standaard `private`.
- Maak alleen een publieke API wanneer een andere assembly die bewust nodig
  heeft of Unity tooling/serialization dit vereist.
- Inspectorvelden zijn `[SerializeField] private`.
- Publiceer state via read-only properties of gerichte methods.
- Vermijd brede parameterlijsten; gebruik een command of value object wanneer
  parameters samen één concept vormen.
- Gebruik geen `object`, stringly typed dictionary of losse tuples als
  duurzaam modulecontract.
- Laat DTO's van Supabase, Easy Save of aankoopproviders niet buiten
  Infrastructure komen.
- Een breaking wijziging aan publieke contracts of saveformaten vereist vooraf
  toestemming en een migratieplan.

## 10. Afhankelijkheidsinjectie

### Pure C#-code

- Verplichte dependencies komen via de constructor.
- Null of een ontbrekende verplichte dependency faalt vroeg.
- Gebruik geen service locator of verborgen globale registry.
- Injecteer alleen wat het type gebruikt.
- Maak geen interface voor een eenvoudige value object zonder grens.

### MonoBehaviours

- Scene- en assetreferences komen via `[SerializeField] private`.
- Runtime services worden één keer expliciet door Composition geïnitialiseerd.
- `[RequireComponent]` plus één gecachte `GetComponent` in `Awake` is
  toegestaan voor een component op hetzelfde GameObject.
- Runtime `Find*`-searches zijn geen dependency injection.
- Vertrouw niet op `Awake`-volgorde tussen verschillende GameObjects.

Singletons zijn niet de standaard. Een uitzondering vereist een aantoonbare
unieke lifetime, eigenaar, initialisatievolgorde en resetstrategie.

## 11. Unity-typegebruik

### MonoBehaviour

Een MonoBehaviour is een dunne adapter voor lifecycle, input, sceneobjecten,
visuals, audio of physics.

- Geen complexe combat-, economy-, account-, Arena-, inventory- of saveregels.
- Geen constructorinitialisatie.
- `Awake`: lokale initialisatie, referencevalidatie en caching.
- `Start`: alleen interactie waarvoor lokale initialisatie van andere objecten
  gereed moet zijn.
- `OnEnable`/`OnDisable`: symmetrische event subscriptions.
- `FixedUpdate`: uitsluitend physics.
- `LateUpdate`: uitsluitend aantoonbaar post-updategedrag.
- Geen lege Unity-eventmethods.
- Geen netwerk-, disk- of databasewerk in framecallbacks.
- Geen `UnityEditor`-reference in runtimeassemblies, ook niet achter
  `#if UNITY_EDITOR`.

### ScriptableObject

Gebruik ScriptableObjects voor:

- authoringdata;
- definitions;
- gedeelde immutable configuratie.

Gebruik ze niet als:

- officiële savegame;
- accountstate;
- premium-currencybron;
- mutable globale runtimeblackboard;
- Supabase-vervanging.

Runtimestate wordt niet stilzwijgend naar het bronasset teruggeschreven.

## 12. Magic numbers en configuratie

Een literal is een magic number wanneer de betekenis niet lokaal evident is,
de waarde herhaald wordt, configureerbaar is of domeingedrag bepaalt.

| Soort waarde | Verplichte bron |
| --- | --- |
| Designer-tunable gameplay | Domeinspecifiek ScriptableObject, prefab-/sceneconfiguratie of immutable config |
| Economy, shop, summon of PvP | Server-authoritative backendconfiguratie |
| Echte compile-time invariant | `const` |
| Eenmalig berekende type-invariant | `static readonly` |
| Niet-wijzigende instancewaarde | `readonly` |
| Vaste set toestanden | `enum` of typed ID |

Goed voor een instelbare waarde:

```csharp
internal sealed record SyncConfiguration(TimeSpan RequestTimeout);
```

Niet toegestaan:

```csharp
if (retryCount > 5)
{
    // Waarom 5?
}
```

Aanvullende regels:

- één semantische waarde heeft één gezaghebbende bron;
- toevallig gelijke waarden uit verschillende domeinen worden niet gekoppeld;
- `0`, `1` en `-1` zijn alleen toegestaan voor evidente algoritmische
  betekenissen, niet als gameplay-uitzondering;
- gebruik `Vector3.zero` en `Quaternion.identity`;
- gebruik een benoemde unit-specifieke tolerantie voor floatvergelijkingen;
- behandel `Mathf.Epsilon` niet als algemene gameplaytolerantie;
- clientconstants bepalen nooit prijzen, summon-kansen, premium currency,
  Arena-beloningen of serverlimieten.

## 13. Strings en lokalisatie

De eis “strings op één plek” betekent **één herleidbare eigenaar per domein**,
niet één globale `Strings.cs`.

### 13.1 Spelerzichtbare tekst

Alle UI-, tutorial-, dialoog-, quest-, fout-, shop- en notificatieteksten staan
in Unity Localization String Table Collections.

Groepeer per domein, bijvoorbeeld:

- Combat;
- Inventory;
- Shop;
- Accounts;
- Arena;
- World.

Code gebruikt een stabiele key of typed localization reference:

```csharp
internal static class CombatTextKeys
{
    public const string ExtraTurnGranted = "combat.extra_turn_granted";
    public const string ActionUnavailable = "combat.action_unavailable";
}
```

De uiteindelijke Nederlandse of Engelse tekst staat niet in de C#-catalogus.
Wanneer Unity Localization nog niet is goedgekeurd en geïnstalleerd, voeg geen
hardcoded fallback toe; vraag eerst toestemming.

Dialogue System- en Quest Machine-content blijft in de Pixel Crushers-
authoringflow achter de eigen adapter.

### 13.2 Technische strings

Technische contractstrings staan bij hun eigenaar:

- `SceneIds`;
- `TagIds`;
- `LayerIds`;
- `EditorLabels`;
- `SupabaseRpcNames`;
- bounded-context-specifieke tabel- en kolomcatalogi;
- `PurchaseProductIds`;
- `AnalyticsEventIds`.

Regels:

- maak kleine catalogi per module of bounded context;
- verspreid raw scene-, tag-, layer-, RPC-, tabel-, kolom- of product-ID's
  niet door gameplaycode;
- gebruik `nameof` voor interne C#-namen;
- gebruik `nameof` niet voor persisted, netwerk- of vendorcontractnamen die
  stabiel moeten blijven na een C#-rename;
- gebruik enums of value objects voor states;
- gebruik generated Input System-wrappers;
- hash Animator- en shadernamen één keer en bewaar het ID als
  `static readonly int`;
- secrets, tokens en service keys zijn nooit constants;
- historische literals in `[FormerlySerializedAs]` of `[MovedFrom]` zijn
  toegestaan omdat zij het migratiecontract vormen.

Tests, generated code en ongewijzigde vendorcode zijn uitgezonderd wanneer
aanpassing niet veilig of niet zinvol is.

## 14. Null, collections en immutability

- Schakel nullable reference type-analyse in waar de Unity-/C#-configuratie dit
  betrouwbaar ondersteunt.
- Gebruik nullable alleen wanneer afwezigheid een geldige toestand is.
- Valideer verplichte input aan de publieke grens.
- Retourneer geen `null` collection; gebruik een lege read-only collection.
- Expose geen interne `List<T>` of `Dictionary<TKey, TValue>` als mutable
  contract.
- Gebruik defensieve kopieën alleen waar ownership niet anders kan worden
  vastgelegd; vermijd onnodige allocaties in hot paths.
- Maak DTO's eenvoudig en transportgericht; laat domeinobjecten invarianten
  bewaken.
- Gebruik records of immutable types wanneer value semantics nuttig zijn en
  Unity-serialization niet wordt geschaad.

## 15. Resultaten, validatie en exceptions

### Verwachte uitkomsten

Gebruik voor normale, verwachte uitkomsten:

- `bool` of `Try...`;
- nullable;
- enum;
- een expliciet typed result met foutcode en noodzakelijke context.

Een verwacht gebrek aan Soul Fragments is bijvoorbeeld geen technische
exception.

### Exceptions

- Exceptions zijn voor onverwachte fouten en technische grensfouten.
- Slik exceptions nooit in.
- Gebruik geen lege `catch`.
- Catch alleen wanneer de code kan herstellen, context kan toevoegen of een
  externe fout naar een eigen contract kan vertalen.
- Alleen een systeemgrens logt een algemene exception en vertaalt deze naar
  een stabiele fout.
- Log dezelfde exception niet in iedere laag.
- Gooi met `throw;` opnieuw om de oorspronkelijke stack te behouden.
- Toon geen ruwe exceptiontekst aan spelers.
- Log nooit tokens, secrets, aankoopreceipts of persoonsgegevens.

Adaptervoorbeeld:

```csharp
try
{
    return await _client.FetchProfileAsync(
        accountId.Value,
        cancellationToken);
}
catch (SupabaseTransportException exception)
{
    throw new ProfileUnavailableException(
        accountId,
        exception);
}
```

Het voorbeeld gebruikt een illustratieve vendorexception; de concrete mapping
wordt bepaald door de gepinde SDK.

## 16. Asynchrone code

- Blokkeer de Unity-main thread nooit voor netwerk, cloudsync, saves of
  assetloading.
- Gebruik nooit `.Result`, `.Wait()` of `.GetAwaiter().GetResult()` in
  first-party runtimecode.
- Gebruik `Task` aan Application-, .NET- en vendorgrenzen.
- Gebruik Unity `Awaitable` voor Unity-native single-await frame- of
  threadoperaties.
- Await dezelfde `Awaitable`-instance nooit twee keer.
- Langlopende en scenegebonden operaties accepteren een
  `CancellationToken`.
- `CancellationToken cancellationToken` is de laatste parameter.
- Iedere netwerkoperatie heeft caller-cancellation, een timeoutstrategie en
  doelgerichte foutmapping.
- Een geannuleerde of verlopen request wordt niet behandeld als een
  serverafwijzing.
- Benader Unity-objecten en de meeste Unity APIs alleen op de main thread.
- Keer na achtergrondwerk expliciet terug naar de main thread.

`async void` is alleen toegestaan voor een callbacksignatuur die niet kan
worden gewijzigd:

```csharp
private async void OnConfirmClicked()
{
    try
    {
        await ConfirmAsync(destroyCancellationToken);
    }
    catch (OperationCanceledException)
    {
        // De lifecycle beëindigde de UI-actie.
    }
    catch (Exception exception)
    {
        _errorPresenter.PresentUnexpected(exception);
    }
}
```

De callback bevat geen businesslogica. De testbare `ConfirmAsync`-methode doet
het werk.

Ongecontroleerde fire-and-forget taken zijn verboden. Een bewust losgelaten
taak loopt via één centrale tracker met eigenaar, lifetime, cancellation en
exceptionobservatie.

## 17. Events en side effects

- Gebruik typed events met één duidelijke betekenis.
- Benoem gebeurtenissen als iets dat al heeft plaatsgevonden.
- Houd publisher en subscribers documenteerbaar.
- Een generieke globale event bus is verboden.
- Abonneer en de-abonneer symmetrisch.
- Een eventhandler start geen verborgen waardevolle mutatie zonder een
  expliciete Application-use-case.
- Gebruik events voor sporadische statewijzigingen; gebruik polling alleen
  voor werkelijk continue Unity-state.
- Vermijd eventketens waarvan volgorde een ongeschreven gameplayregel vormt.

## 18. Comments, documentatie en TODO's

Comments leggen uit:

- waarom een niet-vanzelfsprekende keuze bestaat;
- welke invariant of extern contract wordt beschermd;
- welke platform- of vendorbeperking geldt;
- waarom een gemeten performance-uitzondering nodig is.

Comments herhalen niet letterlijk de code.

- Publieke assemblycontracten krijgen gerichte XML-documentatie wanneer
  naam en type niet alle randvoorwaarden uitdrukken.
- `TODO` en `FIXME` bevatten altijd een feature-, issue- of taak-ID.
- Voeg geen TODO toe voor een onbeslist productpunt in productiegedrag; leg de
  blokkade eerst voor.
- Gebruik `#region` niet om een te grote class te verbergen.

## 19. Formatting en analyzers

- De root `.editorconfig` is de enige first-party formattingbron.
- Gebruik Roslyn analyzers voor first-party assemblies.
- Nieuwe compiler- en analyzerwarnings zijn niet toegestaan.
- Vendor- en generated code vallen buiten first-party quality gates.
- Gebruik geen globale suppressions.
- Een lokale suppression heeft een taak-ID, concrete reden en minimale scope.
- Laat formattering mechanisch uitvoeren; combineer geen repositorybrede
  formattering met een featurewijziging.

Wanneer de repository nog geen concrete `.editorconfig`-waarde bevat, verzint
Codex geen afwijkende persoonlijke stijl. Volg de bestaande code en leg de
ontbrekende centrale keuze voor.

## 20. Reviewchecklist

### Verantwoordelijkheid

- [ ] Heeft ieder type één duidelijke reden om te veranderen?
- [ ] Doet iedere methode één samenhangende bewerking?
- [ ] Is validatie bij de invariant gebleven waar dat atomair nodig is?
- [ ] Zijn boolean control flags vervangen door duidelijke bewerkingen?

### Architectuur

- [ ] Volgen assemblies de toegestane dependencyrichting?
- [ ] Blijven Domain en Application vrij van Unity en vendor-SDK's?
- [ ] Zit externe toegang achter een consumer-owned port en gerichte adapter?
- [ ] Bevat Composition alle concrete bindingen?

### Namen en API

- [ ] Wordt `Soul` consequent gebruikt?
- [ ] Zijn namen specifiek, kort genoeg, doorzoekbaar en voorzien van units?
- [ ] Zijn visibility en mutable state zo beperkt mogelijk?
- [ ] Lekken geen vendor-DTO's of stringly typed contracts naar buiten?

### Waarden en strings

- [ ] Zijn alle domeinwaarden herleidbaar tot config, constants of serverstate?
- [ ] Staat spelertekst in Unity Localization?
- [ ] Staan technische strings in een domeinspecifieke catalogus?
- [ ] Zijn geen secrets, hardcoded IDs of verspreide raw strings toegevoegd?

### Fouten en async

- [ ] Zijn verwachte uitkomsten gemodelleerd zonder exceptionmisbruik?
- [ ] Worden exceptions niet ingeslikt of dubbel gelogd?
- [ ] Hebben langlopende operaties cancellation en timeouts?
- [ ] Is er geen blocking wait of ongecontroleerde fire-and-forget?
- [ ] Worden Unity APIs uitsluitend veilig op de main thread gebruikt?

### Afronding

- [ ] Compileren alle geraakte assemblies zonder nieuwe warnings?
- [ ] Slagen relevante tests?
- [ ] Zijn serialized references intact?
- [ ] Is geen dode, obsolete of uitgecommentarieerde code achtergebleven?
- [ ] Is ieder open productbesluit expliciet gemeld in plaats van ingevuld?
