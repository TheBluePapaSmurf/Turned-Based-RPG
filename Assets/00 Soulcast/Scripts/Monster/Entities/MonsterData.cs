using UnityEngine;
using System.Collections.Generic;

namespace Soulcast.MonsterSystem
{
    [CreateAssetMenu(fileName = "New Monster Data", menuName = "Monster System/Monster Data")]
    public class MonsterData : CombatEntityData
    {
        [Header("Monster Specific")]
        public ElementType element;
        public MonsterRole role = MonsterRole.Balanced;

        [TextArea(1, 2)]
        public string roleDescription;

        [Header("Star Rating System")]
        [Range(1, 5)]
        public int defaultStarLevel = 1;

        [Header("Level & Experience System")]
        public int defaultLevel = 1;
        public int maxLevel = 60;
        public int baseExperienceRequired = 100;
        public float experienceGrowthRate = 1.5f;

        [Header("Monster Actions")]
        public MonsterAction passiveAbility;
        public MonsterAction normalAttack;
        public MonsterAction specialAttack;
        public MonsterAction ultimate;

        [Header("AI Behavior")]
        public float aggressiveness = 0.5f;
        public float intelligence = 0.5f;

        [Header("Battle Preferences")]
        public BattlePosition preferredPosition = BattlePosition.Any;
        public List<MonsterRole> synergyRoles = new List<MonsterRole>();

        public override List<MonsterAction> GetAvailableActions()
        {
            List<MonsterAction> actions = new List<MonsterAction>();

            if (passiveAbility != null) actions.Add(passiveAbility);
            if (normalAttack != null) actions.Add(normalAttack);
            if (specialAttack != null) actions.Add(specialAttack);
            if (ultimate != null) actions.Add(ultimate);

            return actions;
        }

        public override ElementType GetCurrentElement() => element;

        public override MonsterRole GetCurrentRole() => role;

        public override MonsterStats GetStats(int level = 1)
        {
            return GetRoleAdjustedStats(level, defaultStarLevel);
        }

        public float GetLevelMultiplier(int level)
        {
            return 1f + (Mathf.Pow(level - 1, RoleConstants.LEVEL_SCALING_EXPONENT) * RoleConstants.LEVEL_SCALING_MULTIPLIER);
        }

        public float GetStarLevelMultiplier(int starLevel)
        {
            return starLevel switch
            {
                1 => RoleConstants.STAR_1_MULTIPLIER,
                2 => RoleConstants.STAR_2_MULTIPLIER,
                3 => RoleConstants.STAR_3_MULTIPLIER,
                4 => RoleConstants.STAR_4_MULTIPLIER,
                5 => RoleConstants.STAR_5_MULTIPLIER,
                _ => RoleConstants.STAR_1_MULTIPLIER
            };
        }

        public string GetRarityName()
        {
            return GetRarityName(defaultStarLevel);
        }

        public static string GetRarityName(int starLevel)
        {
            return starLevel switch
            {
                1 => "Common",
                2 => "Uncommon",
                3 => "Rare",
                4 => "Epic",
                5 => "Legendary",
                _ => "Unknown"
            };
        }

        public MonsterStats GetRoleAdjustedStats(int level = 1, int starLevel = 1)
        {
            MonsterStats baseStats = new MonsterStats(this, level, starLevel);
            return ApplyRoleBonusesToStats(baseStats, role);
        }

        [ContextMenu("Update Role Description")]
        public void UpdateRoleDescription()
        {
            roleDescription = GetRoleDescription(role);
        }

        private void OnValidate()
        {
            if (Application.isEditor)
            {
                roleDescription = GetRoleDescription(role);
            }
        }
    }
}
