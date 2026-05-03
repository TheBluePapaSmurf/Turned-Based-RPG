using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Soulcast.Inventory.UI;

namespace Soulcast.Inventory.Editor
{
    [InitializeOnLoad]
    public static class MaterialRowPrefabBuilder
    {
        private const string PrefabDirectory = "Assets/00 Soulcast/Prefabs/UI/Inventory";
        private const string PrefabPath = PrefabDirectory + "/MaterialRow.prefab";

        static MaterialRowPrefabBuilder()
        {
            EditorApplication.delayCall += EnsureMaterialRowPrefabExists;
        }

        [MenuItem("Soul Casters/UI/Generate MaterialRow Prefab")]
        public static void GenerateMaterialRowPrefab()
        {
            EnsureDirectoryExists();

            GameObject root = CreateRoot();
            Image iconImage = CreateIcon(root.transform);
            TextMeshProUGUI nameText = CreateText(root.transform, "MaterialName", "Material", 18f, TextAlignmentOptions.Left, new Vector2(180f, 36f));
            TextMeshProUGUI countText = CreateText(root.transform, "MaterialCount", "0 / 0", 18f, TextAlignmentOptions.Right, new Vector2(140f, 36f));
            GameObject checkmark = CreateCheckmark(root.transform);

            MaterialRow row = root.AddComponent<MaterialRow>();
            SerializedObject serializedRow = new SerializedObject(row);
            serializedRow.FindProperty("materialIcon").objectReferenceValue = iconImage;
            serializedRow.FindProperty("materialNameText").objectReferenceValue = nameText;
            serializedRow.FindProperty("materialCountText").objectReferenceValue = countText;
            serializedRow.FindProperty("fulfilledCheckmark").objectReferenceValue = checkmark;
            serializedRow.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            AssignPrefabToMonsterEvolvePanels();
            Debug.Log($"[MaterialRowPrefabBuilder] MaterialRow prefab created at {PrefabPath}");
        }

        private static void EnsureMaterialRowPrefabExists()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            if (File.Exists(PrefabPath))
            {
                AssignPrefabToMonsterEvolvePanels();
                return;
            }

            GenerateMaterialRowPrefab();
        }

        [MenuItem("Soul Casters/UI/Assign MaterialRow Prefab To Evolve Panels")]
        public static void AssignPrefabToMonsterEvolvePanels()
        {
            GameObject prefabObject = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            MaterialRow materialRow = prefabObject != null ? prefabObject.GetComponent<MaterialRow>() : null;
            if (materialRow == null)
                return;

            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/00 Soulcast/Prefabs/UI" });
            foreach (string prefabGuid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(prefabGuid);
                GameObject uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (uiPrefab == null)
                    continue;

                bool changed = false;
                MonsterEvolvePanel[] panels = uiPrefab.GetComponentsInChildren<MonsterEvolvePanel>(true);
                foreach (MonsterEvolvePanel panel in panels)
                {
                    SerializedObject serializedPanel = new SerializedObject(panel);
                    SerializedProperty materialRowPrefabProperty = serializedPanel.FindProperty("materialRowPrefab");
                    if (materialRowPrefabProperty == null || materialRowPrefabProperty.objectReferenceValue != null)
                        continue;

                    materialRowPrefabProperty.objectReferenceValue = materialRow;
                    serializedPanel.ApplyModifiedPropertiesWithoutUndo();
                    changed = true;
                }

                if (changed)
                {
                    EditorUtility.SetDirty(uiPrefab);
                    PrefabUtility.SavePrefabAsset(uiPrefab);
                }
            }
        }

        private static void EnsureDirectoryExists()
        {
            if (!Directory.Exists(PrefabDirectory))
                Directory.CreateDirectory(PrefabDirectory);
        }

        private static GameObject CreateRoot()
        {
            GameObject root = new GameObject("MaterialRow", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(HorizontalLayoutGroup));
            RectTransform rect = root.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.sizeDelta = new Vector2(0f, 56f);

            Image background = root.GetComponent<Image>();
            background.color = new Color(0.05f, 0.07f, 0.09f, 0.55f);

            HorizontalLayoutGroup layout = root.GetComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(8, 8, 4, 4);
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.spacing = 12f;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            return root;
        }

        private static Image CreateIcon(Transform parent)
        {
            GameObject frame = new GameObject("IconFrame", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            frame.transform.SetParent(parent, false);
            RectTransform frameRect = frame.GetComponent<RectTransform>();
            frameRect.sizeDelta = new Vector2(48f, 48f);

            Image frameImage = frame.GetComponent<Image>();
            frameImage.color = new Color(0.1f, 0.1f, 0.12f, 0.9f);

            GameObject icon = new GameObject("MaterialIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            icon.transform.SetParent(frame.transform, false);
            RectTransform iconRect = icon.GetComponent<RectTransform>();
            iconRect.anchorMin = Vector2.zero;
            iconRect.anchorMax = Vector2.one;
            iconRect.offsetMin = new Vector2(4f, 4f);
            iconRect.offsetMax = new Vector2(-4f, -4f);

            Image iconImage = icon.GetComponent<Image>();
            iconImage.preserveAspect = true;
            iconImage.color = Color.white;

            return iconImage;
        }

        private static TextMeshProUGUI CreateText(Transform parent, string objectName, string text, float fontSize, TextAlignmentOptions alignment, Vector2 size)
        {
            GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(parent, false);

            RectTransform rect = textObject.GetComponent<RectTransform>();
            rect.sizeDelta = size;

            TextMeshProUGUI tmp = textObject.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            tmp.richText = true;

            return tmp;
        }

        private static GameObject CreateCheckmark(Transform parent)
        {
            GameObject container = new GameObject("Checkmark", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            container.transform.SetParent(parent, false);
            RectTransform containerRect = container.GetComponent<RectTransform>();
            containerRect.sizeDelta = new Vector2(38f, 38f);

            Image background = container.GetComponent<Image>();
            background.color = new Color(0.08f, 0.13f, 0.08f, 0.95f);

            TextMeshProUGUI checkText = CreateText(container.transform, "CheckText", "\u2713", 26f, TextAlignmentOptions.Center, new Vector2(38f, 38f));
            checkText.color = new Color(0.45f, 0.9f, 0.2f, 1f);

            container.SetActive(false);
            return container;
        }
    }
}
