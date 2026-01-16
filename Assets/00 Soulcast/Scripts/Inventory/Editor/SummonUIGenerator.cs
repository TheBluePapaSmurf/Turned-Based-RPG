using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Inventory.UI;
using System.Linq;

namespace Soulcast.Inventory.Editor
{
    public class SummonUIGenerator : EditorWindow
    {
        private static Color backgroundColor = new Color(0.2f, 0.2f, 0.25f);
        private static Color panelColor = new Color(0.15f, 0.15f, 0.2f);
        private static Color buttonColor = new Color(0.3f, 0.4f, 0.6f);
        private static Color buttonDisabledColor = new Color(0.2f, 0.2f, 0.25f);

        [MenuItem("Soul Casters/UI/Generate Summon UI")]
        public static void ShowWindow()
        {
            GetWindow<SummonUIGenerator>("Summon UI Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Summon UI Generator", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Dit genereert automatisch de Summon UI in het SummonPanel:\n\n" +
                "• Summon buttons voor alle SoulStoneData assets\n" +
                "• Result popup voor summoned monsters\n" +
                "• Feedback systeem voor errors\n" +
                "• Alle references automatisch gekoppeld",
                MessageType.Info);

            EditorGUILayout.Space();

            if (GUILayout.Button("Generate Summon UI", GUILayout.Height(40)))
            {
                GenerateSummonUI();
            }

            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Vereisten:\n" +
                "1. SummonPanel moet bestaan in de scene\n" +
                "2. SoulStoneData assets moeten aanwezig zijn\n" +
                "3. InventoryUI component moet bestaan",
                MessageType.Info);
        }

        private static void GenerateSummonUI()
        {
            GameObject summonPanel = GameObject.Find("SummonPanel");
            if (summonPanel == null)
            {
                EditorUtility.DisplayDialog("Error", 
                    "SummonPanel niet gevonden in de scene! Zorg dat SummonPanel bestaat.", 
                    "OK");
                return;
            }

            SoulStoneData[] soulStones = FindAllSoulStoneAssets();
            if (soulStones.Length == 0)
            {
                EditorUtility.DisplayDialog("Warning", 
                    "Geen SoulStoneData assets gevonden! Maak eerst SoulStoneData assets aan.", 
                    "OK");
                return;
            }

            ClearExistingContent(summonPanel);

            GameObject summonContent = CreateSummonContent(summonPanel.transform);
            GameObject[] summonButtons = CreateSummonButtons(summonContent.transform, soulStones);
            GameObject resultPanel = CreateResultPanel(summonPanel.transform);
            GameObject feedbackText = CreateFeedbackText(summonPanel.transform);

            SummonUI summonUI = summonPanel.GetComponent<SummonUI>();
            if (summonUI == null)
            {
                summonUI = summonPanel.AddComponent<SummonUI>();
            }

            LinkSummonUIReferences(summonUI, summonButtons, resultPanel, feedbackText);

            InventoryUI inventoryUI = FindFirstObjectByType<InventoryUI>();
            if (inventoryUI != null)
            {
                LinkInventoryUIReferences(inventoryUI, summonPanel);
            }

            Selection.activeGameObject = summonPanel;
            EditorGUIUtility.PingObject(summonPanel);

            Debug.Log($"✓ Summon UI gegenereerd met {summonButtons.Length} summon buttons!");
        }

