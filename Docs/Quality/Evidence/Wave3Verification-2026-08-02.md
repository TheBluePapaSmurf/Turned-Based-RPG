# Wave 3 verification — 2026-08-02

## Oplevergrens

Deze verificatie hoort bij de lokale Wave-3-implementatie van Souls,
summoning, progression, Gems, campaignrewards en SoulHub. Op verzoek zijn geen
Windows-, Android- of iOS-builds uitgevoerd. Er is niets naar staging of
productie gedeployed.

## Bewezen in deze werkruimte

- Unity 6000.4.8f1 importeerde en compileerde alle geraakte first-party
  assemblies zonder compileerfout tijdens de content- en scenevalidaties.
- De Wave-2-combatcontent en de Wave-3-SoulHub zijn opnieuw gegenereerd. De
  builders rapporteerden respectievelijk
  `WAVE_TWO_COMBAT_BUILD_SUCCEEDED` en
  `WAVE_THREE_SOUL_HUB_BUILD_SUCCEEDED`.
- De Wave-3-contentvalidator rapporteerde
  `WAVE_THREE_CONTENT_VALIDATION_SUCCEEDED`; de SoulHub-validator rapporteerde
  `WAVE_THREE_SOUL_HUB_VALIDATION_SUCCEEDED`.
- De buildscenevolgorde bevat exact zeven scenes: Bootstrap,
  CharacterCreator, CampaignShell, PrototypeArea01, PrototypeArea02Stub,
  CombatShell en SoulHub.
- Het gegenereerde Wave-3-catalogusmanifest heeft SHA-256
  `36e6cacc8931a3995513e9522a5d96783b1a408b83957a6f26c220d2ef865dff`.
  Dezelfde digest is vastgepind in de lokale catalogusmigration.
- Een schone lokale Supabase-reset slaagde. pgTAP slaagde met **319/319** en
  `supabase db lint` rapporteerde geen fouten.
- De Deno Function-suite slaagde vóór de laatste manifestpin met **69/69**.
  Na die run wijzigde geen TypeScript; alleen de SQL-manifestliteral werd aan
  de reeds gevalideerde gegenereerde digest gelijkgemaakt.
- De GDD v1.2 doorstond structurele DOCX-QA: 5.441 paragrafen, 233 tabellen en
  één sectie. Visuele rendering was lokaal niet beschikbaar omdat LibreOffice
  ontbreekt.

## Beperkingen en open bewijs

- De afsluitende volledige Unity Edit Mode-run kwam niet tot NUnit: de
  third-party hook `Unity.PerformanceTesting.Editor.TestRunBuilder` bleef in
  `IPrebuildSetup` hangen. Na 333 seconden is alleen het bijbehorende headless
  Unity-proces beëindigd; er was geen test-XML en er was nog geen projecttest
  gestart. Dit is geen geslaagde of gefaalde projecttestrun.
- Eerdere gerichte runs waren groen: Wave-3 core 58/58, Gemhandlers 10/10,
  Combat 62/62, skillgrade 4/4 en SoulHub 6/6. Zij vervangen niet het
  ontbrekende afsluitende volledige Edit/Play Mode-bewijs.
- Gegenereerde content, lokalisatie en buildconfiguratie waren byte-stabiel bij
  herhaling. Unity herschreef bij volledige sceneregeneratie interne object-
  file-ID's in Bootstrap, CampaignShell en SoulHub; de structurele validators
  bleven groen. Daarom wordt geen byte-idempotentieclaim voor scenes gedaan.
- Play Mode-, focus-, lifecycle-, device-, performance-, staging- en
  concurrencybewijs moet nog handmatig of in een geschikte runneromgeving
  worden vastgelegd. De 317 Wave-3-criteria blijven daarom `Deferred`.

## Conclusie

De lokale slice is compileerbaar, gegenereerd, structureel gevalideerd en de
lokale backend is gemigreerd en getest. De projecteigenaar kan nu vanuit de
Bootstrap-scene de permanente-accountflow en SoulHub/Combat-koppeling in Unity
Play Mode controleren. Criteria worden pas naar `Pass` gepromoveerd nadat het
ontbrekende criteriumspecifieke bewijs duurzaam is vastgelegd.
