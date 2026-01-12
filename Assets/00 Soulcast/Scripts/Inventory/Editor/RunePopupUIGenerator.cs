using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Inventory.UI;

namespace Soulcast.Inventory.Editor
{
    public class RunePopupUIGenerator : EditorWindow
    {
        [MenuItem("Soulcast/Generate Rune Popup UI")]
        public static void ShowWindow()
        {
            GetWindow<RunePopupUIGenerator>("Rune Popup UI Generator");
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "This tool will generate:\n" +
                "• RuneSubStatItem prefab\n" +
                "• RunePopupPanel prefab\n" +
                "• RunePopupManager on InventoryCanvas",
                MessageType.Info
            );

            EditorGUILayout.Space();

            if (GUILayout.Button("Generate Rune Popup UI", GUILayout.Height(40)))
            {
                GenerateRunePopupUI();
            }

            EditorGUILayout.Space();
            EditorGUILayout.HelpBox(
                "After generation:\n" +
                "1. RunePopupPanel prefab created in Prefabs/UI/Inventory\n" +
                "2. RunePopupManager added to InventoryCanvas\n" +
                "3. Assign RuneRarityDatabase in prefab\n" +
                "4. Test in Play Mode",
                MessageType.Info
            );
        }

        private static void GenerateRunePopupUI()
        {
            CreateSubStatItemPrefab();
            GameObject popupPrefab = CreateRunePopupPrefab();
            SetupRunePopupManager(popupPrefab);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateSubStatItemPrefab()
        {
            GameObject subStatItem = new GameObject("RuneSubStatItem");
            
            RectTransform rt = subStatItem.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(300, 30);
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);

            HorizontalLayoutGroup hlg = subStatItem.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 5, 5);
            hlg.spacing = 10;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;

            GameObject statName = new GameObject("StatName");
            statName.transform.SetParent(subStatItem.transform, false);
            RectTransform statNameRT = statName.AddComponent<RectTransform>();
            statNameRT.sizeDelta = new Vector2(150, 20);
            
            TextMeshProUGUI statNameText = statName.AddComponent<TextMeshProUGUI>();
            statNameText.text = "ATK";
            statNameText.fontSize = 16;
            statNameText.color = new Color(0.8f, 0.8f, 0.8f, 1f);
            statNameText.alignment = TextAlignmentOptions.MidlineLeft;
            statNameText.raycastTarget = false;

            GameObject statValue = new GameObject("StatValue");
            statValue.transform.SetParent(subStatItem.transform, false);
            RectTransform statValueRT = statValue.AddComponent<RectTransform>();
            statValueRT.sizeDelta = new Vector2(100, 20);
            
            TextMeshProUGUI statValueText = statValue.AddComponent<TextMeshProUGUI>();
            statValueText.text = "+15%";
            statValueText.fontSize = 16;
            statValueText.color = Color.white;
            statValueText.alignment = TextAlignmentOptions.MidlineRight;
            statValueText.fontStyle = FontStyles.Bold;
            statValueText.raycastTarget = false;

            RuneSubStatItem subStatComponent = subStatItem.AddComponent<RuneSubStatItem>();
            
            SerializedObject so = new SerializedObject(subStatComponent);
            so.FindProperty("statNameText").objectReferenceValue = statNameText;
            so.FindProperty("statValueText").objectReferenceValue = statValueText;
            so.ApplyModifiedProperties();

            string prefabPath = "Assets/00 Soulcast/Prefabs/UI/Inventory/RuneSubStatItem.prefab";
            string directory = System.IO.Path.GetDirectoryName(prefabPath);
            