        private static SoulStoneData[] FindAllSoulStoneAssets()
        {
            string[] guids = AssetDatabase.FindAssets("t:SoulStoneData");
            return guids.Select(guid => 
                AssetDatabase.LoadAssetAtPath<SoulStoneData>(
                    AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .OrderBy(asset => asset.Rarity)
                .ToArray();
        }

        private static void ClearExistingContent(GameObject summonPanel)
        {
            Transform runeList = summonPanel.transform.Find("RuneList");
            if (runeList != null)
            {
                DestroyImmediate(runeList.gameObject);
            }

            SummonUI existingSummonUI = summonPanel.GetComponent<SummonUI>();
            if (existingSummonUI != null)
            {
                DestroyImmediate(existingSummonUI);
            }

            foreach (Transform child in summonPanel.transform)
            {
                if (child.name.Contains("Summon") || child.name.Contains("Result") || child.name.Contains("Feedback"))
                {
                    DestroyImmediate(child.gameObject);
                }
            }
        }

        private static GameObject CreateSummonContent(Transform parent)
        {
            GameObject content = new GameObject("SummonContent");
            content.transform.SetParent(parent, false);

            RectTransform rect = content.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = new Vector2(20, 100);
            rect.offsetMax = new Vector2(-20, -20);

            VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 20;
            layout.padding = new RectOffset(20, 20, 20, 20);
            layout.childAlignment = TextAnchor.UpperCenter;
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            return content;
        }

        private static GameObject[] CreateSummonButtons(Transform parent, SoulStoneData[] soulStones)
        {
            GameObject[] buttons = new GameObject[soulStones.Length];

            for (int i = 0; i < soulStones.Length; i++)
            {
                buttons[i] = CreateSummonButton(parent, soulStones[i]);
            }

            return buttons;
        }

        private static GameObject CreateSummonButton(Transform parent, SoulStoneData soulStone)
        {
            GameObject buttonGO = new GameObject($"{soulStone.StoneName} Button");
            buttonGO.transform.SetParent(parent, false);

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(600, 120);

            Image bgImage = buttonGO.AddComponent<Image>();
            bgImage.color = panelColor;

            Button button = buttonGO.AddComponent<Button>();
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.2f, 1.2f, 1.2f);
            colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f);
            button.colors = colors;

            GameObject iconGO = CreateIcon(buttonGO.transform);
            GameObject nameGO = CreateText(buttonGO.transform, "StoneName", soulStone.StoneName, 
                new Vector2(150, 10), new Vector2(-150, -10), TextAlignmentOptions.Left);
            GameObject countGO = CreateText(buttonGO.transform, "StoneCount", "0", 
                new Vector2(-150, 30), new Vector2(-10, -30), TextAlignmentOptions.Right);
            GameObject costGO = CreateText(buttonGO.transform, "CostText", $"Kosten: {soulStone.SummonCost}", 
                new Vector2(150, 30), new Vector2(-150, -80), TextAlignmentOptions.Left);
            GameObject starRangeGO = CreateText(buttonGO.transform, "StarRange", 
                GetStarRangeText(soulStone), 
                new Vector2(-150, -10), new Vector2(-10, -80), TextAlignmentOptions.Right);

            SummonButton summonButton = buttonGO.AddComponent<SummonButton>();
            SerializedObject so = new SerializedObject(summonButton);
            so.FindProperty("soulStone").objectReferenceValue = soulStone;
            so.FindProperty("summonButton").objectReferenceValue = button;
            so.FindProperty("stoneNameText").objectReferenceValue = nameGO.GetComponent<TextMeshProUGUI>();
            so.FindProperty("stoneCountText").objectReferenceValue = countGO.GetComponent<TextMeshProUGUI>();
            so.FindProperty("costText").objectReferenceValue = costGO.GetComponent<TextMeshProUGUI>();
            so.FindProperty("starRangeText").objectReferenceValue = starRangeGO.GetComponent<TextMeshProUGUI>();
            so.FindProperty("stoneIcon").objectReferenceValue = iconGO.GetComponent<Image>();
            so.FindProperty("buttonBackground").objectReferenceValue = bgImage;
            so.ApplyModifiedProperties();

            return buttonGO;
        }

        private static string GetStarRangeText(SoulStoneData soulStone)
        {
            var (min, max) = soulStone.GetStarRange();
            return $"{min}-{max} ★";
        }

        private static GameObject CreateIcon(Transform parent)
        {
            GameObject iconGO = new GameObject("StoneIcon");
            iconGO.transform.SetParent(parent, false);

            RectTransform rect = iconGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0.5f);
            rect.anchorMax = new Vector2(0, 0.5f);
            rect.anchoredPosition = new Vector2(60, 0);
            rect.sizeDelta = new Vector2(80, 80);

            Image image = iconGO.AddComponent<Image>();
            image.color = Color.white;
            image.preserveAspect = true;

