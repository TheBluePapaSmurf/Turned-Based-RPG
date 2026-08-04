# Unity Editor-regels — Soul Casters

Deze instructies gelden voor first-party Unity Editor-tools, custom inspectors,
validators, importers en migratiehulpmiddelen onder deze map. Lees eerst de
rootregels, `Client/AGENTS.md`, `Docs/Architecture/UnityArchitecture.md` en bij
een migratie `Docs/Architecture/LegacyMigration.md`.

## Grens tussen Editor en Runtime

- Editorcode staat in een Editor-only `.asmdef` met
  `Include Platforms: Editor`.
- Editorcode mag `UnityEditor` gebruiken; runtimeassemblies mogen de
  Editor-assembly nooit refereren.
- Een Editor-assembly referereert alleen de specifieke runtime authoring-API
  die de tool werkelijk nodig heeft.
- Plaats gameplayregels, savelogica, accountlogica en noodzakelijke
  Player-functionaliteit nooit in Editorcode.
- Deel logica met runtime alleen als pure, dependencyvrije code in een passende
  runtimeassembly. Gebruik geen duplicaat van dezelfde regel.
- Een editorvenster, inspector of menu-item roept Supabase, aankopen of
  productiedata nooit aan.

## Verantwoordelijkheid en ontwerp

- Iedere tool heeft één duidelijke authoring-, validatie-, import- of
  migratietaak.
- Houd `EditorWindow`, `CustomEditor` en `PropertyDrawer` dun. Verplaats
  analyse en transformaties naar testbare services.
- Scheid selectie/input, validatie, mutatie en rapportage wanneer dit
  onafhankelijke verantwoordelijkheden zijn.
- Gebruik concrete, korte namen zoals `AreaSceneValidator`,
  `SoulDefinitionInspector` en `TileWorldBuilder`.
- Gebruik geen brede `EditorManager`, `ToolUtils` of globale mutable
  editorstate.
- Gedeelde labels en menu-paden staan in domeinspecifieke catalogi zoals
  `WorldEditorLabels`; maak geen globale strings-God-class.
- Onverklaarde numerieke waarden zijn verboden. Configureer
  toolinstellingen via een klein settingsasset of benoemde constants.

## Veilige assetbewerking

- Gebruik `SerializedObject` en `SerializedProperty` voor serialized
  inspectordata waar passend.
- Ondersteun multi-object editing of schakel het expliciet en zichtbaar uit.
- Registreer gebruikersmutaties met `Undo` voordat data verandert.
- Markeer gewijzigde scenes en assets correct als dirty.
- Gebruik `AssetDatabase`, `PrefabUtility` en scene-API's in plaats van
  willekeurige filesystemwijzigingen aan Unity-assets.
- Verplaats of hernoem een asset via Unity zodat `.meta` en GUID behouden
  blijven.
- Overschrijf handgemaakte content nooit zonder preview, expliciete
  bevestiging en herstelpad.
- Destructieve bulkacties tonen vooraf het exacte bereik en resultaat. Bied
  waar haalbaar een dry run aan.
- Een bulkbewerking is deterministisch, herhaalbaar of detecteert dat zij al is
  uitgevoerd.
- Sla geen secrets, tokens of productioncredentials op in `EditorPrefs`,
  ScriptableObjects of projectbestanden.

## Responsiviteit en lifecycle

- Voer geen zware scene- of projectscan uit in `OnGUI`, `OnInspectorGUI`,
  `OnValidate`, een property getter of iedere Editor-update.
- Cache scanresultaten alleen met een duidelijke invalidatiestrategie.
- Langdurig werk toont voortgang, ondersteunt annuleren waar haalbaar en ruimt
  tijdelijke state altijd op.
- Gebruik `InitializeOnLoad` en automatische asset-postprocessing alleen bij
  aantoonbare noodzaak; documenteer de trigger, kosten en re-entrybeveiliging.
- Voorkom recursieve import-, refresh- en save-loops.
- Een tool laat Selection, actieve scene en open prefabstage in een geldige
  toestand achter.
- Een fout meldt assetpad, objectcontext en herstelactie. Slik exceptions niet
  in.

## Validators en migraties

- Validators zijn read-only, deterministisch en geschikt voor batch mode.
- Een validator rapporteert concrete assetpaden, severity en hersteladvies.
- Validatie mag geen stilzwijgende reparatie uitvoeren.
- Een autofix is een aparte, expliciete actie met Undo of herstelpad.
- Controleer onder meer Missing Scripts, ontbrekende serialized references,
  ongeldige scene-sets, dubbele stabiele IDs, releaseprofielen en ongewenste
  Sandbox-content.
- Behandel class-, namespace-, field- en assemblyrenames van serialized
  Unity-types als datamigraties.
- Gebruik `[FormerlySerializedAs]` of `[MovedFrom]` wanneer dat voldoende is.
  Gebruik anders een doelgericht, tijdelijk Editor-migratiescript.
- Een migratietool heeft een taak-ID, ondersteunde bronversie,
  preconditions, verificatie en geplande verwijdering.
- Verwijder een eenmalige migratietool nadat alle assets zijn gemigreerd,
  gere-serialized, gevalideerd en gecommit.

## Tile-world builder

- Houd de authored tile-world builder gescheiden van campaign-runtimelogica.
- Brondata, previewdata en generated output hebben verschillende locaties en
  duidelijke eigenaars.
- Generatie is deterministisch bij gelijke input en toolversie.
- Valideer tilecompatibiliteit, bounds, referenties en outputlocatie vóór
  schrijven.
- Laat de gebruiker de diff of samenvatting zien vóór bestaande output wordt
  vervangen.
- Maak er alleen een embedded UPM-package van wanneer de tool een zelfstandige
  lifecycle, hergebruik- of distributiegrens heeft.

## Tests en afronding

- Test pure transformaties en validators met snelle Edit Mode-tests.
- Test assetmutaties met tijdelijke testassets; raak geen productiecontent aan.
- Voeg regressietests toe voor een gerepareerde editorbug wanneer praktisch.
- Test kritieke tools in batch mode wanneer CI ze gebruikt.
- Controleer na assetmutaties scenes, prefabs, ScriptableObjects en
  Addressables op ontbrekende references.
- Profileer een trage tool met de Editor Profiler voordat complexe caching of
  parallelisatie wordt toegevoegd.
- Een tool is pas klaar wanneer Undo/herstel, foutmeldingen, validatie en
  documentatie passen bij het mutatierisico.