            if (!AssetDatabase.IsValidFolder(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            PrefabUtility.SaveAsPrefabAsset(subStatItem, prefabPath);
            DestroyImmediate(subStatItem);
            
            Debug.Log($"✓ RuneSubStatItem prefab created at {prefabPath}");
        }

        private static GameObject CreateRunePopupPrefab()
        {
            GameObject popupPanel = new GameObject("RunePopupPanel");
            SetupPopupPanelLayout(popupPanel);

            GameObject background = CreateBackground(popupPanel.transform);
            GameObject header = CreateHeader(popupPanel.transform);
            GameObject mainStatPanel = CreateMainStatPanel(popupPanel.transform);
            GameObject subStatsPanel = CreateSubStatsPanel(popupPanel.transform);
            GameObject setBonusPanel = CreateSetBonusPanel(popupPanel.transform);
            GameObject currencyPanel = CreateCurrencyPanel(popupPanel.transform);
            GameObject buttonsPanel = CreateButtonsPanel(popupPanel.transform);

            RunePopup runePopup = popupPanel.AddComponent<RunePopup>();
            LinkRunePopupReferences(runePopup, popupPanel, header, mainStatPanel, subStatsPanel, setBonusPanel, currencyPanel, buttonsPanel);

            popupPanel.SetActive(true);

            string prefabPath = "Assets/00 Soulcast/Prefabs/UI/Inventory/RunePopupPanel.prefab";
            string directory = System.IO.Path.GetDirectoryName(prefabPath);
            
            if (!AssetDatabase.IsValidFolder(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(popupPanel, prefabPath);
            DestroyImmediate(popupPanel);

            Debug.Log($"✓ RunePopupPanel prefab created at {prefabPath}!");
            
            return prefab;
        }

        private static void SetupRunePopupManager(GameObject popupPrefab)
        {
            GameObject canvas = GameObject.Find("InventoryCanvas");
            if (canvas == null)
            {
                Debug.LogWarning("InventoryCanvas not found! Please add RunePopupManager manually.");
                return;
            }

            RunePopupManager existingManager = canvas.GetComponent<RunePopupManager>();
            if (existingManager != null)
            {
                DestroyImmediate(existingManager);
            }

            RunePopupManager manager = canvas.AddComponent<RunePopupManager>();
            
            SerializedObject so = new SerializedObject(manager);
            so.FindProperty("runePopupPrefab").objectReferenceValue = popupPrefab;
            so.FindProperty("popupParent").objectReferenceValue = canvas.transform;
            so.ApplyModifiedProperties();

            Debug.Log("✓ RunePopupManager added to InventoryCanvas!");
            EditorUtility.SetDirty(canvas);
        }

        private static GameObject CreatePanel(string name, Transform parent)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            
            return panel;
        }

        private static void SetupPopupPanelLayout(GameObject popupPanel)
        {
            RectTransform rt = popupPanel.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(500, 700);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup vlg = popupPanel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(20, 20, 20, 20);
            vlg.spacing = 15;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
        }

        private static GameObject CreateBackground(Transform parent)
        {
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(parent, false);
            bg.transform.SetAsFirstSibling();
            
            RectTransform rt = bg.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            
            Image img = bg.AddComponent<Image>();
            img.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);
            img.raycastTarget = true;
            
            return bg;
        }

        private static GameObject CreateHeader(Transform parent)
        {
            GameObject header = new GameObject("Header");
            header.transform.SetParent(parent, false);
            
            RectTransform headerRT = header.AddComponent<RectTransform>();
            headerRT.sizeDelta = new Vector2(0, 120);
            
            HorizontalLayoutGroup hlg = header.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(10, 10, 10, 10);
            hlg.spacing = 15;
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childControlWidth = false;
            hlg.childControlHeight = false;

            GameObject iconContainer = new GameObject("IconContainer");
            iconContainer.transform.SetParent(header.transform, false);
            RectTransform iconRT = iconContainer.AddComponent<RectTransform>();
            iconRT.sizeDelta = new Vector2(100, 100);
            
            GameObject rarityBG = new GameObject("RuneRarityBackground");
            rarityBG.transform.SetParent(iconContainer.transform, false);
            RectTransform rarityRT = rarityBG.AddComponent<RectTransform>();
            rarityRT.anchorMin = Vector2.zero;
            rarityRT.anchorMax = Vector2.one;
            rarityRT.sizeDelta = Vector2.zero;
            Image rarityImg = rarityBG.AddComponent<Image>();
            rarityImg.raycastTarget = false;

            GameObject icon = new GameObject("RuneIcon");
            icon.transform.SetParent(iconContainer.transform, false);
            RectTransform iconChildRT = icon.AddComponent<RectTransform>();
            iconChildRT.anchorMin = Vector2.zero;
            iconChildRT.anchorMax = Vector2.one;
            iconChildRT.sizeDelta = new Vector2(-10, -10);
            Image iconImg = icon.AddComponent<Image>();
            iconImg.raycastTarget = false;

            GameObject textContainer = new GameObject("TextContainer");
            textContainer.transform.SetParent(header.transform, false);
            RectTransform textRT = textContainer.AddComponent<RectTransform>();
            textRT.sizeDelta = new Vector2(320, 100);
            
            VerticalLayoutGroup textVLG = textContainer.AddComponent<VerticalLayoutGroup>();
            textVLG.spacing = 5;
            textVLG.childAlignment = TextAnchor.MiddleLeft;
            textVLG.childControlWidth = true;
            textVLG.childControlHeight = false;

            GameObject runeName = CreateText("RuneNameText", textContainer.transform, "+0 Energy Rune (1) - Common", 18, FontStyles.Bold);
            GameObject runeLevel = CreateText("RuneLevelText", textContainer.transform, "Level 0/15", 16, FontStyles.Normal);

            return header;
        }

        private static GameObject CreateMainStatPanel(Transform parent)
        {
            GameObject panel = new GameObject("MainStatPanel");
            panel.transform.SetParent(parent, false);
            
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 60);
            
            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
            
            VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(15, 15, 10, 10);
            vlg.spacing = 5;
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            GameObject mainStatName = CreateText("MainStatName", panel.transform, "Main Stat: HP", 14, FontStyles.Normal);
            SetTextColor(mainStatName, new Color(0.7f, 0.7f, 0.7f, 1f));

            GameObject valuesRow = new GameObject("ValuesRow");
            valuesRow.transform.SetParent(panel.transform, false);
            RectTransform valuesRT = valuesRow.AddComponent<RectTransform>();
            valuesRT.sizeDelta = new Vector2(0, 24);
            
            HorizontalLayoutGroup valuesHLG = valuesRow.AddComponent<HorizontalLayoutGroup>();
            valuesHLG.spacing = 10;
            valuesHLG.childAlignment = TextAnchor.MiddleLeft;
            valuesHLG.childControlWidth = false;
            valuesHLG.childControlHeight = false;

            GameObject currentValue = CreateText("MainStatCurrentValue", valuesRow.transform, "+375", 20, FontStyles.Bold);
            SetTextColor(currentValue, new Color(0.4f, 1f, 0.4f, 1f));
            
            GameObject nextValue = CreateText("MainStatNextValue", valuesRow.transform, "▶ +394", 18, FontStyles.Normal);
            SetTextColor(nextValue, new Color(1f, 1f, 0.4f, 1f));

            return panel;
        }

