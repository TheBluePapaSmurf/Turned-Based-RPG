using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using Soulcast.Inventory.UI;

namespace Soulcast.Editor
{
    public class RunePanelGenerator : EditorWindow
    {
        private const string SCENE_PATH = "Assets/00 Soulcast/Scenes/Cave 01.unity";
        private const string RUNE_PANEL_PATH = "/InventoryCanvas/InventoryUI/MainPanel/ContentArea/MonstersPanel/RightPanel/MonsterDetailsPanel/ContentArea/RunePanel";
        private const string LEFT_PANEL_PATH = "/InventoryCanvas/InventoryUI/MainPanel/ContentArea/MonstersPanel/LeftPanel";
        private const string RIGHT_PANEL_PATH = "/InventoryCanvas/InventoryUI/MainPanel/ContentArea/MonstersPanel/RightPanel";

        [MenuItem("Soul Casters/Generators/Rune Panel UI Generator")]
        public static void ShowWindow()
        {
            GetWindow<RunePanelGenerator>("Rune Panel Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Rune Panel UI Generator", EditorStyles.boldLabel);
            GUILayout.Space(10);

            EditorGUILayout.HelpBox(
                "This will generate the complete Rune Panel UI structure:\n\n" +
                "• Adjust LeftPanel/RightPanel widths (40%/60%)\n" +
                "• Top slot filter buttons (All, 1-6)\n" +
                "• Left set type filter scroll view\n" +
                "• Center rune grid with scroll\n" +
                "• Bottom storage info and buttons\n" +
                "• Rune item prefab\n\n" +
                "All components will be wired to MonsterRunePanel.",
                MessageType.Info
            );

            GUILayout.Space(10);

            if (GUILayout.Button("Generate Complete Rune Panel UI", GUILayout.Height(40)))
            {
                GenerateRunePanelUI();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Generate Rune Item Prefab Only", GUILayout.Height(30)))
            {
                GenerateRuneItemPrefab();
            }

            GUILayout.Space(10);

            if (GUILayout.Button("Adjust Panel Widths Only", GUILayout.Height(30)))
            {
                AdjustPanelWidths();
            }
        }

        private void GenerateRunePanelUI()
        {
            if (!OpenScene())
            {
                EditorUtility.DisplayDialog("Error", "Could not open scene: " + SCENE_PATH, "OK");
                return;
            }

            AdjustPanelWidths();
            
            GameObject runePanel = GameObject.Find(RUNE_PANEL_PATH.Substring(1));
            if (runePanel == null)
            {
                EditorUtility.DisplayDialog("Error", "RunePanel not found at: " + RUNE_PANEL_PATH, "OK");
                return;
            }

            ClearExistingChildren(runePanel.transform);
            
            GameObject topBar = CreateTopSlotFilters(runePanel.transform);
            GameObject contentArea = CreateContentArea(runePanel.transform);
            GameObject leftBar = CreateLeftSetTypeFilter(contentArea.transform);
            GameObject runeGrid = CreateRuneGrid(contentArea.transform);
            GameObject bottomBar = CreateBottomBar(runePanel.transform);

            GameObject runeItemPrefab = GenerateRuneItemPrefab();

            WireComponentReferences(runePanel, topBar, leftBar, runeGrid, bottomBar, runeItemPrefab);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorUtility.DisplayDialog("Success", "Rune Panel UI generated successfully!", "OK");
        }

        private bool OpenScene()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                EditorSceneManager.OpenScene(SCENE_PATH);
                return true;
            }
            return false;
        }

        private void AdjustPanelWidths()
        {
            GameObject leftPanel = GameObject.Find(LEFT_PANEL_PATH.Substring(1));
            GameObject rightPanel = GameObject.Find(RIGHT_PANEL_PATH.Substring(1));

            if (leftPanel != null)
            {
                LayoutElement leftLayout = leftPanel.GetComponent<LayoutElement>();
                if (leftLayout == null)
                    leftLayout = leftPanel.AddComponent<LayoutElement>();
                
                leftLayout.flexibleWidth = 0.4f;
                Debug.Log("LeftPanel width adjusted to 40%");
            }

            if (rightPanel != null)
            {
                LayoutElement rightLayout = rightPanel.GetComponent<LayoutElement>();
                if (rightLayout == null)
                    rightLayout = rightPanel.AddComponent<LayoutElement>();
                
                rightLayout.flexibleWidth = 0.6f;
                Debug.Log("RightPanel width adjusted to 60%");
            }
        }

        private void ClearExistingChildren(Transform parent)
        {
            while (parent.childCount > 0)
            {
                DestroyImmediate(parent.GetChild(0).gameObject);
            }
        }

