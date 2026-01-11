using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.Inventory.UI;

namespace Soulcast.Inventory.Editor
{
    public class InventoryUIGenerator : EditorWindow
    {
        private static Color backgroundColor = new Color(0.2f, 0.2f, 0.25f);
        private static Color panelColor = new Color(0.15f, 0.15f, 0.2f);
        private static Color buttonColor = new Color(0.3f, 0.4f, 0.6f);
        private static Color tabActiveColor = new Color(0.4f, 0.6f, 0.8f);

        [MenuItem("Soul Casters/UI/Generate Inventory UI")]
        public static void ShowWindow()
        {
            GetWindow<InventoryUIGenerator>("Inventory UI Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Inventory UI Generator", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Dit genereert automatisch een complete Inventory UI in je actieve scene:\n\n" +
                "• Canvas met InventoryUI component\n" +
                "• Currency displays (Soul Coins & Crystals)\n" +
                "• Tab systeem (Monsters, Skills, Runes, Materials)\n" +
                "• List views voor alle inventory items\n" +
                "• Monster detail panel\n" +
                "• Alle references automatisch ingesteld",
                MessageType.Info);

            EditorGUILayout.Space();

            if (GUILayout.Button("Generate Inventory UI", GUILayout.Height(40)))
            {
                GenerateInventoryUI();
            }

            EditorGUILayout.Space();

            EditorGUILayout.HelpBox(
                "Na generatie:\n" +
                "1. Maak prefabs voor MonsterItem, SkillItem, RuneItem en MaterialItem\n" +
                "2. Assign deze in de InventoryUI component\n" +
                "3. Customize kleuren en layout naar wens",
                MessageType.Info);
        }

        private static void GenerateInventoryUI()
        {
            if (FindFirstObjectByType<Canvas>() != null && 
                !EditorUtility.DisplayDialog("Canvas Found", 
                    "Er bestaat al een Canvas in de scene. Wil je toch een nieuwe Inventory UI aanmaken?", 
                    "Ja", "Annuleer"))
            {
                return;
            }

            GameObject canvasGO = CreateCanvas();
            GameObject inventoryUI = CreateInventoryUIStructure(canvasGO.transform);
            
            InventoryUI inventoryUIComponent = inventoryUI.GetComponent<InventoryUI>();
            LinkReferences(inventoryUI, inventoryUIComponent);

            InventoryInputHandler inputHandler = canvasGO.AddComponent<InventoryInputHandler>();
            SerializedObject inputHandlerSO = new SerializedObject(inputHandler);
            SerializedProperty inventoryUIProp = inputHandlerSO.FindProperty("inventoryUI");
            if (inventoryUIProp != null)
            {
                inventoryUIProp.objectReferenceValue = inventoryUI;
            }
            inputHandlerSO.ApplyModifiedProperties();

            Selection.activeGameObject = inventoryUI;
            EditorGUIUtility.PingObject(inventoryUI);

            Debug.Log("✓ Inventory UI gegenereerd! Druk 'I' om te openen/sluiten. Assign nu de item prefabs in de InventoryUI component.");
        }

        private static GameObject CreateCanvas()
        {
            GameObject canvasGO = new GameObject("InventoryCanvas");
            Canvas canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGO.AddComponent<GraphicRaycaster>();

            return canvasGO;
        }

        private static GameObject CreateInventoryUIStructure(Transform parent)
        {
            GameObject inventoryUI = new GameObject("InventoryUI");
            inventoryUI.transform.SetParent(parent, false);
            
            RectTransform rt = inventoryUI.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            Image bg = inventoryUI.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.8f);

            InventoryUI uiComponent = inventoryUI.AddComponent<InventoryUI>();

            GameObject mainPanel = CreateMainPanel(inventoryUI.transform);
            CreateCurrencyPanel(mainPanel.transform);
            CreateTabButtons(mainPanel.transform);
            CreateTabPanels(mainPanel.transform);

            return inventoryUI;
        }

