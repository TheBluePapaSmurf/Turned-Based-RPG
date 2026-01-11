using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.Testing
{
    public class StarterInventory : MonoBehaviour
    {
        [Header("Enable Starter Inventory")]
        [SerializeField] private bool enableStarterInventory = true;
        [SerializeField] private bool clearExistingInventory = true;

        [Header("Starter Currency")]
        [SerializeField] private int starterSoulCoins = 5000;
        [SerializeField] private int starterCrystals = 250;

        [Header("Starter Monsters")]
        [SerializeField] private MonsterData[] starterMonsters;
        [SerializeField] private int defaultMonsterLevel = 5;
        [SerializeField] private int defaultMonsterStars = 3;

        [Header("Starter Runes")]
        [SerializeField] private RuneData[] starterRunes;

        [Header("Starter Materials")]
        [SerializeField] private MaterialData[] starterMaterials;
        [SerializeField] private int defaultMaterialAmount = 10;

        [Header("Starter Skills")]
        [SerializeField] private string[] starterSkillIds = new string[]
        {
            "FIREBALL",
            "HEAL",
            "SHIELD"
        };

        private void Start()
        {
            if (enableStarterInventory)
            {
                GiveStarterInventory();
            }
        }

        [ContextMenu("Give Starter Inventory")]
        public void GiveStarterInventory()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager not found! Make sure it exists in the scene.");
                return;
            }

            if (clearExistingInventory)
            {
                Debug.Log("[StarterInventory] Clearing existing inventory...");
            }

            Debug.Log("[StarterInventory] Giving starter inventory...");

            GiveStarterCurrency();
            GiveStarterMonsters();
            GiveStarterRunes();
            GiveStarterMaterials();
            GiveStarterSkills();

            Debug.Log("[StarterInventory] Starter inventory granted successfully!");
        }

        private void GiveStarterCurrency()
        {
            if (starterSoulCoins > 0)
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, starterSoulCoins);
                Debug.Log($"[StarterInventory] Added {starterSoulCoins} Soul Coins");
            }

            if (starterCrystals > 0)
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.Crystals, starterCrystals);
                Debug.Log($"[StarterInventory] Added {starterCrystals} Crystals");
            }
        }

        private void GiveStarterMonsters()
        {
            if (starterMonsters == null || starterMonsters.Length == 0)
            {
                Debug.LogWarning("[StarterInventory] No starter monsters configured");
                return;
            }

            foreach (var monsterData in starterMonsters)
            {
                if (monsterData == null) continue;

                var monster = InventoryManager.Instance.AddMonster(
                    monsterData,
                    defaultMonsterLevel,
                    defaultMonsterStars
                );

                Debug.Log($"[StarterInventory] Added monster: {monsterData.MonsterName} (Lv.{defaultMonsterLevel}, {defaultMonsterStars}★)");
            }
        }

        private void GiveStarterRunes()
        {
            if (starterRunes == null || starterRunes.Length == 0)
            {
                Debug.LogWarning("[StarterInventory] No starter runes configured");
                return;
            }

            foreach (var runeData in starterRunes)
            {
                if (runeData == null) continue;

                InventoryManager.Instance.AddRune(runeData);
                Debug.Log($"[StarterInventory] Added rune: {runeData.RuneName}");
            }
        }

        private void GiveStarterMaterials()
        {
            if (starterMaterials == null || starterMaterials.Length == 0)
            {
                Debug.LogWarning("[StarterInventory] No starter materials configured");
                return;
            }

            foreach (var materialData in starterMaterials)
            {
                if (materialData == null) continue;

                InventoryManager.Instance.AddMaterial(materialData, defaultMaterialAmount);
                Debug.Log($"[StarterInventory] Added material: {materialData.MaterialName} x{defaultMaterialAmount}");
            }
        }

        private void GiveStarterSkills()
        {
            if (starterSkillIds == null || starterSkillIds.Length == 0)
            {
                Debug.LogWarning("[StarterInventory] No starter skills configured");
                return;
            }

            foreach (var skillId in starterSkillIds)
            {
                if (string.IsNullOrEmpty(skillId)) continue;

                InventoryManager.Instance.CollectSkill(skillId);
                Debug.Log($"[StarterInventory] Collected skill: {skillId}");
            }
        }

        #if UNITY_EDITOR
        [ContextMenu("Auto-Assign Random Test Data")]
        private void AutoAssignRandomTestData()
        {
            AssignRandomMonsters();
            AssignRandomRunes();
            AssignRandomMaterials();

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log("[StarterInventory] Auto-assigned random test data!");
        }

        private void AssignRandomMonsters()
        {
            string[] monsterGuids = UnityEditor.AssetDatabase.FindAssets("t:MonsterData", new[] { "Assets/00 Soulcast/Data/Monsters" });
            
            if (monsterGuids.Length == 0)
            {
                Debug.LogWarning("No MonsterData assets found!");
                return;
            }

            int count = Mathf.Min(5, monsterGuids.Length);
            starterMonsters = new MonsterData[count];

            for (int i = 0; i < count; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(monsterGuids[i]);
                starterMonsters[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<MonsterData>(path);
            }

            Debug.Log($"Assigned {count} starter monsters");
        }

        private void AssignRandomRunes()
        {
            string[] runeGuids = UnityEditor.AssetDatabase.FindAssets("t:RuneData", new[] { "Assets/00 Soulcast/Data/Runes" });
            
            if (runeGuids.Length == 0)
            {
                Debug.LogWarning("No RuneData assets found!");
                return;
            }

            int count = Mathf.Min(10, runeGuids.Length);
            starterRunes = new RuneData[count];

            for (int i = 0; i < count; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(runeGuids[i]);
                starterRunes[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<RuneData>(path);
            }

            Debug.Log($"Assigned {count} starter runes");
        }

        private void AssignRandomMaterials()
        {
            string[] materialGuids = UnityEditor.AssetDatabase.FindAssets("t:MaterialData");
            
            if (materialGuids.Length == 0)
            {
                Debug.LogWarning("No MaterialData assets found!");
                return;
            }

            int count = Mathf.Min(5, materialGuids.Length);
            starterMaterials = new MaterialData[count];

            for (int i = 0; i < count; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(materialGuids[i]);
                starterMaterials[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<MaterialData>(path);
            }

            Debug.Log($"Assigned {count} starter materials");
        }
        #endif
    }
}
