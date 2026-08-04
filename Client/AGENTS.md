# Unity-clientregels — Soul Casters

Deze instructies gelden voor het volledige Unity-project onder `Client/`.
Lees daarnaast de root-`AGENTS.md` en, wanneer van toepassing, de
`AGENTS.md` in `Assets/SoulCasters/Runtime/` of `Assets/SoulCasters/Editor/`.
Een dieper bestand vult deze regels aan en mag ze niet versoepelen.

## Vaste projectkeuzes

- Gebruik uitsluitend Unity **6000.4.8f1**.
- Ontwerp mobile-first voor Android en iOS in landscape.
- De game gebruikt een vaste camera en een virtuele joystick. Toetsenbord en
  muis worden ondersteund; controllerondersteuning valt buiten de scope.
- `Client/` is alleen de Unity-client. Plaats hier geen SQL, migrations,
  serversecrets of backendbusinesslogica.
- Dit is een nieuw, schoon Unity-project. Het oude project is uitsluitend een
  referentiebron; kopieer nooit complete legacy-mappen, packages of systemen.

Lees voor structurele Unity-wijzigingen
`Docs/Architecture/UnityArchitecture.md`. Lees daarnaast de relevante
documenten onder `Docs/Standards/`.

## Project- en assetgrenzen

- First-party code en content staan onder `Assets/SoulCasters/`. Alleen een
  expliciet goedgekeurd embedded UPM-package mag onder `Packages/` staan; leg
  daarvoor eigen scoped instructies vast of verklaar schriftelijk welke
  Runtime- en Editor-regels van toepassing blijven.
- Ongewijzigde assets van leveranciers staan onder
  `Assets/ThirdParty/<Vendor>/<Product>/`, tenzij de leverancier een vaste
  importlocatie vereist.
- Eigen code roept een externe SDK uitsluitend aan via een first-party adapter.
- Beperk geïmporteerde plugin-DLL's tot de werkelijk ondersteunde platformen.
  Schakel `Auto Referenced` uit wanneer dit veilig kan en laat uitsluitend de
  adapter-assembly de DLL via `Override References` refereren.
- Wijzig, verplaats, hernoem of formatteer vendorbestanden niet.
- Voeg alleen mappen toe die werkelijk worden gebruikt. Commit geen lege
  Unity-mappen met alleen een `.meta`.
- Verplaats en hernoem assets in Unity en behoud het bijbehorende
  `.meta`-bestand en de GUID.
- Regenereer geen `.meta` om een kapotte reference te verbergen.
- Generated output van een tool staat fysiek los van handgemaakte broncontent.
- `Sandbox/`-content en testscenes mogen nooit in release-Build Profiles of
  productie-Addressablesgroepen terechtkomen.

## Assemblies en packages

- Alle first-party productiecode valt onder doelgerichte `.asmdef`-bestanden.
  First-party code in `Assembly-CSharp` of `Assembly-CSharp-Editor` is
  verboden.
- Gebruik `SoulCasters.<Module>[.<Layer>]` als assemblynaam en Root Namespace.
- Gebruik GUID-referenties tussen first-party asmdefs.
- Iedere assemblyreference moet noodzakelijk zijn; cycli zijn verboden.
- Runtimeassemblies refereren nooit een Editor-assembly.
- Tests staan in afzonderlijke Edit Mode- en Play Mode-testassemblies.
- Een package, Asset Store-asset, renderpipeline, Player Setting, Build Profile
  of Unity-versie mag alleen na expliciete toestemming worden toegevoegd,
  verwijderd of gewijzigd.
- Commit `Packages/manifest.json`, `Packages/packages-lock.json` en
  `ProjectSettings/`. Bewerk `packages-lock.json` niet handmatig.

## Scenes, prefabs en builds

- Gebruik één expliciete Bootstrap-scene als eerste scene. Daar bevindt zich de
  composition root voor persistente clientservices.
- Verspreid geen losse `DontDestroyOnLoad`-managers over scenes.
- Een persistent object heeft één gedocumenteerde eigenaar en lifetime.
- Directe serialized references tussen verschillende scenes zijn verboden.
- Een gameplay-scene-set is zelfstandig en schoon laadbaar via de scene-loader.
- Gebruik prefabs en nested prefabs voor herbruikbare objectstructuren. Een
  prefab mag niet afhankelijk zijn van een verborgen sceneobject.
- Splits grote gebieden alleen additief wanneer dit streaming, samenwerking of
  onderhoud aantoonbaar verbetert. Leg laadvolgorde en handle-eigenaarschap vast.
- Houd versioned Build Profiles voor Android Development, Android Release,
  iOS Development en iOS Release bij.
- Een releaseprofiel bevat Bootstrap exact eenmaal en als eerste scene, en
  bevat geen sandbox-, debug- of testscene.

## Asset loading

- Gebruik serialized references voor vaste, altijd aanwezige dependencies.
- Gebruik geen stringpaden wanneer een typed of serialized reference mogelijk
  is.
- Maak geen nieuwe `Resources`-map zonder goedgekeurde, gedocumenteerde reden.
- Gebruik Addressables alleen wanneer lifecycle, delivery, laadtijd,
  geheugengebruik of profiling dit rechtvaardigt.
- Iedere geladen scene- of assethandle heeft één eigenaar en wordt exact
  eenmaal gereleased of unloaded.
- Neem een asset niet tegelijk direct én via Addressables of een assetbundle op
  in de Player-build.

## Verificatie

- Koppel iedere featurewijziging aan de relevante GDD-feature en
  acceptatiecriteria.
- Gebruik Edit Mode-tests voor pure spelregels en Application-use-cases.
- Gebruik Play Mode-tests voor scenes, lifecycle, physics, input, UI en
  framegebonden gedrag.
- Test platformafhankelijk gedrag in een target-player waar nodig.
- Test representatieve telefoon- en tabletverhoudingen, safe areas, cutouts en
  Canvas-scaling. Interactieve bediening heeft bruikbare touch targets en mag
  niet uitsluitend van hover of muisinvoer afhangen.
- Compileer alle geraakte assemblies zonder nieuwe warnings.
- Controleer gewijzigde scenes, prefabs en ScriptableObjects op ontbrekende
  references en Missing Scripts.
- Profileer gewijzigde hot paths in een Development Build op een
  representatief mobiel apparaat.
- Rapporteer uitgevoerde tests, niet-uitgevoerde controles en resterende
  risico's.

## Versiebeheer

- Gebruik Visible Meta Files en Force Text asset serialization.
- Gebruik UnityYAMLMerge voor scenes en prefabs.
- Commit `Assets/`, `Packages/` en `ProjectSettings/`, inclusief `.meta`.
- Commit geen `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/` of lokale
  builds.
- Combineer geen Unity-upgrade, package-update of brede reserialisatie met een
  gewone featurewijziging.
- Behoud standaard Reload Domain en Reload Scene. Uitschakelen vereist
  expliciete resetlogica, tests en toestemming.
