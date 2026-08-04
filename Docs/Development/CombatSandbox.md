# CombatSandbox

`Assets/_SoulCasters/Scenes/Development/CombatSandbox.unity` is de lokale,
standalone combat-authoringsscene. Zij start zonder Bootstrap of Campaign en
laadt de productie-`CombatShell` additief. UI-, camera-, animatie-, VFX- en
audioaanpassingen horen daarom in `CombatShell`; de sandbox toont diezelfde
wijzigingen bij de volgende Play Mode-start.

## Gebruiken

1. Open `CombatSandbox.unity` en selecteer de root `CombatSandbox`.
2. Kies in de Inspector een `SoulDataCombatContentSource` en een encounter uit
   `Content/WaveThree/Combat/Encounters`.
3. Stel desgewenst Soulcaster-element, initiële RNG-seed, oplopende retryseed
   en `Reopen After Return` in.
4. Druk Play. De teameditor toont alle Souls uit de gekozen contentbron en
   accepteert één tot vier deelnemers; de gekozen encounter levert het
   enemyteam en eventuele bossfases.
5. Gebruik muis/Enter voor normale selectie, spatie voor QTE, `P` voor Pause
   en Escape/rechtermuisknop voor Cancel.

Met `Reopen After Return` opent na Return direct een nieuwe lokale sessie in
dezelfde shell. Instellingen blijven alleen gedurende deze Play Mode-sessie in
memory. Victory, Defeat, Abandoned en Error worden niet naar repositories,
Easy Save of Supabase geschreven.

Een nieuwe Soul verschijnt wanneer zijn `SoulDataAsset` als roster-entry aan
de gekozen `SoulDataCombatContentSource` is toegevoegd. Een nieuwe enemy wordt
via een `SoulDataEncounterAsset` aan de encounter toegevoegd. De contentbron
en encounter worden bij iedere sandboxstart gevalideerd.

Nieuwe content wordt als volgt geauthord:

1. Voeg `skill.*.name` en `skill.*.description` toe aan `Souls_en` en
   `Souls_nl`.
2. Maak via `Create > Soul Casters > Content > Skill Data` één SkillData en
   configureer targeting, cooldown, QTE en de inline effecten.
3. Voeg `soul.*.name`, `soul.*.description` en `soul.*.lore` aan dezelfde
   tabellen toe.
4. Maak één SoulData, wijs de vaste skillslots en Evo 0-5 visuals toe en voeg
   haar als ally-roster-entry of enemy encounter-slot toe.
5. Opslaan synchroniseert `DesignerSoulCatalog` en `DesignerSkillCatalog`;
   dubbele technische IDs blokkeren deze synchronisatie.

## Portraits

Importeer een afbeelding als Unity Sprite (`Texture Type: Sprite (2D and UI)`).
Wijs deze vervolgens toe aan `Portrait` op het betreffende `SoulDataAsset` of
`SkillDataAsset`. Het Soulportrait wordt in de teamselectie en op
de combatant-HUD getoond; het skillportrait verschijnt op de actieknop. Deze
velden zijn optioneel: zonder Sprite blijft de bestaande tekstuele UI werken.

Portraits zijn uitsluitend presentatiedata. Ze worden niet in immutable
Combat-snapshots, accountdata, saves of Supabase-payloads opgenomen. De
CombatSandbox en productie-CombatShell gebruiken dezelfde resolver en tonen
daarom automatisch dezelfde toegewezen Sprites.

## Onderhoud

Gebruik `Soul Casters > Combat Sandbox > Validate Scene` om references en
release-builduitsluiting te controleren. `Rebuild Scene` hermaakt uitsluitend
de dunne sandboxlauncher en wijzigt `CombatShell` niet. De sandboxscene mag
nooit aan release-buildsettings worden toegevoegd.