            return iconGO;
        }

        private static GameObject CreateText(Transform parent, string name, string text, 
            Vector2 offsetMin, Vector2 offsetMax, TextAlignmentOptions alignment)
        {
            GameObject textGO = new GameObject(name);
            textGO.transform.SetParent(parent, false);

            RectTransform rect = textGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;

            TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 18;
            tmp.alignment = alignment;
            tmp.color = Color.white;

            return textGO;
        }

        private static GameObject CreateResultPanel(Transform parent)
        {
            GameObject panel = new GameObject("SummonResultPanel");
            panel.transform.SetParent(parent, false);

            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            Image bgImage = panel.AddComponent<Image>();
            bgImage.color = new Color(0, 0, 0, 0.8f);

            GameObject contentPanel = new GameObject("ContentPanel");
            contentPanel.transform.SetParent(panel.transform, false);

            RectTransform contentRect = contentPanel.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0.5f, 0.5f);
            contentRect.anchorMax = new Vector2(0.5f, 0.5f);
            contentRect.sizeDelta = new Vector2(500, 600);

            Image contentBg = contentPanel.AddComponent<Image>();
            contentBg.color = panelColor;

            GameObject monsterIcon = CreateResultIcon(contentPanel.transform);
            GameObject monsterName = CreateText(contentPanel.transform, "ResultMonsterName", "Monster Name",
                new Vector2(20, -280), new Vector2(-20, -220), TextAlignmentOptions.Center);
            GameObject monsterStars = CreateText(contentPanel.transform, "ResultMonsterStars", "★★★★★",
                new Vector2(20, -330), new Vector2(-20, -280), TextAlignmentOptions.Center);
            GameObject closeButton = CreateCloseButton(contentPanel.transform);

            panel.SetActive(false);

            return panel;
        }

        private static GameObject CreateResultIcon(Transform parent)
        {
            GameObject iconGO = new GameObject("ResultMonsterIcon");
            iconGO.transform.SetParent(parent, false);

            RectTransform rect = iconGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(0, 50);
            rect.sizeDelta = new Vector2(300, 300);

            Image image = iconGO.AddComponent<Image>();
            image.color = Color.white;
            image.preserveAspect = true;

            return iconGO;
        }

        private static GameObject CreateCloseButton(Transform parent)
        {
            GameObject buttonGO = new GameObject("CloseButton");
            buttonGO.transform.SetParent(parent, false);

            RectTransform rect = buttonGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0);
            rect.anchorMax = new Vector2(0.5f, 0);
            rect.anchoredPosition = new Vector2(0, 40);
            rect.sizeDelta = new Vector2(200, 50);

            Image bgImage = buttonGO.AddComponent<Image>();
            bgImage.color = buttonColor;

            Button button = buttonGO.AddComponent<Button>();

            GameObject textGO = new GameObject("Text");
            textGO.transform.SetParent(buttonGO.transform, false);

            RectTransform textRect = textGO.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = "Sluiten";
            tmp.fontSize = 20;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return buttonGO;
        }

        private static GameObject CreateFeedbackText(Transform parent)
        {
            GameObject feedbackGO = new GameObject("FeedbackText");
            feedbackGO.transform.SetParent(parent, false);

            RectTransform rect = feedbackGO.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.anchoredPosition = new Vector2(0, 50);
            rect.sizeDelta = new Vector2(-40, 60);

            TextMeshProUGUI tmp = feedbackGO.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = 22;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.green;
            tmp.fontStyle = FontStyles.Bold;

            feedbackGO.SetActive(false);

            return feedbackGO;
        }

        private static void LinkSummonUIReferences(SummonUI summonUI, GameObject[] buttons, 
            GameObject resultPanel, GameObject feedbackText)
        {
            SerializedObject so = new SerializedObject(summonUI);

            SerializedProperty buttonsProp = so.FindProperty("summonButtons");
            buttonsProp.arraySize = buttons.Length;
            for (int i = 0; i < buttons.Length; i++)
            {
                buttonsProp.GetArrayElementAtIndex(i).objectReferenceValue = 
                    buttons[i].GetComponent<SummonButton>();
            }

            so.FindProperty("summonResultPanel").objectReferenceValue = resultPanel;

            Transform contentPanel = resultPanel.transform.Find("ContentPanel");
            if (contentPanel != null)
            {
                so.FindProperty("resultMonsterIcon").objectReferenceValue = 
                    contentPanel.Find("ResultMonsterIcon")?.GetComponent<Image>();
                so.FindProperty("resultMonsterName").objectReferenceValue = 
                    contentPanel.Find("ResultMonsterName")?.GetComponent<TextMeshProUGUI>();
                so.FindProperty("resultMonsterStars").objectReferenceValue = 
                    contentPanel.Find("ResultMonsterStars")?.GetComponent<TextMeshProUGUI>();
                so.FindProperty("closeResultButton").objectReferenceValue = 
                    contentPanel.Find("CloseButton")?.GetComponent<Button>();
            }

            so.FindProperty("feedbackText").objectReferenceValue = 
                feedbackText.GetComponent<TextMeshProUGUI>();

            so.ApplyModifiedProperties();
        }

        private static void LinkInventoryUIReferences(InventoryUI inventoryUI, GameObject summonPanel)
        {
            SerializedObject so = new SerializedObject(inventoryUI);

            SerializedProperty summonTabProp = so.FindProperty("summonTabButton");
            SerializedProperty summonPanelProp = so.FindProperty("summonPanel");

            GameObject summonTab = GameObject.Find("SummonTab");
            if (summonTab != null)
            {
                Button summonTabButton = summonTab.GetComponent<Button>();
                if (summonTabButton != null)
                {
                    summonTabProp.objectReferenceValue = summonTabButton;
                }
            }

            summonPanelProp.objectReferenceValue = summonPanel;

            so.ApplyModifiedProperties();

            Debug.Log("✓ InventoryUI references gekoppeld aan SummonTab en SummonPanel");
        }
    }
}
