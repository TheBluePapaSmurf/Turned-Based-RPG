using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Systems;

namespace Soulcast.Combat.Testing
{
    public class MonsterSystemTester : MonoBehaviour
    {
        [Header("Test Configuration")]
        [SerializeField] private MonsterData testMonster;
        [SerializeField] private int testLevel = 1;
        [SerializeField] private int testStars = 1;
        [SerializeField] private RuneData[] testRunes = new RuneData[6];

        [Header("Test Results")]
        [SerializeField] private bool showDebugLogs = true;

        private MonsterInstance monsterInstance;

        [ContextMenu("Create Monster Instance")]
        public void CreateMonsterInstance()
        {
            if (testMonster == null)
            {
                Debug.LogError("No test monster assigned!");
                return;
            }

            monsterInstance = new MonsterInstance(testMonster, testLevel, testStars);

            if (showDebugLogs)
            {
                Debug.Log($"<color=cyan>Monster Created: {monsterInstance.MonsterName}</color>");
                Debug.Log($"Level: {monsterInstance.CurrentLevel}, Stars: {monsterInstance.CurrentStars}★");
                Debug.Log($"Stats: {monsterInstance.Stats.FinalStats}");
                Debug.Log($"HP: {monsterInstance.Stats.CurrentHealth}/{monsterInstance.Stats.MaxHealth}");
                Debug.Log($"Energy: {monsterInstance.Stats.CurrentEnergy}/100");
            }
        }

        [ContextMenu("Test Level Up")]
        public void TestLevelUp()
        {
            if (monsterInstance == null)
            {
                Debug.LogError("Create a monster instance first!");
                return;
            }

            int previousLevel = monsterInstance.CurrentLevel;
            var previousStats = monsterInstance.Stats.FinalStats;

            monsterInstance.LevelUp();

            if (showDebugLogs)
            {
                Debug.Log($"<color=green>Level Up: {previousLevel} → {monsterInstance.CurrentLevel}</color>");
                Debug.Log($"HP: {previousStats.healthPoints} → {monsterInstance.Stats.FinalStats.healthPoints}");
                Debug.Log($"ATK: {previousStats.attack} → {monsterInstance.Stats.FinalStats.attack}");
                Debug.Log($"DEF: {previousStats.defense} → {monsterInstance.Stats.FinalStats.defense}");
                Debug.Log($"SPD: {previousStats.speed} → {monsterInstance.Stats.FinalStats.speed}");
            }
        }

        [ContextMenu("Test Star Upgrade")]
        public void TestStarUpgrade()
        {
            if (monsterInstance == null)
            {
                Debug.LogError("Create a monster instance first!");
                return;
            }

            int previousStars = monsterInstance.CurrentStars;
            var previousStats = monsterInstance.Stats.FinalStats;

            monsterInstance.UpgradeStars();

            if (showDebugLogs)
            {
                Debug.Log($"<color=yellow>Star Upgrade: {previousStars}★ → {monsterInstance.CurrentStars}★</color>");
                Debug.Log($"HP: {previousStats.healthPoints} → {monsterInstance.Stats.FinalStats.healthPoints}");
                Debug.Log($"ATK: {previousStats.attack} → {monsterInstance.Stats.FinalStats.attack}");
                Debug.Log($"DEF: {previousStats.defense} → {monsterInstance.Stats.FinalStats.defense}");
                Debug.Log($"SPD: {previousStats.speed} → {monsterInstance.Stats.FinalStats.speed}");
            }
        }

        [ContextMenu("Test Equip Runes")]
        public void TestEquipRunes()
        {
            if (monsterInstance == null)
            {
                Debug.LogError("Create a monster instance first!");
                return;
            }

            var previousStats = monsterInstance.Stats.FinalStats;

            int runesEquipped = 0;
            foreach (var rune in testRunes)
            {
                if (rune != null)
                {
                    monsterInstance.EquipRune(rune);
                    runesEquipped++;
                }
            }

            if (showDebugLogs)
            {
                Debug.Log($"<color=magenta>Equipped {runesEquipped} Runes</color>");
                Debug.Log($"HP: {previousStats.healthPoints} → {monsterInstance.Stats.FinalStats.healthPoints}");
                Debug.Log($"ATK: {previousStats.attack} → {monsterInstance.Stats.FinalStats.attack}");
                Debug.Log($"DEF: {previousStats.defense} → {monsterInstance.Stats.FinalStats.defense}");
                Debug.Log($"SPD: {previousStats.speed} → {monsterInstance.Stats.FinalStats.speed}");

                var activeSets = monsterInstance.GetActiveSetBonuses();
                if (activeSets.Count > 0)
                {
                    Debug.Log($"<color=orange>Active Set Bonuses:</color>");
                    foreach (var set in activeSets)
                    {
                        Debug.Log($"  - {set}");
                    }
                }
            }
        }

