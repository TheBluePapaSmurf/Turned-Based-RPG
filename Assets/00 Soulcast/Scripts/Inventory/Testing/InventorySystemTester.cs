using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.Testing
{
    public class InventorySystemTester : MonoBehaviour
    {
        [Header("Test Assets")]
        [SerializeField] private MonsterData testMonster;
        [SerializeField] private RuneData testRune;
        [SerializeField] private MaterialData testMaterial;

        [Header("Test Parameters")]
        [SerializeField] private int currencyAmount = 1000;
        [SerializeField] private int monsterLevel = 5;
        [SerializeField] private int monsterStars = 3;
        [SerializeField] private int materialAmount = 10;

        [Header("Test Results")]
        [SerializeField] private bool testsCompleted = false;
        [SerializeField] private string lastTestResult = "";

        private void Start()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager not found! Make sure it exists in the scene.");
                return;
            }

            SubscribeToEvents();
            RunAllTests();
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }

        private void SubscribeToEvents()
        {
            InventoryManager.OnCurrencyChanged += HandleCurrencyChanged;
            InventoryManager.OnMonsterAdded += HandleMonsterAdded;
            InventoryManager.OnSkillCollected += HandleSkillCollected;
            InventoryManager.OnRuneAdded += HandleRuneAdded;
            InventoryManager.OnMaterialChanged += HandleMaterialChanged;
        }

        private void UnsubscribeFromEvents()
        {
            InventoryManager.OnCurrencyChanged -= HandleCurrencyChanged;
            InventoryManager.OnMonsterAdded -= HandleMonsterAdded;
            InventoryManager.OnSkillCollected -= HandleSkillCollected;
            InventoryManager.OnRuneAdded -= HandleRuneAdded;
            InventoryManager.OnMaterialChanged -= HandleMaterialChanged;
        }

        [ContextMenu("Run All Tests")]
        private void RunAllTests()
        {
            Debug.Log("=== Starting Inventory System Tests ===");
            
            TestCurrencySystem();
            TestMonsterSystem();
            TestSkillSystem();
            TestRuneSystem();
            TestMaterialSystem();

            testsCompleted = true;
            Debug.Log("=== All Tests Completed ===");
        }

        private void TestCurrencySystem()
        {
            Debug.Log("--- Testing Currency System ---");

            InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, currencyAmount);
            int coins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
            Debug.Log($"✓ Added {currencyAmount} Soul Coins. Current: {coins}");

            InventoryManager.Instance.AddCurrency(CurrencyType.Crystals, currencyAmount / 10);
            int crystals = InventoryManager.Instance.GetCurrency(CurrencyType.Crystals);
            Debug.Log($"✓ Added {currencyAmount / 10} Crystals. Current: {crystals}");

            bool spent = InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, 100);
            Debug.Log($"✓ Spent 100 Soul Coins: {spent}");

            bool hasEnough = InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, 5000);
            Debug.Log($"✓ Has 5000 Soul Coins: {hasEnough}");
        }

        private void TestMonsterSystem()
        {
            Debug.Log("--- Testing Monster System ---");

            if (testMonster == null)
            {
                Debug.LogWarning("⚠ Test Monster not assigned. Skipping monster tests.");
                return;
            }

            var monster = InventoryManager.Instance.AddMonster(testMonster, monsterLevel, monsterStars);
            Debug.Log($"✓ Added monster: {monster.MonsterName} (Lv.{monster.CurrentLevel}, {monster.CurrentStars}★)");

            var allMonsters = InventoryManager.Instance.GetAllMonsters();
            Debug.Log($"✓ Total monsters in inventory: {allMonsters.Count}");

            var fireMonsters = InventoryManager.Instance.GetMonstersByElement(Combat.ElementType.Fire);
            Debug.Log($"✓ Fire monsters: {fireMonsters.Count}");

            var fiveStarMonsters = InventoryManager.Instance.GetMonstersByStars(5);
            Debug.Log($"✓ 5-star monsters: {fiveStarMonsters.Count}");
        }

        private void TestSkillSystem()
        {
            Debug.Log("--- Testing Skill System ---");

            string testSkillId = "TEST_SKILL_001";
            bool collected = InventoryManager.Instance.CollectSkill(testSkillId);
            Debug.Log($"✓ Collected skill {testSkillId}: {collected}");

            bool hasSkill = InventoryManager.Instance.HasSkill(testSkillId);
            Debug.Log($"✓ Has skill {testSkillId}: {hasSkill}");

            int totalSkills = InventoryManager.Instance.CollectedSkills.Count;
            Debug.Log($"✓ Total collected skills: {totalSkills}");
        }

        private void TestRuneSystem()
        {
            Debug.Log("--- Testing Rune System ---");

            if (testRune == null)
            {
                Debug.LogWarning("⚠ Test Rune not assigned. Skipping rune tests.");
                return;
            }

            string runeInstanceId = InventoryManager.Instance.AddRune(testRune);
            Debug.Log($"✓ Added rune: {testRune.RuneName} (ID: {runeInstanceId})");

            var allRunes = InventoryManager.Instance.GetAllRunes();
            Debug.Log($"✓ Total runes in inventory: {allRunes.Count}");

            var rune = InventoryManager.Instance.GetRuneByInstanceId(runeInstanceId);
            Debug.Log($"✓ Retrieved rune by ID: {rune?.RuneName ?? "null"}");
        }

        private void TestMaterialSystem()
        {
            Debug.Log("--- Testing Material System ---");

            if (testMaterial == null)
            {
                Debug.LogWarning("⚠ Test Material not assigned. Skipping material tests.");
                return;
            }

            bool added = InventoryManager.Instance.AddMaterial(testMaterial, materialAmount);
            Debug.Log($"✓ Added {materialAmount} x {testMaterial.MaterialName}: {added}");

            int count = InventoryManager.Instance.GetMaterialCount(testMaterial.MaterialId);
            Debug.Log($"✓ Current {testMaterial.MaterialName} count: {count}");

            bool hasMaterials = InventoryManager.Instance.HasMaterial(testMaterial.MaterialId, 5);
            Debug.Log($"✓ Has 5+ {testMaterial.MaterialName}: {hasMaterials}");

            bool removed = InventoryManager.Instance.RemoveMaterial(testMaterial.MaterialId, 3);
            Debug.Log($"✓ Removed 3 {testMaterial.MaterialName}: {removed}");

            int newCount = InventoryManager.Instance.GetMaterialCount(testMaterial.MaterialId);
            Debug.Log($"✓ New {testMaterial.MaterialName} count: {newCount}");
        }

        private void HandleCurrencyChanged(CurrencyType type, int newAmount)
        {
            lastTestResult = $"Currency Changed: {type} = {newAmount}";
            Debug.Log($"[Event] {lastTestResult}");
        }

        private void HandleMonsterAdded(Combat.Monsters.MonsterInstance monster)
        {
            lastTestResult = $"Monster Added: {monster.MonsterName}";
            Debug.Log($"[Event] {lastTestResult}");
        }

        private void HandleSkillCollected(string skillId)
        {
            lastTestResult = $"Skill Collected: {skillId}";
            Debug.Log($"[Event] {lastTestResult}");
        }

        private void HandleRuneAdded(string runeInstanceId, int level)
        {
            lastTestResult = $"Rune Added: {runeInstanceId} (Lv.{level})";
            Debug.Log($"[Event] {lastTestResult}");
        }

        private void HandleMaterialChanged(string materialId, int newAmount)
        {
            lastTestResult = $"Material Changed: {materialId} = {newAmount}";
            Debug.Log($"[Event] {lastTestResult}");
        }

        [ContextMenu("Print Inventory Summary")]
        private void PrintInventorySummary()
        {
            if (InventoryManager.Instance == null) return;

            Debug.Log("=== Inventory Summary ===");
            Debug.Log($"Soul Coins: {InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins)}");
            Debug.Log($"Crystals: {InventoryManager.Instance.GetCurrency(CurrencyType.Crystals)}");
            Debug.Log($"Monsters: {InventoryManager.Instance.Monsters.Count}");
            Debug.Log($"Skills: {InventoryManager.Instance.CollectedSkills.Count}");
            Debug.Log($"Runes: {InventoryManager.Instance.Runes.Count}");
            Debug.Log($"Materials: {InventoryManager.Instance.Materials.Count}");
        }
    }
}
