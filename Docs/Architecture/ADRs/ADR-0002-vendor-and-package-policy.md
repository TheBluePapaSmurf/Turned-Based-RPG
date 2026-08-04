# ADR-0002 — Vendor- en packagebeleid

- Status: Accepted
- Datum: 2026-07-31
- GDD: TEC-011, TEC-001, SAV-001, TEC-010
- Criteria: AC-TEC-011-04 t/m 08, AC-TEC-001-03, AC-SAV-001-01 t/m 07

## Context

Wave 0 heeft Easy Save 3, Joystick Pack, lokalisatie, JSON en project-scoped
Supabase-tooling nodig. De repository bevat daarnaast schoon geïmporteerde
vendorproducten die pas in latere waves functioneel worden gebruikt.

## Besluit

- Iedere vendor/import krijgt versie, bron, licentiestatus, dependencies,
  lokale configuratie en adaptereigenaar in het importregister.
- Wave 0 activeert Easy Save 3 `3.5.27` via de meegeleverde asmdefworkflow en
  Joystick Pack `2.1` via project-owned runtime/editor-asmdefs. First-party code
  benadert beide uitsluitend via gerichte adapters.
- Damage Numbers Pro `4.55`, Dialogue System `2.2.73.2` en Quest Machine
  `1.2.73` blijven dormant totdat hun eigen feature, adapter en assemblyaudit
  bestaan.
- `Assets/Editor Default Resources/` en `Assets/Gizmos/` blijven vendor-owned,
  maar staan als noodzakelijke uitzondering direct onder `Assets/` omdat Unity
  deze namen daar resolveert.
- Unity Localization `1.5.12` en Unity Newtonsoft JSON `3.2.2` worden gepind.
  Addressables is alleen toegestaan als transitieve Localization-dependency en
  laadt geen game-assets zonder nieuw besluit.
- Microsoft.Unity.Analyzers `1.26.0` geldt alleen voor first-party code.
- Supabase CLI `2.110.0` is een project-scoped devdependency.
- Supabase C# `1.4.0` wordt alleen geadopteerd na foutloze Editor-, Android
  ARM64 IL2CPP- en iOS-compilatie plus stagingroundtrip en lifecyclecontrole.
  Zolang die poort niet aantoonbaar groen is, implementeert een dunne
  `UnityWebRequest`-adapter dezelfde project-owned interfaces en worden geen
  SDK-binaries opgenomen.
- UniTask, een DI-container en andere frameworks worden niet toegevoegd.

## Alternatieven

- Vendorcalls uit gameplay/UI: verworpen wegens coupling en ontestbare
  authoritygrenzen.
- Community-Supabase-SDK zonder mobiele poort: verworpen wegens IL2CPP- en
  lifecycle-risico.
- Een tweede JSON-, database- of asyncframework: niet nodig.

## Gevolgen

Package- en vendorupdates zijn afzonderlijke, reviewbare wijzigingen. Demos en
examples worden alleen verwijderd nadat references en builds aantonen dat zij
niet nodig zijn; licenties en vereiste runtime-resources blijven behouden.

