using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.IO;

namespace Soulcast.Inventory.Editor
{
    public class InventoryItemPrefabGenerator : EditorWindow
    {
        private static string prefabPath = "Assets/00 Soulcast/Prefabs/UI/Inventory/";

        [MenuItem("Soul Casters/UI/Generate Inventory Item Prefabs")]
        public static void ShowWindow()
        {
            GetWindow<InventoryItemPrefabGenerator>("Item Prefab Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Inventory Item Prefab Generator", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Genereert prefabs voor inventory list items:\n\n" +
                "• MonsterItem\n" +
                "• SkillItem\n" +
                "• RuneItem\n" +
                "• MaterialItem\n\n" +
                "Deze worden opgeslagen in:\n" + prefabPath,
                MessageType.Info);

            EditorGUILayout.Space();

            if (GUILayout.Button("Generate All Item Prefabs", GUILayout.Height(40)))
            {
                GenerateAllPrefabs();
            }

            EditorGUILayout.Space();

            if (GUILayout.Button("Generate Monster Item Only", GUILayout.Height(30)))
            {
                GenerateMonsterItemPrefab();
            }

            if (GUILayout.Button("Generate Skill Item Only", GUILayout.Height(30)))
            {
                GenerateSkillItemPrefab();
            }

            if (GUILayout.Button("Generate Rune Item Only", GUILayout.Height(30)))
            {
                GenerateRuneItemPrefab();
            }

            if (GUILayout.Button("Generate Material Item Only", GUILayout.Height(30)))
            {
                GenerateMaterialItemPrefab();
            }
        }

        private static void GenerateAllPrefabs()
        {
            EnsureDirectoryExists();
            GenerateMonsterItemPrefab();
            GenerateSkillItemPrefab();
            GenerateRuneItemPrefab();
            GenerateMaterialItemPrefab();
            AssetDatabase.Refresh();
            Debug.Log("✓ Alle Inventory Item Prefabs gegenereerd in: " + prefabPath);
        }

        private static void EnsureDirectoryExists()
        {
            if (!Directory.Exists(prefabPath))
            {
                Directory.CreateDirectory(prefabPath);
            }
        }

        private static void GenerateMonsterItemPrefab()
        {
            EnsureDirectoryExists();

            GameObject item = new GameObject("MonsterItem");
            RectTransform rt = item.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 100);

            Image bg = item.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f);

            Button btn = item.AddComponent<Button>();
            btn.targetGraphic = bg;

            GameObject icon = CreateIcon(item.transform, new Vector2(60, 0), new Vector2(80, 80));
            CreateText(item.transform, "NameText", new Vector2(200, 30), new Vector2(250, 40), "Monster Name", 18, TextAlignmentOptions.Left);
            CreateText(item.transform, "LevelText", new Vector2(200, -10), new Vector2(100, 30), "Lv.1", 14, TextAlignmentOptions.Left);
            CreateText(item.transform, "StarsText", new Vector2(200, -30), new Vector2(200, 30), "★★★", 16, TextAlignmentOptions.Left);

            string path = prefabPath + "MonsterItem.prefab";
            PrefabUtility.SaveAsPrefabAsset(item, path);
            DestroyImmediate(item);

            Debug.Log("✓ MonsterItem prefab created: " + path);
        }

        private static void GenerateSkillItemPrefab()
        {
            EnsureDirectoryExists();

            GameObject item = new GameObject("SkillItem");
            RectTransform rt = item.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 80);

            Image bg = item.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f);

            GameObject icon = CreateIcon(item.transform, new Vector2(50, 0), new Vector2(60, 60));
            CreateText(item.transform, "NameText", new Vector2(200, 0), new Vector2(300, 40), "Skill Name", 16, TextAlignmentOptions.Left);

            string path = prefabPath + "SkillItem.prefab";
            PrefabUtility.SaveAsPrefabAsset(item, path);
            DestroyImmediate(item);

            Debug.Log("✓ SkillItem prefab created: " + path);
        }

        private static void GenerateRuneItemPrefab()
        {
            EnsureDirectoryExists();

            GameObject item = new GameObject("RuneItem");
            RectTransform rt = item.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 80);

            Image bg = item.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f);

            GameObject icon = CreateIcon(item.transform, new Vector2(50, 0), new Vector2(60, 60));
            CreateText(item.transform, "NameText", new Vector2(200, 15), new Vector2(300, 35), "Rune Name", 16, TextAlignmentOptions.Left);
            CreateText(item.transform, "SlotText", new Vector2(200, -15), new Vector2(100, 25), "Slot 1", 14, TextAlignmentOptions.Left);
            CreateText(item.transform, "SetText", new Vector2(320, -15), new Vector2(150, 25), "Violent", 14, TextAlignmentOptions.Left);

            string path = prefabPath + "RuneItem.prefab";
            PrefabUtility.SaveAsPrefabAsset(item, path);
            DestroyImmediate(item);

            Debug.Log("✓ RuneItem prefab created: " + path);
        }

        private static void GenerateMaterialItemPrefab()
        {
            EnsureDirectoryExists();

            GameObject item = new GameObject("MaterialItem");
            RectTransform rt = item.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 70);

            Image bg = item.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.2f, 0.25f);

            GameObject icon = CreateIcon(item.transform, new Vector2(45, 0), new Vector2(50, 50));
            CreateText(item.transform, "NameText", new Vector2(200, 0), new Vector2(300, 40), "Material Name", 16, TextAlignmentOptions.Left);
            
            GameObject amountText = CreateText(item.transform, "AmountText", new Vector2(450, 0), new Vector2(100, 40), "x999", 18, TextAlignmentOptions.Right);
            TextMeshProUGUI tmp = amountText.GetComponent<TextMeshProUGUI>();
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.yellow;

            string path = prefabPath + "MaterialItem.prefab";
            PrefabUtility.SaveAsPrefabAsset(item, path);
            DestroyImmediate(item);

            Debug.Log("✓ MaterialItem prefab created: " + path);
        }

        private static GameObject CreateIcon(Transform parent, Vector2 position, Vector2 size)
        {
            GameObject icon = new GameObject("Icon");
            icon.transform.SetParent(parent, false);

            RectTransform rt = icon.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0.5f);
            rt.anchorMax = new Vector2(0, 0.5f);
            rt.pivot = new Vector2(0, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = size;

            Image img = icon.AddComponent<Image>();
            img.color = new Color(0.4f, 0.4f, 0.4f);

            return icon;
        }

        private static GameObject CreateText(Transform parent, string name, Vector2 position, Vector2 size, string text, float fontSize, TextAlignmentOptions alignment)
        {
            GameObject textGO = new GameObject(name);
            textGO.transform.SetParent(parent, false);

            RectTransform rt = textGO.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0.5f);
            rt.anchorMax = new Vector2(0, 0.5f);
            rt.pivot = new Vector2(0, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = size;

            TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.alignment = alignment;

            return textGO;
        }
    }
}
