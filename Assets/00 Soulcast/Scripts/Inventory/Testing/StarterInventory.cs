using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.Testing
{
    public class StarterInventory : MonoBehaviour
    {
        [Header("Enable Starter Inventory")]
        [SerializeField] private bool enableStarterInventory = true;
        [SerializeField] private bool clearExistingInventory = false;
        [SerializeField] private bool onlyGiveIfNoSaveExists = true;

        [Header("Starter Currency")]
        [SerializeField] private int starterSoulCoins = 5000;
        [SerializeField] private int starterCrystals = 250;

        [Header("Starter Soul Stones")]
        [SerializeField] private SoulStoneGrant[] starterSoulStones = new SoulStoneGrant[]
        {
            new SoulStoneGrant { amount = 10 },
            new SoulStoneGrant { amount = 5 },
            new SoulStoneGrant { amount = 2 }
        };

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

        [System.Serializable]
        public class SoulStoneGrant
        {
            public SoulStoneData soulStone;
            public int amount = 10;
        }

        private void Start()
        {
            if (!enableStarterInventory)
            {
                return;
            }

            bool shouldGiveStarterInventory = false;

            if (SaveSystem.SaveManager.Instance.IsNewGame)
            {
                Debug.Log("[StarterInventory] New game detected, giving starter inventory.");
                shouldGiveStarterInventory = true;
            }
            else if (onlyGiveIfNoSaveExists && !SaveSystem.SaveManager.Instance.SaveExists())
            {
                Debug.Log("[StarterInventory] No save file exists, giving starter inventory.");
                shouldGiveStarterInventory = true;
            }
            else if (!onlyGiveIfNoSaveExists)
            {
                Debug.Log("[StarterInventory] Force giving starter inventory (onlyGiveIfNoSaveExists is disabled).");
                shouldGiveStarterInventory = true;
            }
            else
            {
                Debug.Log("[StarterInventory] Save file exists and not a new game, skipping starter inventory.");
            }

            if (shouldGiveStarterInventory)
            {
                GiveStarterInventory();
                
                if (SaveSystem.SaveManager.Instance.IsNewGame)
                {
                    SaveSystem.SaveManager.Instance.ClearNewGameFlag();
                }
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
            GiveStarterSoulStones();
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

        private void GiveStarterSoulStones()
        {
            if (starterSoulStones == null || starterSoulStones.Length == 0)
            {
                Debug.LogWarning("[StarterInventory] No starter soul stones configured");
                return;
            }

            foreach (var grant in starterSoulStones)
            {
                if (grant.soulStone == null) continue;
                if (grant.amount <= 0) continue;

                InventoryManager.Instance.AddSoulStone(grant.soulStone, grant.amount);
                Debug.Log($"[StarterInventory] Added {grant.amount}x {grant.soulStone.StoneName}");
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
            AssignRandomSoulStones();
            AssignRandomMonsters();
            AssignRandomRunes();
            AssignRandomMaterials();

            UnityEditor.EditorUtility.SetDirty(this);
            Debug.Log("[StarterInventory] Auto-assigned random test data!");
        }

        private void AssignRandomSoulStones()
        {
            string[] soulStoneGuids = UnityEditor.AssetDatabase.FindAssets("t:SoulStoneData");
            
            if (soulStoneGuids.Length == 0)
            {
                Debug.LogWarning("No SoulStoneData assets found!");
                return;
            }

            starterSoulStones = new SoulStoneGrant[soulStoneGuids.Length];

            for (int i = 0; i < soulStoneGuids.Length; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(soulStoneGuids[i]);
                SoulStoneData soulStone = UnityEditor.AssetDatabase.LoadAssetAtPath<SoulStoneData>(path);
                
                int defaultAmount = soulStone.Rarity switch
                {
                    SoulStoneRarity.Normal => 15,
                    SoulStoneRarity.Mythical => 8,
                    SoulStoneRarity.Legendary => 3,
                    _ => 10
                };

                starterSoulStones[i] = new SoulStoneGrant
                {
                    soulStone = soulStone,
                    amount = defaultAmount
                };
            }

            Debug.Log($"Assigned {starterSoulStones.Length} starter soul stones");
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
