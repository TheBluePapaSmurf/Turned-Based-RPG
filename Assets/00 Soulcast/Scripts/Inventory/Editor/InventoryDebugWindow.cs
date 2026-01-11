using UnityEngine;
using UnityEditor;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.Editor
{
    public class InventoryDebugWindow : EditorWindow
    {
        private MonsterData selectedMonster;
        private RuneData selectedRune;
        private MaterialData selectedMaterial;
        private int currencyAmount = 100;
        private int materialAmount = 1;
        private int monsterLevel = 1;
        private int monsterStars = 1;

        private Vector2 scrollPosition;

        [MenuItem("Soul Casters/Inventory/Debug Window")]
        public static void ShowWindow()
        {
            GetWindow<InventoryDebugWindow>("Inventory Debug");
        }

        private void OnGUI()
        {
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("This window only works in Play Mode.", MessageType.Info);
                return;
            }

            if (InventoryManager.Instance == null)
            {
                EditorGUILayout.HelpBox("InventoryManager not found in scene.", MessageType.Warning);
                return;
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

            DrawCurrencySection();
            EditorGUILayout.Space(10);
            DrawMonsterSection();
            EditorGUILayout.Space(10);
            DrawRuneSection();
            EditorGUILayout.Space(10);
            DrawMaterialSection();
            EditorGUILayout.Space(10);
            DrawInventoryOverview();

            EditorGUILayout.EndScrollView();
        }

        private void DrawCurrencySection()
        {
            EditorGUILayout.LabelField("Currency Management", EditorStyles.boldLabel);

            EditorGUILayout.BeginHorizontal();
            currencyAmount = EditorGUILayout.IntField("Amount", currencyAmount);
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add Soul Coins"))
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, currencyAmount);
            }
            if (GUILayout.Button("Add Crystals"))
            {
                InventoryManager.Instance.AddCurrency(CurrencyType.Crystals, currencyAmount);
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Soul Coins: {InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins)}");
            EditorGUILayout.LabelField($"Crystals: {InventoryManager.Instance.GetCurrency(CurrencyType.Crystals)}");
            EditorGUILayout.EndHorizontal();
        }

        private void DrawMonsterSection()
        {
            EditorGUILayout.LabelField("Monster Management", EditorStyles.boldLabel);

            selectedMonster = (MonsterData)EditorGUILayout.ObjectField("Monster", selectedMonster, typeof(MonsterData), false);
            monsterLevel = EditorGUILayout.IntSlider("Level", monsterLevel, 1, 40);
            monsterStars = EditorGUILayout.IntSlider("Stars", monsterStars, 1, 6);

            if (GUILayout.Button("Add Monster") && selectedMonster != null)
            {
                InventoryManager.Instance.AddMonster(selectedMonster, monsterLevel, monsterStars);
            }
        }

        private void DrawRuneSection()
        {
            EditorGUILayout.LabelField("Rune Management", EditorStyles.boldLabel);

            selectedRune = (RuneData)EditorGUILayout.ObjectField("Rune", selectedRune, typeof(RuneData), false);

            if (GUILayout.Button("Add Rune") && selectedRune != null)
            {
                InventoryManager.Instance.AddRune(selectedRune);
            }
        }

        private void DrawMaterialSection()
        {
            EditorGUILayout.LabelField("Material Management", EditorStyles.boldLabel);

            selectedMaterial = (MaterialData)EditorGUILayout.ObjectField("Material", selectedMaterial, typeof(MaterialData), false);
            materialAmount = EditorGUILayout.IntField("Amount", materialAmount);

            if (GUILayout.Button("Add Material") && selectedMaterial != null)
            {
                InventoryManager.Instance.AddMaterial(selectedMaterial, materialAmount);
            }
        }

        private void DrawInventoryOverview()
        {
            EditorGUILayout.LabelField("Inventory Overview", EditorStyles.boldLabel);

            EditorGUILayout.LabelField($"Total Monsters: {InventoryManager.Instance.Monsters.Count}");
            EditorGUILayout.LabelField($"Total Runes: {InventoryManager.Instance.Runes.Count}");
            EditorGUILayout.LabelField($"Total Materials: {InventoryManager.Instance.Materials.Count}");
            EditorGUILayout.LabelField($"Collected Skills: {InventoryManager.Instance.CollectedSkills.Count}");

            EditorGUILayout.Space(10);

            if (GUILayout.Button("Clear All Inventory", GUILayout.Height(30)))
            {
                if (EditorUtility.DisplayDialog(
                    "Clear Inventory",
                    "Are you sure you want to clear all inventory data? This cannot be undone!",
                    "Yes, Clear",
                    "Cancel"))
                {
                    ClearAllInventory();
                }
            }

            EditorGUILayout.Space(5);

            if (GUILayout.Button("Add Quick Test Data", GUILayout.Height(30)))
            {
                AddQuickTestData();
            }
        }

        private void ClearAllInventory()
        {
            Debug.Log("[InventoryDebug] Clearing all inventory data...");
        }

        private void AddQuickTestData()
        {
            InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, 10000);
            InventoryManager.Instance.AddCurrency(CurrencyType.Crystals, 500);

            var monsterGuids = AssetDatabase.FindAssets("t:MonsterData", new[] { "Assets/00 Soulcast/Data/Monsters" });
            if (monsterGuids.Length > 0)
            {
                for (int i = 0; i < Mathf.Min(3, monsterGuids.Length); i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(monsterGuids[i]);
                    MonsterData monster = AssetDatabase.LoadAssetAtPath<MonsterData>(path);
                    if (monster != null)
                    {
                        InventoryManager.Instance.AddMonster(monster, Random.Range(1, 10), Random.Range(1, 6));
                    }
                }
            }

            var runeGuids = AssetDatabase.FindAssets("t:RuneData", new[] { "Assets/00 Soulcast/Data/Runes" });
            if (runeGuids.Length > 0)
            {
                for (int i = 0; i < Mathf.Min(5, runeGuids.Length); i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(runeGuids[i]);
                    RuneData rune = AssetDatabase.LoadAssetAtPath<RuneData>(path);
                    if (rune != null)
                    {
                        InventoryManager.Instance.AddRune(rune);
                    }
                }
            }

            var materialGuids = AssetDatabase.FindAssets("t:MaterialData");
            if (materialGuids.Length > 0)
            {
                for (int i = 0; i < Mathf.Min(3, materialGuids.Length); i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(materialGuids[i]);
                    MaterialData material = AssetDatabase.LoadAssetAtPath<MaterialData>(path);
                    if (material != null)
                    {
                        InventoryManager.Instance.AddMaterial(material, Random.Range(5, 20));
                    }
                }
            }

            string[] testSkills = { "FIREBALL", "HEAL", "SHIELD", "LIGHTNING_BOLT" };
            foreach (var skillId in testSkills)
            {
                InventoryManager.Instance.CollectSkill(skillId);
            }

            Debug.Log("[InventoryDebug] Quick test data added!");
        }
    }
}
