# Wave 2 — Damage Numbers Pro 4.55-audit

## Besluit

Damage Numbers Pro 4.55 is op 1 augustus 2026 statisch beoordeeld voor
`CMB-020` met Unity 6000.4.8f1, URP 17.4.0, Input System 1.19.0 en UGUI/TMP
2.0.0. Er is **geen vendorincompatibiliteit en geen stopconditie** gevonden.
De package mag uitsluitend via de project-owned combatadapter worden
geïntegreerd.

Dit is een voorwaardelijk geschiktheidsbesluit, geen runtimegoedkeuring.
`CMB-020` en zijn zeven criteria blijven `Deferred` totdat de actuele adapter,
het project-owned prefab, CombatShell, playerbuilds en representatieve
runtimechecks zijn bewezen.

## Beoordeelde grens

| Onderdeel | Uitkomst |
| --- | --- |
| Herkomst | `DamageNumbersPro.asmdef.meta` bevestigt Asset Store-product 186447, packageversie 4.55 en vendor-asmdef-GUID `8d9e84799a3968d4ba38c55892d14093`. |
| Vendorintegriteit | `git diff -- Assets/ThirdParty/DamageNumbersPro` was leeg; er is geen vendorbestand gewijzigd. |
| Platformimport | De package bevat C#-, prefab-, TMP- en shaderassets, maar geen `.dll`, `.aar`, `.so`, `.a`, `.framework`, `.bundle`, `.dylib` of `.jar`. Er is dus geen native binary/importfilter gevonden die Android of iOS vooraf blokkeert. |
| Vendor-asmdef | Geldig JSON, alle platformen, `allowUnsafeCode: false`, `autoReferenced: true` en een Input-System-version-define. TMP en Input System zijn herleidbaar; twee overige GUID-references konden met een statische metadatazoekactie niet worden benoemd. Bestaande compile-artifacts tonen geen vendorassemblyfout, maar de finale schone import/compile blijft beslissend. |
| Assemblygrens | Alleen `SoulCasters.Combat.Presentation.DamageNumbersPro` verwijst naar de vendor-GUID. Deze `autoReferenced: false`-adapterassembly verwijst uitsluitend naar de project-owned Presentation-assembly en DNP; Domain en Application kennen DNP niet. |
| Publieke API | DNP 4.55 biedt `Spawn(Vector3, float)`, `Spawn(Vector3, string)`, `SetColor(Color)`, `UpdateText()` en `DestroyDNP()`. De oude `Spawn(..., Color)`-overloads staan alleen in een uitgecommentarieerd “Removed Functions”-blok. De adapter gebruikt daarom de geldige twee-argumentenoverload gevolgd door `SetColor`; na actieve coalescing roept hij `UpdateText()` aan. |
| Begrenzing | De adapter gebruikt vaste arrays van maximaal `4 targets × 3 hits = 12`, coalescet of onderdrukt overflow, valideert `enablePooling`, `limitActiveInstances`, `poolSize == 12` en `maxActiveInstances == 12`, en houdt maximaal twaalf eigen live vendorinstances bij. |
| Additieve lifetime | DNP gebruikt statische registraties en `DontDestroyOnLoad` voor updater en pool. De adapter ruimt daarom alleen zijn eigen begrensd bijgehouden popups via `DestroyDNP()` op bij `Clear` en `OnDisable`; hij roept geen globale `ClearActive` aan. |
| Releasecontent | Geen van de zes DNP-demoscenes staat in `EditorBuildSettings`. De demo-prefabs zijn geen toegestane releaseconfiguratie en hebben bovendien standaard geen vereiste 12-instancepool. |
| URP/shaders | De package bevat één demo-only targetshader en een legacy TMP sprite-overlayshader. De normale meshpresentatie gebruikt TMP-assets. Statische inspectie vond geen harde URP-blokkade, maar kan correct materiaal, sorting, camera, occlusie en deviceweergave niet bewijzen. |

De vendorassembly bestaat in `Library/ScriptAssemblies` en eerdere
repositorybuildartifacts bevatten DNP-managed-stripped assemblies en IL2CPP
C++-output voor Android en iOS. Dat ondersteunt de vendorcompatibiliteit met
de vastgepinde editor, maar bewijst niet dat de nieuwe adapter of CombatShell
in de huidige werkboom compileert, rendert of correct opruimt.

