===============================================================================
SKILL LEVELING SYSTEM - QUICK START GUIDE
===============================================================================

OVERZICHT
---------
Skills kunnen nu geleveld worden met soul fragments van het bijbehorende monster.
Elke skill heeft een owner monster en kan geüpgraded worden voor bonussen.

CONFIGURATIE (in SkillData Inspector)
--------------------------------------

1. SKILL LEVELING HEADER
   - ownerMonsterId: Wordt AUTOMATISCH ingesteld door MonsterData
   
2. UPGRADE REQUIREMENT
   - baseSoulFragmentCost: Aantal fragments voor eerste upgrade (standaard: 40)
   - costScaling: Multiplier per level (standaard: 1.5)
   - maxLevel: Maximum skill level (standaard: 5)

3. LEVEL BONUS
   - scalingMultiplierIncrease: Damage/healing boost per level (bijv. 0.15 = +15%)
   - energyCostReduction: Energy cost reductie per level (0-5)
   - turnDurationIncrease: Extra turns per level (0-3)
   - effectChanceIncrease: Extra chance % per level (0-20)

AUTOMATISCHE OWNER TOEWIJZING
------------------------------
Wanneer je een skill toevoegt aan een MonsterData:
1. Open het MonsterData asset in Inspector
2. Wijs de skill toe aan Passive/Basic/Normal/Special slot
3. Unity zal automatisch de ownerMonsterId instellen
4. De skill is nu klaar voor upgrades!

UPGRADE KOSTEN FORMULE
-----------------------
Cost = baseSoulFragmentCost * (costScaling ^ (CurrentLevel - 1))

Voorbeeld met base=40 en scaling=1.5:
Level 1 → 2: 40 fragments
Level 2 → 3: 60 fragments  
Level 3 → 4: 90 fragments
Level 4 → 5: 135 fragments

GEBRUIK IN CODE
---------------

1. UPGRADE EEN SKILL
   using Soulcast.Combat.Systems;
   
   SkillUpgradeManager.Instance.UpgradeSkill(skillData);

2. CHECK OF UPGRADE MOGELIJK IS
   bool canUpgrade = SkillUpgradeManager.Instance.CanUpgradeSkill(skillData);

3. KRIJG SKILL LEVEL
   int level = SkillUpgradeManager.Instance.GetSkillLevel(skillData);

4. KRIJG UPGRADE INFO
   SkillUpgradeInfo info = SkillUpgradeManager.Instance.GetUpgradeInfo(skillData);
   Debug.Log($"Level: {info.currentLevel}/{info.maxLevel}");
   Debug.Log($"Cost: {info.upgradeCost} fragments");
   Debug.Log($"Available: {info.availableFragments} fragments");

5. KRIJG LEVELED EFFECTS (voor combat)
   using Soulcast.Combat.Utilities;
   
   List<SkillEffect> effects = SkillLevelUtility.GetLeveledEffects(skill);
   int energyCost = SkillLevelUtility.GetLeveledEnergyCost(skill);

UI COMPONENT
------------
Gebruik SkillUpgradeUI component voor een ready-to-use upgrade interface:

1. Voeg SkillUpgradeUI component toe aan een GameObject
2. Wijs UI elementen toe (buttons, texts, etc.)
3. Roep SetSkill(skillData) aan om een skill te selecteren
4. Component handelt de rest automatisch af via events

EVENTS
------
Subscribe op events voor UI updates:

SkillUpgradeManager.OnSkillUpgraded += (skill, newLevel) => 
{
    Debug.Log($"{skill.SkillName} is now level {newLevel}!");
};

SkillUpgradeManager.OnSkillUpgradeFailed += (skill, reason) => 
{
    Debug.LogWarning($"Upgrade failed: {reason}");
};

InventoryManager.OnSkillUpgraded += (skillId, newLevel) => 
{
    // Update inventory UI
};

VOORBEELD CONFIGURATIES
------------------------

DAMAGE SKILL (Savage Cleave):
  Upgrade Requirement:
    baseSoulFragmentCost: 40
    costScaling: 1.5
    maxLevel: 5
  
  Level Bonus:
    scalingMultiplierIncrease: 0.15  (+15% damage per level)
    energyCostReduction: 0
    turnDurationIncrease: 0
    effectChanceIncrease: 0

BUFF/DEBUFF SKILL:
  Upgrade Requirement:
    baseSoulFragmentCost: 40
    costScaling: 1.5
    maxLevel: 5
  
  Level Bonus:
    scalingMultiplierIncrease: 0.1   (+10% effect per level)
    energyCostReduction: 1           (-1 energy per level)
    turnDurationIncrease: 1          (+1 turn per level)
    effectChanceIncrease: 5          (+5% chance per level)

HEALING SKILL:
  Upgrade Requirement:
    baseSoulFragmentCost: 30
    costScaling: 1.4
    maxLevel: 5
  
  Level Bonus:
    scalingMultiplierIncrease: 0.12  (+12% healing per level)
    energyCostReduction: 0
    turnDurationIncrease: 0
    effectChanceIncrease: 0

SAVE SYSTEM
-----------
Skill levels worden automatisch opgeslagen in InventoryData.
Geen extra configuratie nodig!

TROUBLESHOOTING
---------------

Q: Skill heeft geen ownerMonsterId?
A: Open het MonsterData asset in Inspector, Unity zal auto-assign uitvoeren.

Q: Upgrade kost 0 fragments?
A: Skill is waarschijnlijk al op max level. Check met CanUpgrade().

Q: Level bonussen werken niet in combat?
A: Gebruik SkillLevelUtility.GetLeveledEffects() in plaats van skill.Effects.

===============================================================================
CREATED FILES
===============================================================================

Scripts:
  /Assets/00 Soulcast/Scripts/Combat/Data/SkillData.cs (UPDATED)
  /Assets/00 Soulcast/Scripts/Combat/Data/MonsterData.cs (UPDATED)
  /Assets/00 Soulcast/Scripts/Inventory/Data/InventoryData.cs (UPDATED)
  /Assets/00 Soulcast/Scripts/Inventory/Core/InventoryManager.cs (UPDATED)
  /Assets/00 Soulcast/Scripts/Combat/Systems/SkillUpgradeManager.cs (NEW)
  /Assets/00 Soulcast/Scripts/Combat/Utilities/SkillLevelUtility.cs (NEW)
  /Assets/00 Soulcast/Scripts/UI/SkillUpgradeUI.cs (NEW)

===============================================================================
