using UnityEngine;
using Soulcast.CharacterCustomization;

namespace Soulcast.Combat.Data
{
    public static class PlayerMonsterFactory
    {
        public static MonsterData CreatePlayerMonsterData(
            string playerName,
            CharacterAppearanceData appearance,
            ElementData element,
            MonsterRole role,
            int baseStars = 2)
        {
            MonsterData playerMonster = ScriptableObject.CreateInstance<MonsterData>();

            SetPrivateField(playerMonster, "monsterId", $"PLAYER_{System.Guid.NewGuid().ToString().ToUpper().Replace("-", "")}");
            SetPrivateField(playerMonster, "monsterName", playerName);
            SetPrivateField(playerMonster, "element", element);
            SetPrivateField(playerMonster, "role", role);
            SetPrivateField(playerMonster, "description", $"{playerName}, Soul Caster van {element.ElementName}");
            SetPrivateField(playerMonster, "baseStars", Mathf.Clamp(baseStars, 1, 6));

            BaseStats generatedStats = MonsterStatGenerator.GenerateStatsForRole(role, baseStars);
            SetPrivateField(playerMonster, "baseStats", generatedStats);

            SetPrivateField(playerMonster, "levelScalingFactor", GameConstants.Scaling.DefaultLevelScalingFactor);
            SetPrivateField(playerMonster, "starScalingFactor", GameConstants.Scaling.DefaultStarScalingFactor);
            SetPrivateField(playerMonster, "maxEnergy", GameConstants.Energy.DefaultMaxEnergy);
            SetPrivateField(playerMonster, "energyRegenPerTurn", GameConstants.Energy.DefaultRegenPerTurn);

            Debug.Log($"[PlayerMonsterFactory] Created player monster: {playerName} ({role}, {element.ElementName}, {baseStars}★)");
            return playerMonster;
        }

        public static void AssignPlayerSkills(MonsterData playerMonster, SkillData passive, SkillData basic, SkillData normal, SkillData special, CombatStyle combatStyle)
        {
            if (passive != null)
            {
                if (passive.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "passiveSkill", passive);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Passive skill '{passive.SkillName}' is not compatible with {combatStyle}");
            }

            if (basic != null)
            {
                if (basic.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "basicSkill", basic);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Basic skill '{basic.SkillName}' is not compatible with {combatStyle}");
            }

            if (normal != null)
            {
                if (normal.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "normalSkill", normal);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Normal skill '{normal.SkillName}' is not compatible with {combatStyle}");
            }

            if (special != null)
            {
                if (special.IsCompatibleWithCombatStyle(combatStyle))
                    SetPrivateField(playerMonster, "specialSkill", special);
                else
                    Debug.LogWarning($"[PlayerMonsterFactory] Special skill '{special.SkillName}' is not compatible with {combatStyle}");
            }

            Debug.Log($"[PlayerMonsterFactory] Assigned validated skills to {playerMonster.MonsterName}");
        }
        
        public static void AssignSkillsByCombatStyle(MonsterData playerMonster, CombatStyle combatStyle, CombatStyleSkillSet skillSet)
        {
            if (skillSet == null)
            {
                Debug.LogWarning("[PlayerMonsterFactory] CombatStyleSkillSet is null, cannot assign skills");
                return;
            }
            
            SkillSet skills = skillSet.GetSkillSetForCombatStyle(combatStyle);
            if (skills != null)
            {
                AssignPlayerSkills(playerMonster, skills.passiveSkill, skills.basicSkill, skills.normalSkill, skills.specialSkill, combatStyle);
                Debug.Log($"[PlayerMonsterFactory] Assigned {combatStyle} skill set to {playerMonster.MonsterName}");
            }
            else
            {
                Debug.LogWarning($"[PlayerMonsterFactory] No skill set found for combat style: {combatStyle}");
            }
        }

        public static void AssignPlayerVisuals(MonsterData playerMonster, Sprite portrait, GameObject modelPrefab, RuntimeAnimatorController animator)
        {
            if (portrait != null) SetPrivateField(playerMonster, "portrait", portrait);
            if (modelPrefab != null) SetPrivateField(playerMonster, "modelPrefab", modelPrefab);
            if (animator != null) SetPrivateField(playerMonster, "animatorController", animator);
        }

        private static void SetPrivateField<T>(object obj, string fieldName, T value)
        {
            var field = obj.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(obj, value);
            }
            else
            {
                Debug.LogWarning($"[PlayerMonsterFactory] Could not find field: {fieldName}");
            }
        }
    }
}