        private static GameObject CreateMainPanel(Transform parent)
        {
            GameObject panel = new GameObject("MainPanel");
            panel.transform.SetParent(parent, false);

            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(1200, 800);

            Image img = panel.AddComponent<Image>();
            img.color = backgroundColor;

            return panel;
        }

        private static void CreateCurrencyPanel(Transform parent)
        {
            GameObject currencyPanel = new GameObject("CurrencyPanel");
            currencyPanel.transform.SetParent(parent, false);

            RectTransform rt = currencyPanel.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, 0);
            rt.sizeDelta = new Vector2(0, 80);

            Image img = currencyPanel.AddComponent<Image>();
            img.color = panelColor;

            CreateCurrencyDisplay(currencyPanel.transform, "SoulCoinsDisplay", new Vector2(-300, -40), "Soul Coins:");
            CreateCurrencyDisplay(currencyPanel.transform, "CrystalsDisplay", new Vector2(300, -40), "Crystals:");
        }

        private static void CreateCurrencyDisplay(Transform parent, string name, Vector2 position, string label)
        {
            GameObject display = new GameObject(name);
            display.transform.SetParent(parent, false);

            RectTransform rt = display.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = new Vector2(300, 50);

            GameObject labelGO = CreateTextElement(display.transform, "Label", new Vector2(-75, 0), new Vector2(150, 50), label, TextAlignmentOptions.MidlineRight);
            GameObject valueGO = CreateTextElement(display.transform, "Value", new Vector2(75, 0), new Vector2(150, 50), "0", TextAlignmentOptions.MidlineLeft);

            TextMeshProUGUI valueText = valueGO.GetComponent<TextMeshProUGUI>();
            valueText.fontStyle = FontStyles.Bold;
            valueText.fontSize = 28;
            valueText.color = Color.yellow;
        }

        private static void CreateTabButtons(Transform parent)
        {
            GameObject tabPanel = new GameObject("TabButtons");
            tabPanel.transform.SetParent(parent, false);

            RectTransform rt = tabPanel.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.anchoredPosition = new Vector2(0, -80);
            rt.sizeDelta = new Vector2(0, 60);

            HorizontalLayoutGroup layout = tabPanel.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.padding = new RectOffset(20, 20, 10, 10);
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = true;

            CreateTabButton(tabPanel.transform, "MonstersTab", "Monsters");
            CreateTabButton(tabPanel.transform, "SkillsTab", "Skills");
            CreateTabButton(tabPanel.transform, "RunesTab", "Runes");
            CreateTabButton(tabPanel.transform, "MaterialsTab", "Materials");
        }

        private static GameObject CreateTabButton(Transform parent, string name, string label)
        {
            GameObject button = new GameObject(name);
            button.transform.SetParent(parent, false);

            Image img = button.AddComponent<Image>();
            img.color = buttonColor;

            Button btn = button.AddComponent<Button>();
            btn.targetGraphic = img;

            GameObject text = CreateTextElement(button.transform, "Text", Vector2.zero, new Vector2(0, 0), label, TextAlignmentOptions.Center);
            RectTransform textRt = text.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.sizeDelta = Vector2.zero;

            TextMeshProUGUI tmp = text.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = 24;
            tmp.fontStyle = FontStyles.Bold;

            return button;
        }

        private static void CreateTabPanels(Transform parent)
        {
            GameObject contentArea = new GameObject("ContentArea");
            contentArea.transform.SetParent(parent, false);

            RectTransform rt = contentArea.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(20, 20);
            rt.offsetMax = new Vector2(-20, -150);

            CreateMonstersPanel(contentArea.transform);
            CreateSkillsPanel(contentArea.transform);
            CreateRunesPanel(contentArea.transform);
            CreateMaterialsPanel(contentArea.transform);
        }

        private static GameObject CreateMonstersPanel(Transform parent)
        {
            GameObject panel = CreateTabPanel(parent, "MonstersPanel");

            GameObject leftPanel = new GameObject("LeftPanel");
            leftPanel.transform.SetParent(panel.transform, false);
            RectTransform leftRt = leftPanel.AddComponent<RectTransform>();
            leftRt.anchorMin = new Vector2(0, 0);
            leftRt.anchorMax = new Vector2(0.6f, 1);
            leftRt.sizeDelta = Vector2.zero;

            CreateScrollView(leftPanel.transform, "MonsterList");

            GameObject rightPanel = new GameObject("RightPanel");
            rightPanel.transform.SetParent(panel.transform, false);
            RectTransform rightRt = rightPanel.AddComponent<RectTransform>();
            rightRt.anchorMin = new Vector2(0.6f, 0);
            rightRt.anchorMax = new Vector2(1, 1);
            rightRt.offsetMin = new Vector2(10, 0);
            rightRt.sizeDelta = Vector2.zero;

            CreateMonsterDetailsPanel(rightPanel.transform);

            return panel;
        }

        private static GameObject CreateSkillsPanel(Transform parent)
        {
            GameObject panel = CreateTabPanel(parent, "SkillsPanel");
            panel.SetActive(false);
            CreateScrollView(panel.transform, "SkillList");
            return panel;
        }

        private static GameObject CreateRunesPanel(Transform parent)
        {
            GameObject panel = CreateTabPanel(parent, "RunesPanel");
            panel.SetActive(false);
            CreateScrollView(panel.transform, "RuneList");
            return panel;
        }

        private static GameObject CreateMaterialsPanel(Transform parent)
        {
            GameObject panel = CreateTabPanel(parent, "MaterialsPanel");
            panel.SetActive(false);
            CreateScrollView(panel.transform, "MaterialList");
            return panel;
        }

        private static GameObject CreateTabPanel(Transform parent, string name)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);

            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            return panel;
        }

        private static GameObject CreateScrollView(Transform parent, string name)
        {
            GameObject scrollView = new GameObject(name);
            scrollView.transform.SetParent(parent, false);

            RectTransform rt = scrollView.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            Image img = scrollView.AddComponent<Image>();
            img.color = panelColor;

            ScrollRect scroll = scrollView.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;

            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollView.transform, false);
            RectTransform viewportRt = viewport.AddComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.sizeDelta = Vector2.zero;
            viewportRt.pivot = new Vector2(0, 1);

            Image viewportImg = viewport.AddComponent<Image>();
            viewportImg.color = new Color(0, 0, 0, 0);

            Mask mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = false;

            GameObject content = new GameObject("Content");
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRt = content.AddComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.sizeDelta = new Vector2(0, 0);

            VerticalLayoutGroup layout = content.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5;
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.childControlWidth = true;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewportRt;
            scroll.content = contentRt;

            return scrollView;
        }

        private static void CreateMonsterDetailsPanel(Transform parent)
        {
            GameObject detailsPanel = new GameObject("MonsterDetailsPanel");
            detailsPanel.transform.SetParent(parent, false);

            RectTransform rt = detailsPanel.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;

            Image img = detailsPanel.AddComponent<Image>();
            img.color = panelColor;

            detailsPanel.SetActive(false);

            CreateTextElement(detailsPanel.transform, "MonsterNameText", new Vector2(0, 250), new Vector2(350, 50), "Monster Name", TextAlignmentOptions.Center);
            CreateTextElement(detailsPanel.transform, "MonsterLevelText", new Vector2(0, 200), new Vector2(350, 40), "Level 1", TextAlignmentOptions.Center);
            CreateTextElement(detailsPanel.transform, "MonsterStarsText", new Vector2(0, 160), new Vector2(350, 40), "★★★", TextAlignmentOptions.Center);

            GameObject icon = new GameObject("MonsterIcon");
            icon.transform.SetParent(detailsPanel.transform, false);
            RectTransform iconRt = icon.AddComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.5f);
            iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.pivot = new Vector2(0.5f, 0.5f);
            iconRt.anchoredPosition = new Vector2(0, 0);
            iconRt.sizeDelta = new Vector2(200, 200);

            Image iconImg = icon.AddComponent<Image>();
            iconImg.color = new Color(0.5f, 0.5f, 0.5f);
        }

        private static GameObject CreateTextElement(Transform parent, string name, Vector2 position, Vector2 size, string text, TextAlignmentOptions alignment)
        {
            GameObject textGO = new GameObject(name);
            textGO.transform.SetParent(parent, false);

            RectTransform rt = textGO.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = position;
            rt.sizeDelta = size;

            TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 20;
            tmp.color = Color.white;
            tmp.alignment = alignment;

            return textGO;
        }

        private static void LinkReferences(GameObject inventoryUI, InventoryUI component)
        {
            SerializedObject so = new SerializedObject(component);

            LinkProperty(so, "soulCoinsText", inventoryUI.transform.Find("MainPanel/CurrencyPanel/SoulCoinsDisplay/Value"));
            LinkProperty(so, "crystalsText", inventoryUI.transform.Find("MainPanel/CurrencyPanel/CrystalsDisplay/Value"));

            LinkProperty(so, "monstersTabButton", inventoryUI.transform.Find("MainPanel/TabButtons/MonstersTab"));
            LinkProperty(so, "skillsTabButton", inventoryUI.transform.Find("MainPanel/TabButtons/SkillsTab"));
            LinkProperty(so, "runesTabButton", inventoryUI.transform.Find("MainPanel/TabButtons/RunesTab"));
            LinkProperty(so, "materialsTabButton", inventoryUI.transform.Find("MainPanel/TabButtons/MaterialsTab"));

            LinkProperty(so, "monstersPanel", inventoryUI.transform.Find("MainPanel/ContentArea/MonstersPanel"));
            LinkProperty(so, "skillsPanel", inventoryUI.transform.Find("MainPanel/ContentArea/SkillsPanel"));
            LinkProperty(so, "runesPanel", inventoryUI.transform.Find("MainPanel/ContentArea/RunesPanel"));
            LinkProperty(so, "materialsPanel", inventoryUI.transform.Find("MainPanel/ContentArea/MaterialsPanel"));

            LinkProperty(so, "monsterListContent", inventoryUI.transform.Find("MainPanel/ContentArea/MonstersPanel/LeftPanel/MonsterList/Viewport/Content"));
            LinkProperty(so, "skillListContent", inventoryUI.transform.Find("MainPanel/ContentArea/SkillsPanel/SkillList/Viewport/Content"));
            LinkProperty(so, "runeListContent", inventoryUI.transform.Find("MainPanel/ContentArea/RunesPanel/RuneList/Viewport/Content"));
            LinkProperty(so, "materialListContent", inventoryUI.transform.Find("MainPanel/ContentArea/MaterialsPanel/MaterialList/Viewport/Content"));

            LinkProperty(so, "monsterDetailsPanel", inventoryUI.transform.Find("MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel"));
            LinkProperty(so, "monsterNameText", inventoryUI.transform.Find("MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/MonsterNameText"));
            LinkProperty(so, "monsterLevelText", inventoryUI.transform.Find("MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/MonsterLevelText"));
            LinkProperty(so, "monsterStarsText", inventoryUI.transform.Find("MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/MonsterStarsText"));
            LinkProperty(so, "monsterIconImage", inventoryUI.transform.Find("MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/MonsterIcon"));

            so.ApplyModifiedProperties();
        }

        private static void LinkProperty(SerializedObject so, string propertyName, Transform target)
        {
            if (target == null)
            {
                Debug.LogWarning($"Could not find target for property: {propertyName}");
                return;
            }

            SerializedProperty prop = so.FindProperty(propertyName);
            if (prop != null)
            {
                if (prop.propertyType == SerializedPropertyType.ObjectReference)
                {
                    Component component = null;
                    
                    if (propertyName.EndsWith("Text"))
                        component = target.GetComponent<TextMeshProUGUI>();
                    else if (propertyName.EndsWith("Button"))
                        component = target.GetComponent<Button>();
                    else if (propertyName.EndsWith("Panel"))
                        prop.objectReferenceValue = target.gameObject;
                    else if (propertyName.EndsWith("Content"))
                        prop.objectReferenceValue = target.gameObject;
                    else if (propertyName.EndsWith("Image"))
                        component = target.GetComponent<Image>();

                    if (component != null)
                        prop.objectReferenceValue = component;
                }
            }
        }
    }
}
