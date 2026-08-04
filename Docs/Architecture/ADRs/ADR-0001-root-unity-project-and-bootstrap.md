# ADR-0001 — Root-Unityproject, assemblies en Bootstrap

- Status: Accepted
- Datum: 2026-07-31
- GDD: TEC-011, PLY-001, PLY-002
- Criteria: AC-TEC-011-01 t/m 10, AC-PLY-001-03, AC-PLY-002-05

## Context

De repository bevat het nieuw aangemaakte Unity 6000.4.8f1-project op rootniveau.
De oorspronkelijke architectuurdocumenten beschreven nog een toekomstig
`Client/`-subproject. De projecteigenaar heeft voor Wave 0 expliciet gekozen om
het bestaande schone rootproject te behouden en first-party werk onder
`Assets/_SoulCasters/` te plaatsen.

## Besluit

- `Assets/`, `Packages/` en `ProjectSettings/` op repositoryroot vormen het
  enige actieve Unity-project.
- First-party code en content staan onder `Assets/_SoulCasters/`; leveranciers
  staan onder `Assets/ThirdParty/`, behoudens gedocumenteerde speciale
  Unity-rootmappen.
- Eén `Bootstrap`-scene is buildindex 0 en bevat de zichtbare composition root.
- Startup valideert configuratie, bouwt expliciete services, start account- en
  syncorchestratie en beheert cancellation/disposal. Er is geen service locator,
  globale eventbus of verborgen startup-singleton.
- Domain- en Application-assemblies hebben `No Engine References`. Unity-,
  vendor- en platformtypes blijven in Presentation/Infrastructure/Composition.
- Bounded contexts staan direct onder `Runtime/<Feature>/`; lege laagmappen
  worden niet vooruit aangemaakt. De gedeelde Bootstrap-view staat in
  `Runtime/Presentation/` en wordt uitsluitend vanuit Composition gekoppeld.
- First-party productiecode komt niet in predefined assemblies. First-party
  asmdefs refereren elkaar via GUID.

## Alternatieven

- Het Unity-project alsnog naar `Client/` verplaatsen: verworpen omdat dit de
  reeds schoon geïmporteerde assets, GUIDs en projectinstellingen onnodig
  riskeert.
- Eén brede runtimeassembly: verworpen omdat provider- en Unity-grenzen dan niet
  compile-time afdwingbaar zijn.
- Een DI-container: niet nodig voor de kleine Wave-0-composition root.

## Gevolgen en migratie

Documentatie en instructieketens gebruiken voortaan rootpaden. De bestaande
templatescene wordt vervangen door Bootstrap. Latere modules worden alleen
toegevoegd wanneer een concrete contract- of compilegrens bestaat. Het oude
project wordt geen dependency, submodule of buildinput.