        private GameObject CreateTopSlotFilters(Transform parent)
        {
            GameObject topBar = CreateUIObject("TopBar", parent);
            RectTransform rt = topBar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 1);
            rt.sizeDelta = new Vector2(0, 60);
            rt.anchoredPosition = Vector2.zero;

            HorizontalLayoutGroup hlg = topBar.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            hlg.spacing = 5;
            hlg.padding = new RectOffset(10, 10, 10, 10);

            string[] labels = { "All", "1", "2", "3", "4", "5", "6" };
            foreach (string label in labels)
            {
                CreateSlotFilterButton(topBar.transform, label);
            }

            RuneSlotFilter filter = topBar.AddComponent<RuneSlotFilter>();

            return topBar;
        }

        private void CreateSlotFilterButton(Transform parent, string label)
        {
            GameObject button = CreateUIObject(label + "Button", parent);
            
            Image bg = button.AddComponent<Image>();
            bg.color = new Color(0.3f, 0.3f, 0.3f, 1f);

            Button btn = button.AddComponent<Button>();
            
            GameObject textObj = CreateUIObject("Text", button.transform);
            RectTransform textRt = textObj.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.sizeDelta = Vector2.zero;

            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 18;
            text.color = Color.white;
        }

        private GameObject CreateContentArea(Transform parent)
        {
            GameObject contentArea = CreateUIObject("ContentArea", parent);
            RectTransform rt = contentArea.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(0, 60);
            rt.offsetMax = new Vector2(0, -60);

            HorizontalLayoutGroup hlg = contentArea.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;
            hlg.spacing = 10;

            return contentArea;
        }

        private GameObject CreateLeftSetTypeFilter(Transform parent)
        {
            GameObject leftBar = CreateUIObject("LeftBar", parent);
            
            LayoutElement layout = leftBar.AddComponent<LayoutElement>();
            layout.preferredWidth = 150;
            layout.flexibleWidth = 0;

            ScrollRect scrollRect = leftBar.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.scrollSensitivity = 20;

            GameObject viewport = CreateUIObject("Viewport", leftBar.transform);
            RectTransform viewportRt = viewport.GetComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.sizeDelta = Vector2.zero;
            
            Image viewportMask = viewport.AddComponent<Image>();
            viewportMask.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            Mask mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            GameObject content = CreateUIObject("Content", viewport.transform);
            RectTransform contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.sizeDelta = new Vector2(0, 1000);

            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.spacing = 2;
            vlg.padding = new RectOffset(5, 5, 5, 5);

            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewportRt;
            scrollRect.content = contentRt;

            RuneSetTypeFilter filter = leftBar.AddComponent<RuneSetTypeFilter>();

            return leftBar;
        }

        private GameObject CreateRuneGrid(Transform parent)
        {
            GameObject runeGrid = CreateUIObject("RuneGrid", parent);
            
            LayoutElement layout = runeGrid.AddComponent<LayoutElement>();
            layout.flexibleWidth = 1;

            ScrollRect scrollRect = runeGrid.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;
            scrollRect.scrollSensitivity = 20;

            GameObject viewport = CreateUIObject("Viewport", runeGrid.transform);
            RectTransform viewportRt = viewport.GetComponent<RectTransform>();
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.sizeDelta = Vector2.zero;
            
            Image viewportMask = viewport.AddComponent<Image>();
            viewportMask.color = new Color(0.15f, 0.15f, 0.15f, 1f);
            Mask mask = viewport.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            GameObject content = CreateUIObject("Content", viewport.transform);
            RectTransform contentRt = content.GetComponent<RectTransform>();
            contentRt.anchorMin = new Vector2(0, 1);
            contentRt.anchorMax = new Vector2(1, 1);
            contentRt.pivot = new Vector2(0.5f, 1);
            contentRt.sizeDelta = new Vector2(0, 1000);

            GridLayoutGroup grid = content.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(120, 140);
            grid.spacing = new Vector2(10, 10);
            grid.padding = new RectOffset(10, 10, 10, 10);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            grid.startAxis = GridLayoutGroup.Axis.Horizontal;
            grid.childAlignment = TextAnchor.UpperLeft;

            ContentSizeFitter csf = content.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewportRt;
            scrollRect.content = contentRt;

            return runeGrid;
        }

        private GameObject CreateBottomBar(Transform parent)
        {
            GameObject bottomBar = CreateUIObject("BottomBar", parent);
            RectTransform rt = bottomBar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 0);
            rt.anchorMax = new Vector2(1, 0);
            rt.pivot = new Vector2(0.5f, 0);
            rt.sizeDelta = new Vector2(0, 60);
            rt.anchoredPosition = Vector2.zero;

            HorizontalLayoutGroup hlg = bottomBar.AddComponent<HorizontalLayoutGroup>();
            hlg.childControlWidth = false;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = true;
            hlg.spacing = 10;
            hlg.padding = new RectOffset(10, 10, 10, 10);
            hlg.childAlignment = TextAnchor.MiddleLeft;

            GameObject storageInfo = CreateStorageInfo(bottomBar.transform);
            CreateActionButton(bottomBar.transform, "DisassembleButton", "Disassemble", 120);
            CreateActionButton(bottomBar.transform, "AutoEquipButton", "Auto Equip", 120);

            return bottomBar;
        }

        private GameObject CreateStorageInfo(Transform parent)
        {
            GameObject storageInfo = CreateUIObject("StorageInfo", parent);
            
            LayoutElement layout = storageInfo.AddComponent<LayoutElement>();
            layout.preferredWidth = 100;

            TextMeshProUGUI text = storageInfo.AddComponent<TextMeshProUGUI>();
            text.text = "0/210";
            text.fontSize = 18;
            text.alignment = TextAlignmentOptions.Left;
            text.color = Color.white;

            return storageInfo;
        }

        private void CreateActionButton(Transform parent, string name, string label, float width)
        {
            GameObject button = CreateUIObject(name, parent);
            
            LayoutElement layout = button.AddComponent<LayoutElement>();
            layout.preferredWidth = width;

            Image bg = button.AddComponent<Image>();
            bg.color = new Color(0.2f, 0.4f, 0.8f, 1f);

            Button btn = button.AddComponent<Button>();
            
            GameObject textObj = CreateUIObject("Text", button.transform);
            RectTransform textRt = textObj.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.sizeDelta = Vector2.zero;

            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = label;
            text.alignment = TextAlignmentOptions.Center;
            text.fontSize = 16;
            text.color = Color.white;
        }

        private GameObject GenerateRuneItemPrefab()
        {
            string prefabPath = "Assets/00 Soulcast/Prefabs/UI/RuneItem.prefab";
            string directory = System.IO.Path.GetDirectoryName(prefabPath);
            
            if (!System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            GameObject existingPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (existingPrefab != null)
            {
                Debug.Log("RuneItem prefab already exists at: " + prefabPath);
                return existingPrefab;
            }

            GameObject runeItem = new GameObject("RuneItem");
            RectTransform rt = runeItem.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(120, 140);

            Image bg = runeItem.AddComponent<Image>();
            bg.color = new Color(0.25f, 0.25f, 0.25f, 1f);

            GameObject runeIcon = CreateUIObject("RuneIcon", runeItem.transform);
            RectTransform iconRt = runeIcon.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.5f);
            iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.pivot = new Vector2(0.5f, 0.5f);
            iconRt.sizeDelta = new Vector2(80, 80);
            iconRt.anchoredPosition = new Vector2(0, 10);
            Image icon = runeIcon.AddComponent<Image>();
            icon.color = Color.white;

            GameObject starsContainer = CreateUIObject("Stars", runeItem.transform);
            RectTransform starsRt = starsContainer.GetComponent<RectTransform>();
            starsRt.anchorMin = new Vector2(0, 1);
            starsRt.anchorMax = new Vector2(1, 1);
            starsRt.pivot = new Vector2(0.5f, 1);
            starsRt.sizeDelta = new Vector2(0, 20);
            starsRt.anchoredPosition = new Vector2(0, -5);
            
            HorizontalLayoutGroup starsHlg = starsContainer.AddComponent<HorizontalLayoutGroup>();
            starsHlg.childAlignment = TextAnchor.MiddleCenter;
            starsHlg.spacing = 2;

            for (int i = 0; i < 5; i++)
            {
                GameObject star = CreateUIObject("Star" + (i + 1), starsContainer.transform);
                RectTransform starRt = star.GetComponent<RectTransform>();
                starRt.sizeDelta = new Vector2(15, 15);
                Image starImg = star.AddComponent<Image>();
                starImg.color = new Color(1f, 0.8f, 0.2f, 1f);
            }

            GameObject mainStat = CreateUIObject("MainStatText", runeItem.transform);
            RectTransform mainStatRt = mainStat.GetComponent<RectTransform>();
            mainStatRt.anchorMin = new Vector2(0, 0);
            mainStatRt.anchorMax = new Vector2(1, 0);
            mainStatRt.pivot = new Vector2(0.5f, 0);
            mainStatRt.sizeDelta = new Vector2(0, 30);
            mainStatRt.anchoredPosition = new Vector2(0, 35);
            TextMeshProUGUI mainStatText = mainStat.AddComponent<TextMeshProUGUI>();
            mainStatText.text = "ATK +100";
            mainStatText.fontSize = 14;
            mainStatText.alignment = TextAlignmentOptions.Center;
            mainStatText.color = Color.white;

            GameObject slotNumber = CreateUIObject("SlotNumberText", runeItem.transform);
            RectTransform slotRt = slotNumber.GetComponent<RectTransform>();
            slotRt.anchorMin = new Vector2(0, 0);
            slotRt.anchorMax = new Vector2(0, 0);
            slotRt.pivot = new Vector2(0, 0);
            slotRt.sizeDelta = new Vector2(30, 30);
            slotRt.anchoredPosition = new Vector2(5, 5);
            
            Image slotBg = slotNumber.AddComponent<Image>();
            slotBg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            
            GameObject slotText = CreateUIObject("Text", slotNumber.transform);
            RectTransform slotTextRt = slotText.GetComponent<RectTransform>();
            slotTextRt.anchorMin = Vector2.zero;
            slotTextRt.anchorMax = Vector2.one;
            slotTextRt.sizeDelta = Vector2.zero;
            TextMeshProUGUI slotTmp = slotText.AddComponent<TextMeshProUGUI>();
            slotTmp.text = "1";
            slotTmp.fontSize = 16;
            slotTmp.alignment = TextAlignmentOptions.Center;
            slotTmp.color = Color.white;

            GameObject equippedBadge = CreateUIObject("EquippedBadge", runeItem.transform);
            RectTransform badgeRt = equippedBadge.GetComponent<RectTransform>();
            badgeRt.anchorMin = new Vector2(1, 1);
            badgeRt.anchorMax = new Vector2(1, 1);
            badgeRt.pivot = new Vector2(1, 1);
            badgeRt.sizeDelta = new Vector2(40, 20);
            badgeRt.anchoredPosition = new Vector2(-5, -5);
            
            Image badgeBg = equippedBadge.AddComponent<Image>();
            badgeBg.color = new Color(0.2f, 0.8f, 0.2f, 1f);
            
            GameObject badgeText = CreateUIObject("Text", equippedBadge.transform);
            RectTransform badgeTextRt = badgeText.GetComponent<RectTransform>();
            badgeTextRt.anchorMin = Vector2.zero;
            badgeTextRt.anchorMax = Vector2.one;
            badgeTextRt.sizeDelta = Vector2.zero;
            TextMeshProUGUI badgeTmp = badgeText.AddComponent<TextMeshProUGUI>();
            badgeTmp.text = "E";
            badgeTmp.fontSize = 12;
            badgeTmp.alignment = TextAlignmentOptions.Center;
            badgeTmp.color = Color.white;
            
            equippedBadge.SetActive(false);

            GameObject setTypeIcon = CreateUIObject("SetTypeIcon", runeItem.transform);
            RectTransform setIconRt = setTypeIcon.GetComponent<RectTransform>();
            setIconRt.anchorMin = new Vector2(1, 0);
            setIconRt.anchorMax = new Vector2(1, 0);
            setIconRt.pivot = new Vector2(1, 0);
            setIconRt.sizeDelta = new Vector2(30, 30);
            setIconRt.anchoredPosition = new Vector2(-5, 40);
            Image setIcon = setTypeIcon.AddComponent<Image>();
            setIcon.color = new Color(0.8f, 0.4f, 1f, 1f);
            setIcon.enabled = false;

            Button button = runeItem.AddComponent<Button>();
            button.targetGraphic = bg;

            RuneItemDisplay display = runeItem.AddComponent<RuneItemDisplay>();

            PrefabUtility.SaveAsPrefabAsset(runeItem, prefabPath);
            DestroyImmediate(runeItem);

            Debug.Log("RuneItem prefab created at: " + prefabPath);
            
            return AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
        }

        private void WireComponentReferences(GameObject runePanel, GameObject topBar, GameObject leftBar, GameObject runeGrid, GameObject bottomBar, GameObject runeItemPrefab)
        {
            MonsterRunePanel panel = runePanel.GetComponent<MonsterRunePanel>();
            if (panel == null)
            {
                Debug.LogWarning("MonsterRunePanel component not found!");
                return;
            }

            SerializedObject so = new SerializedObject(panel);

            RuneSlotFilter slotFilter = topBar.GetComponent<RuneSlotFilter>();
            so.FindProperty("slotFilter").objectReferenceValue = slotFilter;

            SerializedObject slotFilterSo = new SerializedObject(slotFilter);
            Transform topBarTransform = topBar.transform;
            slotFilterSo.FindProperty("allButton").objectReferenceValue = topBarTransform.Find("AllButton")?.GetComponent<Button>();
            slotFilterSo.FindProperty("slot1Button").objectReferenceValue = topBarTransform.Find("1Button")?.GetComponent<Button>();
            slotFilterSo.FindProperty("slot2Button").objectReferenceValue = topBarTransform.Find("2Button")?.GetComponent<Button>();
            slotFilterSo.FindProperty("slot3Button").objectReferenceValue = topBarTransform.Find("3Button")?.GetComponent<Button>();
            slotFilterSo.FindProperty("slot4Button").objectReferenceValue = topBarTransform.Find("4Button")?.GetComponent<Button>();
            slotFilterSo.FindProperty("slot5Button").objectReferenceValue = topBarTransform.Find("5Button")?.GetComponent<Button>();
            slotFilterSo.FindProperty("slot6Button").objectReferenceValue = topBarTransform.Find("6Button")?.GetComponent<Button>();
            slotFilterSo.ApplyModifiedProperties();

            RuneSetTypeFilter setTypeFilter = leftBar.GetComponent<RuneSetTypeFilter>();
            so.FindProperty("setTypeFilter").objectReferenceValue = setTypeFilter;

            SerializedObject setTypeFilterSo = new SerializedObject(setTypeFilter);
            setTypeFilterSo.FindProperty("filterButtonsContainer").objectReferenceValue = leftBar.transform.Find("Viewport/Content");
            setTypeFilterSo.FindProperty("scrollRect").objectReferenceValue = leftBar.GetComponent<ScrollRect>();
            setTypeFilterSo.ApplyModifiedProperties();

            Transform runeGridContent = runeGrid.transform.Find("Viewport/Content");
            so.FindProperty("runeGridContent").objectReferenceValue = runeGridContent;
            so.FindProperty("runeItemPrefab").objectReferenceValue = runeItemPrefab;
            so.FindProperty("runeGridScrollRect").objectReferenceValue = runeGrid.GetComponent<ScrollRect>();

            so.FindProperty("storageCountText").objectReferenceValue = bottomBar.transform.Find("StorageInfo")?.GetComponent<TextMeshProUGUI>();
            so.FindProperty("disassembleButton").objectReferenceValue = bottomBar.transform.Find("DisassembleButton")?.GetComponent<Button>();
            so.FindProperty("autoEquipButton").objectReferenceValue = bottomBar.transform.Find("AutoEquipButton")?.GetComponent<Button>();

            SerializedObject displaySo = new SerializedObject(runeItemPrefab.GetComponent<RuneItemDisplay>());
            displaySo.FindProperty("background").objectReferenceValue = runeItemPrefab.GetComponent<Image>();
            displaySo.FindProperty("runeIcon").objectReferenceValue = runeItemPrefab.transform.Find("RuneIcon")?.GetComponent<Image>();
            displaySo.FindProperty("setTypeIcon").objectReferenceValue = runeItemPrefab.transform.Find("SetTypeIcon")?.GetComponent<Image>();
            displaySo.FindProperty("mainStatText").objectReferenceValue = runeItemPrefab.transform.Find("MainStatText")?.GetComponent<TextMeshProUGUI>();
            displaySo.FindProperty("slotNumberText").objectReferenceValue = runeItemPrefab.transform.Find("SlotNumberText/Text")?.GetComponent<TextMeshProUGUI>();
            displaySo.FindProperty("equippedBadge").objectReferenceValue = runeItemPrefab.transform.Find("EquippedBadge")?.gameObject;
            displaySo.FindProperty("button").objectReferenceValue = runeItemPrefab.GetComponent<Button>();

            Transform starsContainer = runeItemPrefab.transform.Find("Stars");
            SerializedProperty starsArray = displaySo.FindProperty("starIndicators");
            starsArray.arraySize = 5;
            for (int i = 0; i < 5; i++)
            {
                starsArray.GetArrayElementAtIndex(i).objectReferenceValue = starsContainer.GetChild(i).gameObject;
            }

            displaySo.ApplyModifiedProperties();
            so.ApplyModifiedProperties();

            Debug.Log("All component references wired successfully!");
        }

        private GameObject CreateUIObject(string name, Transform parent)
        {
            GameObject obj = new GameObject(name);
            obj.AddComponent<RectTransform>();
            obj.transform.SetParent(parent, false);
            return obj;
        }
    }
}