        [ContextMenu("Test Damage")]
        public void TestDamage()
        {
            if (monsterInstance == null)
            {
                Debug.LogError("Create a monster instance first!");
                return;
            }

            int damage = 100;
            int previousHealth = monsterInstance.Stats.CurrentHealth;

            monsterInstance.Stats.TakeDamage(damage);

            if (showDebugLogs)
            {
                Debug.Log($"<color=red>Took {damage} damage</color>");
                Debug.Log($"HP: {previousHealth} → {monsterInstance.Stats.CurrentHealth}");
                Debug.Log($"Is Alive: {monsterInstance.Stats.IsAlive}");
            }
        }

        [ContextMenu("Test Heal")]
        public void TestHeal()
        {
            if (monsterInstance == null)
            {
                Debug.LogError("Create a monster instance first!");
                return;
            }

            int healAmount = 50;
            int previousHealth = monsterInstance.Stats.CurrentHealth;

            monsterInstance.Stats.Heal(healAmount);

            if (showDebugLogs)
            {
                Debug.Log($"<color=green>Healed {healAmount} HP</color>");
                Debug.Log($"HP: {previousHealth} → {monsterInstance.Stats.CurrentHealth}");
            }
        }

        [ContextMenu("Test Energy System")]
        public void TestEnergySystem()
        {
            if (monsterInstance == null)
            {
                Debug.LogError("Create a monster instance first!");
                return;
            }

            if (showDebugLogs)
            {
                Debug.Log($"<color=cyan>Energy System Test</color>");
                Debug.Log($"Current Energy: {monsterInstance.Stats.CurrentEnergy}");

                monsterInstance.Stats.ModifyEnergy(testMonster.EnergyRegenPerTurn);
                Debug.Log($"After Regen (+{testMonster.EnergyRegenPerTurn}): {monsterInstance.Stats.CurrentEnergy}");

                monsterInstance.Stats.ModifyEnergy(-30);
                Debug.Log($"After Skill Use (-30): {monsterInstance.Stats.CurrentEnergy}");

                bool hasEnough = monsterInstance.Stats.HasEnoughEnergy(50);
                Debug.Log($"Has 50 Energy: {hasEnough}");
            }
        }

        [ContextMenu("Show Full Report")]
        public void ShowFullReport()
        {
            if (monsterInstance == null)
            {
                Debug.LogError("Create a monster instance first!");
                return;
            }

            Debug.Log($"=== <color=cyan>{monsterInstance.MonsterName}</color> ===");
            Debug.Log($"Element: {monsterInstance.Element}");
            Debug.Log($"Role: {monsterInstance.Role}");
            Debug.Log($"Base Rarity: {testMonster.BaseStars}★");
            Debug.Log($"Current: Level {monsterInstance.CurrentLevel}, {monsterInstance.CurrentStars}★");
            Debug.Log($"\n--- Stats ---");
            Debug.Log(monsterInstance.Stats.FinalStats.ToString());
            Debug.Log($"\n--- Current State ---");
            Debug.Log($"HP: {monsterInstance.Stats.CurrentHealth}/{monsterInstance.Stats.MaxHealth} ({monsterInstance.Stats.GetHealthPercentage() * 100:F1}%)");
            Debug.Log($"Energy: {monsterInstance.Stats.CurrentEnergy}/100 ({monsterInstance.Stats.GetEnergyPercentage() * 100:F1}%)");
            Debug.Log($"Alive: {monsterInstance.Stats.IsAlive}");
            Debug.Log($"Locked: {monsterInstance.IsLocked}");

            var setCounts = monsterInstance.GetRuneSetCounts();
            if (setCounts.Count > 0)
            {
                Debug.Log($"\n--- Rune Sets ---");
                foreach (var pair in setCounts)
                {
                    Debug.Log($"{pair.Key}: {pair.Value} pieces");
                }

                var activeSets = monsterInstance.GetActiveSetBonuses();
                if (activeSets.Count > 0)
                {
                    Debug.Log($"\n--- Active Set Bonuses ---");
                    foreach (var set in activeSets)
                    {
                        Debug.Log($"✓ {set}");
                    }
                }
            }
        }
    }
}
