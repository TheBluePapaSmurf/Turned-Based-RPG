# ADR-0003 — Mobile platform en input

- Status: Accepted
- Datum: 2026-07-31
- Bijgewerkt: 2026-08-01 voor Wave 1
- GDD: PLY-003, PLY-004, PLY-005, PLY-006, PLY-007, TEC-001
- Criteria: alle criteria van PLY-003 t/m PLY-007 en TEC-001

## Context

Soul Casters is mobile-first en landscape. Wave 0 moet input- en
platformcontracten bewijzen zonder al spelerbeweging of combat te bouwen.

## Besluit

- Productnaam is `Soul Casters`, company is `TheBluePapaSmurf` en Android/iOS
  application identifier is `com.thebluepapasmurf.soulcasters`.
- Android gebruikt minimum API 26, target API 36, ARM64 en IL2CPP. Vulkan is de
  primaire graphics API met OpenGL ES 3 als fallback.
- iOS gebruikt minimum iOS 15 en IL2CPP.
- Alleen beide landscapeoriëntaties zijn toegestaan. Portrait staat uit.
- De nieuwe Input System-backend is de enige actieve inputbackend.
- Typed action maps/contexten zijn `Campaign`, `Combat`, `UI`, `Dialogue`,
  `QTE` en `Blocked`. Wave 0 bewijst `Move`, `Interact`, `Confirm`, `Cancel` en
  `Pause`; latere actions worden pas met hun feature toegevoegd.
- Touch/Joystick Pack en toetsenbord/muis sturen dezelfde first-party
  `IInputActionSource`. Er zijn geen gamepad-, XR- of controllerbindings en geen
  controllerprompts.
- Wave 1 resolveert bij initialisatie exact één `InputControlMode`: `Desktop`
  of `Mobile`. `IInputControlModeResolver` gebruikt
  `UnityEngine.Device.Application.isMobilePlatform`, zodat Android- en
  iOS-players én een actieve Android/iOS Device Simulator `Mobile` kiezen;
  Windows Game View en desktopplayers kiezen `Desktop`.
- `FeneraxInputActionSource.Initialize(IInputContextService, InputControlMode)`
  is het enige initialisatiecontract. `Desktop` leest uitsluitend keyboard en
  mouse; `Mobile` uitsluitend de Fenerax-joystick en touchacties. Bronnen worden
  niet gemengd en er is geen last-used-device switching.
- De mobiele campaign-HUD gebruikt het vendorprefab `Fixed Joystick.prefab`,
  staat binnen de safe area en is alleen zichtbaar in `Mobile + Campaign`.
  De Wave-1-default voor de joystickdeadzone is `0,15`; touchdoelen zijn
  minimaal 48 logische Canvas-eenheden.
- Normale muisklikken blijven beschikbaar voor UI. Wanneer de pointer boven UI
  staat, mag dezelfde klik geen wereldinteractie activeren.
- `IInputContextService` arbitreert precies één actieve gameplaycontext en
  voorkomt dubbele input. `Blocked` verwerkt geen gameplayactie.
- Safe area, focus, pause/resume en scene-lifecycle lopen via eigen adapters.
  Contextwissel, focusverlies, pause en sceneovergang resetten vastgehouden
  input.

## Alternatieven

- Joystick Pack direct uit gameplay lezen: verworpen wegens AC-PLY-004-03.
- Legacy Input Manager naast Input System: verworpen wegens dubbele bronnen.
- Controllerbindings bewaren voor later: verworpen omdat controller buiten de
  huidige release-scope valt.
- Automatisch wisselen op basis van het laatst gebruikte apparaat: verworpen
  omdat dit gelijktijdige bronnen en niet-deterministische prompts introduceert.

## Gevolgen

Bootstrap blijft eigenaar van inputcontext en het enige EventSystem. Wave 1
gebruikt hetzelfde contract voor de speelbare campaign. Device-, safe-area- en
touchkwaliteit blijven target-player/manual gates; Editor-tests alleen zijn
onvoldoende. Controllerondersteuning blijft buiten scope.