## Tijdens de audit gecorrigeerd

De audit vond drie first-party integratiefouten; deze zijn zonder
vendorwijziging in de adapter gecorrigeerd:

- verwijderde drie-argumenten-`Spawn`-overloads waren aanvankelijk gebruikt;
- alleen `poolSize`, niet de afzonderlijke actieve-instancelimiet, was
  gevalideerd;
- actieve coalescing wijzigde het getal zonder DNP's publieke `UpdateText()`
  aan te roepen.

Daarnaast is cleanup geïsoleerd tot door Combat gespawnde handles en is de
globale livegrens first-party op twaalf afgedwongen. Dit voorkomt dat de
vendorqueue, die haar actieve limiet pas na fade-in bijwerkt, de projectgrens
stilzwijgend verruimt.

## Open bewijs en risico's

De volgende controles zijn verplicht vóór DNP als uitgevoerd bewijs voor
`CMB-020` kan gelden:

1. Een schone Unity-import en compile van de vendor-, Presentation- en
   adapterassembly zonder nieuwe errors of warnings. In deze audit was nog
   geen actuele `SoulCasters.Combat.Presentation.DamageNumbersPro.dll`
   beschikbaar.
2. Een project-owned popup-prefab met geldige TMP-font/materialreferences,
   een serialized adapterreference en exact de gevalideerde 12/12-poolconfig.
   Zo'n first-party prefab- of scenereference was tijdens de audit nog niet
   aanwezig; vendor-demoassets mogen niet rechtstreeks worden gebruikt.
3. Play Mode-tests voor damage, crit, heal, shield en gelokaliseerde labels;
   actuele tekst en kleur na coalescing; nul/ongeldige input; dertien of meer
   gelijktijdige events; meerdere snelle frames; en afwezigheid van
   onbeperkte instanties of exceptions.
4. Retry, `Clear`, disable en additive CombatShell-unload moeten aantonen dat
   geen actieve popup in Campaign achterblijft en dat geen popup van een
   andere toekomstige DNP-consument wordt verwijderd.
5. URP-renderchecks met de echte Combatcamera moeten sorting, leesbaarheid,
   `Camera.main`, maximaal één gameplaycamera/listener, pause, combatsnelheid,
   target-/skill-/QTE-occlusie en ontbrekende-materiaalfallbacks dekken.
6. Windows-, Android ARM64 IL2CPP- en iOS-export moeten opnieuw worden gebouwd.
   Android/iOS-deviceweergave, GC, piekbelasting en pooling blijven apart
   performancebewijs.

Een vendorcompilefout, niet-oplosbare URP-renderfout binnen de bestaande
projectadapter/prefabgrens, of platformbuildfout die aantoonbaar uit DNP 4.55
komt, heropent de stopconditie en vereist een projecteigenaarbesluit. Geen van
die situaties is in deze statische audit aangetroffen.

## Reproduceerbare statische ankers

| Artifact | SHA-256 op auditsnapshot |
| --- | --- |
| `Assets/ThirdParty/DamageNumbersPro/DamageNumbersPro.asmdef` | `DDCB0A1B222437D1C4239820792E1CC4D1A21C25BDF02736A9EE1F73F0548EDA` |
| `Assets/ThirdParty/DamageNumbersPro/DamageNumbersPro.asmdef.meta` | `60B3F953CDEDD595ADF21EA9A465C6445ACE0F60651D9B2D287AE3E4B732181F` |
| `Assets/ThirdParty/DamageNumbersPro/Scripts/Internal/DamageNumber.cs` | `D3F950BD9F17F0F0A53A94DAC1DCF827CD844C1460C4787EAAA9662B54DCCECA` |
| `Assets/_SoulCasters/Runtime/Combat/Presentation/DamageNumbersPro/DamageNumbersProCombatNumberAdapter.cs` | `A3869C282A24D975C079B39FA0AFD402466F3859AA307A45BBFC71FF16A029A3` |
| `Assets/_SoulCasters/Runtime/Combat/Presentation/DamageNumbersPro/SoulCasters.Combat.Presentation.DamageNumbersPro.asmdef` | `CF215BCC4DFEE2D689F160384E3F6E109D117A0108952730FC06C242B1FB54BD` |