        private static GameObject CreateSubStatsPanel(Transform parent)
        {
            GameObject panel = new GameObject("SubStatsPanel");
            panel.transform.SetParent(parent, false);
            
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 180);
            
            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.12f, 0.17f, 0.8f);
            
            VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(15, 15, 10, 10);
            vlg.spacing = 5;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            GameObject title = CreateText("SubStatsTitle", panel.transform, "Sub Stats", 16, FontStyles.Bold);
            SetTextAlignment(title, TextAlignmentOptions.Center);
            
            GameObject container = new GameObject("SubStatsContainer");
            container.transform.SetParent(panel.transform, false);
            RectTransform containerRT = container.AddComponent<RectTransform>();
            containerRT.sizeDelta = new Vector2(0, 120);
            
            VerticalLayoutGroup containerVLG = container.AddComponent<VerticalLayoutGroup>();
            containerVLG.spacing = 3;
            containerVLG.childAlignment = TextAnchor.UpperCenter;
            containerVLG.childControlWidth = true;
            containerVLG.childControlHeight = false;

            return panel;
        }

        private static GameObject CreateSetBonusPanel(Transform parent)
        {
            GameObject panel = new GameObject("SetBonusPanel");
            panel.transform.SetParent(parent, false);
            
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 50);
            
            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.15f, 0.15f, 0.2f, 0.8f);
            
            VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(15, 15, 10, 10);
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            GameObject setBonusText = CreateText("SetBonusText", panel.transform, "Set (4): +15% HP", 15, FontStyles.Bold);
            SetTextAlignment(setBonusText, TextAlignmentOptions.Center);
            SetTextColor(setBonusText, new Color(0.6f, 0.9f, 1f, 1f));

            return panel;
        }

        private static GameObject CreateCurrencyPanel(Transform parent)
        {
            GameObject panel = new GameObject("CurrencyPanel");
            panel.transform.SetParent(parent, false);
            
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 60);
            
            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0.12f, 0.12f, 0.17f, 0.8f);
            
            VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(15, 15, 10, 10);
            vlg.spacing = 5;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            GameObject currentCoins = CreateText("CurrentCoinsText", panel.transform, "Current: 10,000", 14, FontStyles.Normal);
            SetTextAlignment(currentCoins, TextAlignmentOptions.Center);
            
            GameObject upgradeCost = CreateText("UpgradeCostText", panel.transform, "Cost: 500", 16, FontStyles.Bold);
            SetTextAlignment(upgradeCost, TextAlignmentOptions.Center);
            SetTextColor(upgradeCost, new Color(1f, 0.85f, 0.4f, 1f));

            return panel;
        }

        private static GameObject CreateButtonsPanel(Transform parent)
        {
            GameObject panel = new GameObject("ButtonsPanel");
            panel.transform.SetParent(parent, false);
            
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 120);
            
            VerticalLayoutGroup vlg = panel.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 10;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;

            GameObject powerUpBtn = CreateButton("PowerUpButton", panel.transform, "Power Up", new Color(0.2f, 0.6f, 0.2f, 1f));
            GameObject powerUp10xBtn = CreateButton("PowerUp10xButton", panel.transform, "Power Up 10x", new Color(0.2f, 0.5f, 0.7f, 1f));
            
            GameObject bottomRow = new GameObject("BottomRow");
            bottomRow.transform.SetParent(panel.transform, false);
            RectTransform bottomRT = bottomRow.AddComponent<RectTransform>();
            bottomRT.sizeDelta = new Vector2(0, 40);
            
            HorizontalLayoutGroup bottomHLG = bottomRow.AddComponent<HorizontalLayoutGroup>();
            bottomHLG.spacing = 10;
            bottomHLG.childAlignment = TextAnchor.MiddleCenter;
            bottomHLG.childControlWidth = true;
            bottomHLG.childControlHeight = false;
            bottomHLG.childForceExpandWidth = true;

            GameObject sellBtn = CreateButton("SellButton", bottomRow.transform, "Sell", new Color(0.7f, 0.3f, 0.3f, 1f));
            GameObject closeBtn = CreateButton("CloseButton", bottomRow.transform, "Close", new Color(0.3f, 0.3f, 0.3f, 1f));

            return panel;
        }

        private static GameObject CreateText(string name, Transform parent, string text, float fontSize, FontStyles fontStyle)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            
            RectTransform rt = textObj.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, fontSize + 4);
            
            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = Color.white;
            tmp.fontStyle = fontStyle;
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.raycastTarget = false;
            
            return textObj;
        }

        private static void SetTextColor(GameObject textObj, Color color)
        {
            TextMeshProUGUI tmp = textObj.GetComponent<TextMeshProUGUI>();
            if (tmp != null) tmp.color = color;
        }

        private static void SetTextAlignment(GameObject textObj, TextAlignmentOptions alignment)
        {
            TextMeshProUGUI tmp = textObj.GetComponent<TextMeshProUGUI>();
            if (tmp != null) tmp.alignment = alignment;
        }

        private static GameObject CreateButton(string name, Transform parent, string text, Color color)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            
            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(0, 40);
            
            Image img = btnObj.AddComponent<Image>();
            img.color = color;
            
            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(btnObj.transform, false);
            RectTransform textRT = textObj.AddComponent<RectTransform>();
            textRT.anchorMin = Vector2.zero;
            textRT.anchorMax = Vector2.one;
            textRT.sizeDelta = Vector2.zero;
            
            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 18;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            
            return btnObj;
        }

        private static void LinkRunePopupReferences(RunePopup runePopup, GameObject popupPanel, GameObject header, 
            GameObject mainStatPanel, GameObject subStatsPanel, GameObject setBonusPanel, GameObject currencyPanel, GameObject buttonsPanel)
        {
            SerializedObject so = new SerializedObject(runePopup);
            
            so.FindProperty("popupPanel").objectReferenceValue = popupPanel;
            
            so.FindProperty("runeIcon").objectReferenceValue = header.transform.Find("IconContainer/RuneIcon").GetComponent<Image>();
            so.FindProperty("runeRarityBackground").objectReferenceValue = header.transform.Find("IconContainer/RuneRarityBackground").GetComponent<Image>();
            so.FindProperty("runeNameText").objectReferenceValue = header.transform.Find("TextContainer/RuneNameText").GetComponent<TextMeshProUGUI>();
            so.FindProperty("runeLevelText").objectReferenceValue = header.transform.Find("TextContainer/RuneLevelText").GetComponent<TextMeshProUGUI>();
            
            so.FindProperty("mainStatNameText").objectReferenceValue = mainStatPanel.transform.Find("MainStatName").GetComponent<TextMeshProUGUI>();
            so.FindProperty("mainStatCurrentValueText").objectReferenceValue = mainStatPanel.transform.Find("ValuesRow/MainStatCurrentValue").GetComponent<TextMeshProUGUI>();
            so.FindProperty("mainStatNextValueText").objectReferenceValue = mainStatPanel.transform.Find("ValuesRow/MainStatNextValue").GetComponent<TextMeshProUGUI>();
            
            so.FindProperty("subStatsContainer").objectReferenceValue = subStatsPanel.transform.Find("SubStatsContainer");
            
            GameObject subStatPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/00 Soulcast/Prefabs/UI/Inventory/RuneSubStatItem.prefab");
            so.FindProperty("subStatItemPrefab").objectReferenceValue = subStatPrefab;
            
            so.FindProperty("setBonusText").objectReferenceValue = setBonusPanel.transform.Find("SetBonusText").GetComponent<TextMeshProUGUI>();
            
            so.FindProperty("currentCoinsText").objectReferenceValue = currencyPanel.transform.Find("CurrentCoinsText").GetComponent<TextMeshProUGUI>();
            so.FindProperty("upgradeCostText").objectReferenceValue = currencyPanel.transform.Find("UpgradeCostText").GetComponent<TextMeshProUGUI>();
            
            so.FindProperty("powerUpButton").objectReferenceValue = buttonsPanel.transform.Find("PowerUpButton").GetComponent<Button>();
            so.FindProperty("powerUp10xButton").objectReferenceValue = buttonsPanel.transform.Find("PowerUp10xButton").GetComponent<Button>();
            so.FindProperty("sellButton").objectReferenceValue = buttonsPanel.transform.Find("BottomRow/SellButton").GetComponent<Button>();
            so.FindProperty("closeButton").objectReferenceValue = buttonsPanel.transform.Find("BottomRow/CloseButton").GetComponent<Button>();
            
            so.ApplyModifiedProperties();
        }
    }
}
