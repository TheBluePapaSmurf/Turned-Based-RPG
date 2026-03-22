using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using Soulcast.UI.InGameMenu.Panels;

namespace Soulcast.UI.InGameMenu.Editor
{
    /// <summary>
    /// Editor wizard that builds the complete Quest UI hierarchy:
    /// QuestPanel (with 3 tabs), QuestRow prefab, and QuestDetailPopup.
    /// All serialized references are wired automatically.
    /// Open via Soulcast/UI/Quest UI Setup Wizard.
    /// </summary>
    public class QuestUISetupWizard : EditorWindow
    {
        // ── Colors matching the existing InGameMenuSetupWizard style ──────────
        private static readonly Color PanelBackground        = new Color(0.08f, 0.08f, 0.12f, 0.97f);
        private static readonly Color TabBarBackground       = new Color(0.05f, 0.05f, 0.08f, 1f);
        private static readonly Color ActiveTabColor         = new Color(0.25f, 0.45f, 0.85f, 1f);
        private static readonly Color InactiveTabColor       = new Color(0.14f, 0.14f, 0.20f, 1f);
        private static readonly Color ScrollBackground       = new Color(0.10f, 0.10f, 0.14f, 0.8f);
        private static readonly Color RowBackground          = new Color(0.13f, 0.13f, 0.18f, 0.9f);
        private static readonly Color RowCompletableColor    = new Color(0.08f, 0.22f, 0.10f, 0.9f);
        private static readonly Color CompleteButtonColor    = new Color(0.20f, 0.55f, 0.25f, 1f);
        private static readonly Color CloseButtonColor       = new Color(0.55f, 0.18f, 0.18f, 1f);
        private static readonly Color PopupBackground        = new Color(0.06f, 0.06f, 0.10f, 0.97f);
        private static readonly Color PopupOverlay           = new Color(0f,    0f,    0f,    0.6f);
        private static readonly Color HeaderAccent           = new Color(0.20f, 0.40f, 0.80f, 1f);
        private static readonly Color TextPrimary            = Color.white;
        private static readonly Color TextSecondary          = new Color(0.70f, 0.70f, 0.75f, 1f);
        private static readonly Color TextMuted              = new Color(0.45f, 0.45f, 0.50f, 1f);
        private static readonly Color TrackButtonColor       = new Color(0.20f, 0.35f, 0.65f, 1f);
        private static readonly Color AbandonButtonColor     = new Color(0.55f, 0.18f, 0.18f, 1f);
        private static readonly Color CheckmarkColor         = new Color(0.35f, 0.80f, 0.40f, 1f);
        private static readonly Color BulletColor            = new Color(0.50f, 0.50f, 0.55f, 1f);

        // ── Save paths ────────────────────────────────────────────────────────
        private const string PrefabDirectory        = "Assets/00 Soulcast/Prefabs/UI";
        private const string QuestRowPrefabPath     = PrefabDirectory + "/QuestRow.prefab";
        private const string ObjectiveRowPrefabPath = PrefabDirectory + "/QuestObjectiveRow.prefab";

        // ── Inspector fields ──────────────────────────────────────────────────
        private Transform targetParent;
        private bool createInScene = true;

        // ── Wizard window ─────────────────────────────────────────────────────
        [MenuItem("Soulcast/UI/Quest UI Setup Wizard")]
        public static void ShowWindow()
        {
            var window = GetWindow<QuestUISetupWizard>("Quest UI Wizard");
            window.minSize = new Vector2(420, 260);
            window.Show();
        }

        private void OnGUI()
        {
            GUILayout.Label("Quest UI Setup Wizard", EditorStyles.boldLabel);
            GUILayout.Space(8);
            EditorGUILayout.HelpBox(
                "Builds the full Quest UI hierarchy (QuestPanel + prefabs) and wires all serialized references.\n" +
                "• QuestPanel     – tabbed panel with Daily / Quests / Achievements\n" +
                "• QuestRow       – saved as prefab to " + QuestRowPrefabPath + "\n" +
                "• QuestObjectiveRow – saved as prefab to " + ObjectiveRowPrefabPath + "\n" +
                "• QuestDetailPopup  – embedded inside QuestPanel",
                MessageType.Info);

            GUILayout.Space(10);
            createInScene = EditorGUILayout.Toggle("Add to Scene", createInScene);

            if (createInScene)
            {
                targetParent = (Transform)EditorGUILayout.ObjectField(
                    "Parent Transform", targetParent, typeof(Transform), true);
            }

            GUILayout.Space(16);
            if (GUILayout.Button("Build Quest UI", GUILayout.Height(40)))
            {
                Build();
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        //  ENTRY POINT
        // ─────────────────────────────────────────────────────────────────────
        private void Build()
        {
            EnsureDirectory();

            GameObject objectiveRowPrefab = CreateObjectiveRowPrefab();
            GameObject questRowPrefab     = CreateQuestRowPrefab();

            if (createInScene)
            {
                GameObject questPanel = BuildQuestPanelInScene(questRowPrefab, objectiveRowPrefab);
                EditorUtility.SetDirty(questPanel);
                Selection.activeGameObject = questPanel;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[QuestUISetupWizard] Quest UI built successfully.");
        }

        // ─────────────────────────────────────────────────────────────────────
        //  QUEST PANEL (scene GameObject)
        // ─────────────────────────────────────────────────────────────────────
        private GameObject BuildQuestPanelInScene(GameObject questRowPrefab, GameObject objectiveRowPrefab)
        {
            // Root ─────────────────────────────────────────────────────────────
            GameObject root = CreateUIObject("QuestPanel", targetParent);
            StretchFull(root);

            Image rootImage = root.AddComponent<Image>();
            rootImage.color = PanelBackground;

            // Close button (top-right) ─────────────────────────────────────────
            CreateCloseButton(root.transform);

            // Header ───────────────────────────────────────────────────────────
            GameObject header = CreateHeader(root.transform, "QUESTS");

            // Tab bar ──────────────────────────────────────────────────────────
            GameObject tabBar = CreateTabBar(root.transform);

            // Tab content areas ────────────────────────────────────────────────
            GameObject contentRoot = CreateUIObject("TabContentRoot", root.transform);
            StretchWithOffsets(contentRoot, 0, 0, 0, 108);  // Leave space for tab bar (50) + header (58)

            (GameObject dailyContent,   Transform dailyContainer,    GameObject dailyEmpty)   = CreateTabContent(contentRoot.transform, "DailyContent");
            (GameObject questContent,   Transform questContainer,     GameObject questEmpty)   = CreateTabContent(contentRoot.transform, "QuestContent");
            (GameObject achieveContent, Transform achieveContainer,   GameObject achieveEmpty) = CreateTabContent(contentRoot.transform, "AchievementContent");

            questContent.SetActive(false);
            achieveContent.SetActive(false);

            // Detail popup ─────────────────────────────────────────────────────
            GameObject popupGO = BuildDetailPopup(root.transform, objectiveRowPrefab);

            // ── Wire TabbedMenuPanel tabs ──────────────────────────────────────
            Button[] tabButtons = tabBar.GetComponentsInChildren<Button>(true);
            var tabbedPanel     = root.AddComponent<QuestPanel>();
            var so              = new SerializedObject(tabbedPanel);

            // tabs list
            var tabsProperty = so.FindProperty("tabs");
            tabsProperty.arraySize = 3;

            string[] tabNames = { "Daily Quests", "Quests", "Achievements" };
            GameObject[] tabContents = { dailyContent, questContent, achieveContent };

            for (int i = 0; i < 3; i++)
            {
                var element = tabsProperty.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("tabName").stringValue = tabNames[i];
                element.FindPropertyRelative("tabContent").objectReferenceValue = tabContents[i];

                if (i < tabButtons.Length)
                {
                    Button btn = tabButtons[i];
                    element.FindPropertyRelative("tabButton").objectReferenceValue = btn;
                    var bg  = btn.GetComponent<Image>();
                    var txt = btn.GetComponentInChildren<TextMeshProUGUI>(true);
                    element.FindPropertyRelative("tabButtonBackground").objectReferenceValue = bg;
                    element.FindPropertyRelative("tabButtonText").objectReferenceValue = txt;
                }
            }

            // Colors
            so.FindProperty("activeTabColor").colorValue   = ActiveTabColor;
            so.FindProperty("inactiveTabColor").colorValue = InactiveTabColor;
            so.FindProperty("activeTextColor").colorValue  = TextPrimary;
            so.FindProperty("inactiveTextColor").colorValue = TextSecondary;

            // QuestPanel-specific references
            so.FindProperty("questRowPrefab").objectReferenceValue         = questRowPrefab;
            so.FindProperty("dailyQuestContainer").objectReferenceValue    = dailyContainer;
            so.FindProperty("questContainer").objectReferenceValue         = questContainer;
            so.FindProperty("achievementContainer").objectReferenceValue   = achieveContainer;
            so.FindProperty("dailyEmptyMessage").objectReferenceValue      = dailyEmpty;
            so.FindProperty("questEmptyMessage").objectReferenceValue      = questEmpty;
            so.FindProperty("achievementEmptyMessage").objectReferenceValue= achieveEmpty;
            so.FindProperty("questDetailPopup").objectReferenceValue       = popupGO.GetComponent<QuestDetailPopup>();
            so.ApplyModifiedProperties();

            return root;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HEADER
        // ─────────────────────────────────────────────────────────────────────
        private GameObject CreateHeader(Transform parent, string title)
        {
            GameObject header = CreateUIObject("Header", parent);
            RectTransform rt = header.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot     = new Vector2(0.5f, 1);
            rt.sizeDelta = new Vector2(0, 58);
            rt.anchoredPosition = Vector2.zero;

            Image headerBg = header.AddComponent<Image>();
            headerBg.color = HeaderAccent;

            var titleGO = CreateUIObject("Title", header.transform);
            StretchFull(titleGO);
            var titleTMP = titleGO.AddComponent<TextMeshProUGUI>();
            titleTMP.text = title;
            titleTMP.fontSize = 28;
            titleTMP.fontStyle = FontStyles.Bold;
            titleTMP.alignment = TextAlignmentOptions.Center;
            titleTMP.color = TextPrimary;

            return header;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  TAB BAR
        // ─────────────────────────────────────────────────────────────────────
        private GameObject CreateTabBar(Transform parent)
        {
            GameObject tabBar = CreateUIObject("TabBar", parent);
            RectTransform rt = tabBar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot     = new Vector2(0.5f, 1);
            rt.sizeDelta = new Vector2(0, 50);
            rt.anchoredPosition = new Vector2(0, -58);

            Image barBg = tabBar.AddComponent<Image>();
            barBg.color = TabBarBackground;

            HorizontalLayoutGroup hlg = tabBar.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 2;
            hlg.padding = new RectOffset(4, 4, 4, 4);
            hlg.childForceExpandWidth  = true;
            hlg.childForceExpandHeight = true;
            hlg.childAlignment = TextAnchor.MiddleCenter;

            string[] labels = { "Daily Quests", "Quests", "Achievements" };
            foreach (string label in labels)
            {
                CreateTabButton(tabBar.transform, label);
            }

            return tabBar;
        }

        private void CreateTabButton(Transform parent, string label)
        {
            GameObject btnGO = CreateUIObject($"Tab_{label.Replace(" ", "")}", parent);
            Image btnImage = btnGO.AddComponent<Image>();
            btnImage.color = InactiveTabColor;

            Button btn = btnGO.AddComponent<Button>();
            btn.targetGraphic = btnImage;

            ColorBlock colors = btn.colors;
            colors.normalColor      = InactiveTabColor;
            colors.highlightedColor = new Color(0.20f, 0.20f, 0.28f, 1f);
            colors.pressedColor     = ActiveTabColor;
            colors.selectedColor    = ActiveTabColor;
            btn.colors = colors;

            GameObject textGO = CreateUIObject("Label", btnGO.transform);
            StretchFull(textGO);
            TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 15;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = TextSecondary;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  CLOSE BUTTON
        // ─────────────────────────────────────────────────────────────────────
        private void CreateCloseButton(Transform parent)
        {
            GameObject btnGO = CreateUIObject("CloseButton", parent);
            RectTransform rt = btnGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1, 1);
            rt.anchorMax = new Vector2(1, 1);
            rt.pivot     = new Vector2(1, 1);
            rt.sizeDelta = new Vector2(44, 44);
            rt.anchoredPosition = new Vector2(-8, -8);

            Image img = btnGO.AddComponent<Image>();
            img.color = CloseButtonColor;

            Button btn = btnGO.AddComponent<Button>();
            btn.targetGraphic = img;

            GameObject label = CreateUIObject("X", btnGO.transform);
            StretchFull(label);
            TextMeshProUGUI tmp = label.AddComponent<TextMeshProUGUI>();
            tmp.text = "✕";
            tmp.fontSize = 22;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = TextPrimary;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  TAB CONTENT
        // ─────────────────────────────────────────────────────────────────────
        private (GameObject content, Transform container, GameObject emptyMsg)
            CreateTabContent(Transform parent, string name)
        {
            // Outer content panel
            GameObject content = CreateUIObject(name, parent);
            StretchFull(content);

            // Scroll view
            GameObject scrollGO = CreateUIObject("ScrollView", content.transform);
            StretchFull(scrollGO);
            Image scrollBg = scrollGO.AddComponent<Image>();
            scrollBg.color = ScrollBackground;

            ScrollRect scrollRect = scrollGO.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical   = true;

            // Viewport
            GameObject viewport = CreateUIObject("Viewport", scrollGO.transform);
            StretchFull(viewport);
            viewport.AddComponent<Mask>().showMaskGraphic = false;
            viewport.AddComponent<Image>().color = Color.clear;
            scrollRect.viewport = viewport.GetComponent<RectTransform>();

            // Content container (vertical list)
            GameObject contentContainer = CreateUIObject("Content", viewport.transform);
            RectTransform contentRT = contentContainer.GetComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0, 1);
            contentRT.anchorMax = new Vector2(1, 1);
            contentRT.pivot     = new Vector2(0.5f, 1);
            contentRT.sizeDelta = new Vector2(0, 0);
            contentRT.anchoredPosition = Vector2.zero;

            VerticalLayoutGroup vlg = contentContainer.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 4;
            vlg.padding = new RectOffset(8, 8, 8, 8);
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childControlHeight = false;

            ContentSizeFitter csf = contentContainer.AddComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.content = contentRT;

            // Empty message
            GameObject emptyMsg = CreateUIObject("EmptyMessage", content.transform);
            StretchFull(emptyMsg);
            TextMeshProUGUI emptyTMP = emptyMsg.AddComponent<TextMeshProUGUI>();
            emptyTMP.text = "No quests available.";
            emptyTMP.fontSize = 20;
            emptyTMP.alignment = TextAlignmentOptions.Center;
            emptyTMP.color = TextMuted;
            emptyMsg.SetActive(false);

            return (content, contentContainer.transform, emptyMsg);
        }

        // ─────────────────────────────────────────────────────────────────────
        //  QUEST DETAIL POPUP (embedded)
        // ─────────────────────────────────────────────────────────────────────
        private GameObject BuildDetailPopup(Transform parent, GameObject objectiveRowPrefab)
        {
            // Overlay
            GameObject overlay = CreateUIObject("QuestDetailPopup", parent);
            StretchFull(overlay);
            Image overlayImg = overlay.AddComponent<Image>();
            overlayImg.color = PopupOverlay;
            overlay.AddComponent<CanvasGroup>();

            // Panel
            GameObject panel = CreateUIObject("Panel", overlay.transform);
            RectTransform panelRT = panel.GetComponent<RectTransform>();
            panelRT.anchorMin = new Vector2(0.5f, 0.5f);
            panelRT.anchorMax = new Vector2(0.5f, 0.5f);
            panelRT.pivot     = new Vector2(0.5f, 0.5f);
            panelRT.sizeDelta = new Vector2(680, 580);
            panelRT.anchoredPosition = Vector2.zero;

            Image panelImg = panel.AddComponent<Image>();
            panelImg.color = PopupBackground;

            // Header strip
            GameObject popupHeader = CreateUIObject("Header", panel.transform);
            RectTransform popupHeaderRT = popupHeader.GetComponent<RectTransform>();
            popupHeaderRT.anchorMin = new Vector2(0, 1);
            popupHeaderRT.anchorMax = new Vector2(1, 1);
            popupHeaderRT.pivot     = new Vector2(0.5f, 1);
            popupHeaderRT.sizeDelta = new Vector2(0, 56);
            popupHeaderRT.anchoredPosition = Vector2.zero;
            popupHeader.AddComponent<Image>().color = HeaderAccent;

            // Quest icon (left side of header)
            GameObject iconGO = CreateUIObject("QuestIcon", popupHeader.transform);
            RectTransform iconRT = iconGO.GetComponent<RectTransform>();
            iconRT.anchorMin = new Vector2(0, 0.5f);
            iconRT.anchorMax = new Vector2(0, 0.5f);
            iconRT.pivot     = new Vector2(0, 0.5f);
            iconRT.sizeDelta = new Vector2(48, 48);
            iconRT.anchoredPosition = new Vector2(8, 0);
            Image iconImg = iconGO.AddComponent<Image>();
            iconImg.color = TextSecondary;

            // Title text
            GameObject titleGO = CreateUIObject("TitleText", popupHeader.transform);
            RectTransform titleRT = titleGO.GetComponent<RectTransform>();
            titleRT.anchorMin = new Vector2(0, 0);
            titleRT.anchorMax = new Vector2(1, 1);
            titleRT.offsetMin = new Vector2(64, 0);
            titleRT.offsetMax = new Vector2(-50, 0);
            TextMeshProUGUI titleTMP = titleGO.AddComponent<TextMeshProUGUI>();
            titleTMP.text = "Quest Title";
            titleTMP.fontSize = 22;
            titleTMP.fontStyle = FontStyles.Bold;
            titleTMP.alignment = TextAlignmentOptions.MidlineLeft;
            titleTMP.color = TextPrimary;

            // Close button
            GameObject closeBtnGO = CreateUIObject("CloseButton", panel.transform);
            RectTransform closeBtnRT = closeBtnGO.GetComponent<RectTransform>();
            closeBtnRT.anchorMin = new Vector2(1, 1);
            closeBtnRT.anchorMax = new Vector2(1, 1);
            closeBtnRT.pivot     = new Vector2(1, 1);
            closeBtnRT.sizeDelta = new Vector2(40, 40);
            closeBtnRT.anchoredPosition = new Vector2(-4, -4);
            Image closeBtnImg = closeBtnGO.AddComponent<Image>();
            closeBtnImg.color = CloseButtonColor;
            Button closeBtn = closeBtnGO.AddComponent<Button>();
            closeBtn.targetGraphic = closeBtnImg;
            GameObject closeLabel = CreateUIObject("X", closeBtnGO.transform);
            StretchFull(closeLabel);
            var closeLabelTMP = closeLabel.AddComponent<TextMeshProUGUI>();
            closeLabelTMP.text = "✕";
            closeLabelTMP.fontSize = 20;
            closeLabelTMP.alignment = TextAlignmentOptions.Center;
            closeLabelTMP.color = TextPrimary;

            // Body scroll area
            GameObject body = CreateUIObject("Body", panel.transform);
            RectTransform bodyRT = body.GetComponent<RectTransform>();
            bodyRT.anchorMin = new Vector2(0, 0);
            bodyRT.anchorMax = new Vector2(1, 1);
            bodyRT.offsetMin = new Vector2(16, 100);
            bodyRT.offsetMax = new Vector2(-16, -60);

            // Left column (description + objectives)
            GameObject leftCol = CreateUIObject("LeftColumn", body.transform);
            RectTransform leftRT = leftCol.GetComponent<RectTransform>();
            leftRT.anchorMin = new Vector2(0, 0);
            leftRT.anchorMax = new Vector2(0.6f, 1);
            leftRT.offsetMin = Vector2.zero;
            leftRT.offsetMax = new Vector2(-8, 0);

            // Description
            GameObject descSectionLabel = CreateSectionLabel(leftCol.transform, "DESCRIPTION", 0);
            GameObject descGO = CreateUIObject("Description", leftCol.transform);
            RectTransform descRT = descGO.GetComponent<RectTransform>();
            descRT.anchorMin = new Vector2(0, 0.65f);
            descRT.anchorMax = new Vector2(1, 0.9f);
            descRT.offsetMin = new Vector2(0, 0);
            descRT.offsetMax = new Vector2(0, -20);
            TextMeshProUGUI descTMP = descGO.AddComponent<TextMeshProUGUI>();
            descTMP.text = "Quest description goes here.";
            descTMP.fontSize = 15;
            descTMP.color = TextSecondary;
            descTMP.textWrappingMode = TextWrappingModes.Normal;

            // Objectives
            GameObject objSectionLabel = CreateSectionLabel(leftCol.transform, "OBJECTIVES", 0);
            // Use a scroll view for objectives list
            GameObject objScroll = CreateUIObject("ObjectivesScroll", leftCol.transform);
            RectTransform objScrollRT = objScroll.GetComponent<RectTransform>();
            objScrollRT.anchorMin = new Vector2(0, 0);
            objScrollRT.anchorMax = new Vector2(1, 0.62f);
            objScrollRT.offsetMin = Vector2.zero;
            objScrollRT.offsetMax = new Vector2(0, -20);
            ScrollRect objScrollRect = objScroll.AddComponent<ScrollRect>();
            objScrollRect.horizontal = false;

            GameObject objViewport = CreateUIObject("Viewport", objScroll.transform);
            StretchFull(objViewport);
            objViewport.AddComponent<Mask>().showMaskGraphic = false;
            objViewport.AddComponent<Image>().color = Color.clear;
            objScrollRect.viewport = objViewport.GetComponent<RectTransform>();

            GameObject objContent = CreateUIObject("Content", objViewport.transform);
            RectTransform objContentRT = objContent.GetComponent<RectTransform>();
            objContentRT.anchorMin = new Vector2(0, 1);
            objContentRT.anchorMax = new Vector2(1, 1);
            objContentRT.pivot = new Vector2(0.5f, 1);
            objContentRT.sizeDelta = new Vector2(0, 0);
            VerticalLayoutGroup objVLG = objContent.AddComponent<VerticalLayoutGroup>();
            objVLG.spacing = 4;
            objVLG.childForceExpandWidth = true;
            objVLG.childForceExpandHeight = false;
            objVLG.childControlHeight = false;
            ContentSizeFitter objCSF = objContent.AddComponent<ContentSizeFitter>();
            objCSF.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            objScrollRect.content = objContentRT;

            // Right column (rewards + meta)
            GameObject rightCol = CreateUIObject("RightColumn", body.transform);
            RectTransform rightRT = rightCol.GetComponent<RectTransform>();
            rightRT.anchorMin = new Vector2(0.6f, 0);
            rightRT.anchorMax = new Vector2(1, 1);
            rightRT.offsetMin = new Vector2(8, 0);
            rightRT.offsetMax = Vector2.zero;
            rightCol.AddComponent<Image>().color = new Color(0.08f, 0.08f, 0.12f, 0.5f);

            // Rewards section
            CreateSectionLabel(rightCol.transform, "REWARDS", 0);
            GameObject rewardsGO = CreateUIObject("RewardsText", rightCol.transform);
            RectTransform rewardsRT = rewardsGO.GetComponent<RectTransform>();
            rewardsRT.anchorMin = new Vector2(0, 0.55f);
            rewardsRT.anchorMax = new Vector2(1, 0.90f);
            rewardsRT.offsetMin = new Vector2(10, 0);
            rewardsRT.offsetMax = new Vector2(-10, -20);
            TextMeshProUGUI rewardsTMP = rewardsGO.AddComponent<TextMeshProUGUI>();
            rewardsTMP.text = "500 Gold\n200 XP";
            rewardsTMP.fontSize = 15;
            rewardsTMP.color = new Color(0.90f, 0.75f, 0.30f);

            // Quest giver
            CreateSectionLabel(rightCol.transform, "QUEST GIVER", 0);
            GameObject giverGO = CreateUIObject("QuestGiverText", rightCol.transform);
            RectTransform giverRT = giverGO.GetComponent<RectTransform>();
            giverRT.anchorMin = new Vector2(0, 0.38f);
            giverRT.anchorMax = new Vector2(1, 0.52f);
            giverRT.offsetMin = new Vector2(10, 0);
            giverRT.offsetMax = new Vector2(-10, 0);
            TextMeshProUGUI giverTMP = giverGO.AddComponent<TextMeshProUGUI>();
            giverTMP.text = "Quest Giver: Sage";
            giverTMP.fontSize = 14;
            giverTMP.color = TextSecondary;

            // Status
            GameObject statusGO = CreateUIObject("StatusText", rightCol.transform);
            RectTransform statusRT = statusGO.GetComponent<RectTransform>();
            statusRT.anchorMin = new Vector2(0, 0.26f);
            statusRT.anchorMax = new Vector2(1, 0.35f);
            statusRT.offsetMin = new Vector2(10, 0);
            statusRT.offsetMax = new Vector2(-10, 0);
            TextMeshProUGUI statusTMP = statusGO.AddComponent<TextMeshProUGUI>();
            statusTMP.text = "In Progress";
            statusTMP.fontSize = 14;
            statusTMP.fontStyle = FontStyles.Italic;
            statusTMP.color = TextMuted;

            // Action buttons
            (GameObject trackBtnGO, Button trackBtn) = CreateLabeledButton(rightCol.transform,
                "TrackButton", "Track Quest", TrackButtonColor,
                new Vector2(0, 0.12f), new Vector2(1, 0.24f));

            (GameObject abandonBtnGO, Button abandonBtn) = CreateLabeledButton(rightCol.transform,
                "AbandonButton", "Abandon Quest", AbandonButtonColor,
                new Vector2(0, 0f), new Vector2(1, 0.11f));

            // Footer status bar
            GameObject footer = CreateUIObject("Footer", panel.transform);
            RectTransform footerRT = footer.GetComponent<RectTransform>();
            footerRT.anchorMin = new Vector2(0, 0);
            footerRT.anchorMax = new Vector2(1, 0);
            footerRT.pivot     = new Vector2(0.5f, 0);
            footerRT.sizeDelta = new Vector2(0, 96);
            footerRT.anchoredPosition = Vector2.zero;
            footer.AddComponent<Image>().color = TabBarBackground;

            // Wire QuestDetailPopup component
            QuestDetailPopup popup = overlay.AddComponent<QuestDetailPopup>();
            SerializedObject pso = new SerializedObject(popup);
            pso.FindProperty("popupRoot").objectReferenceValue = overlay;
            pso.FindProperty("canvasGroup").objectReferenceValue = overlay.GetComponent<CanvasGroup>();
            pso.FindProperty("titleText").objectReferenceValue = titleTMP;
            pso.FindProperty("questIconImage").objectReferenceValue = iconImg;
            pso.FindProperty("descriptionText").objectReferenceValue = descTMP;
            pso.FindProperty("objectivesContainer").objectReferenceValue = objContent.transform;
            pso.FindProperty("objectiveRowPrefab").objectReferenceValue = objectiveRowPrefab;
            pso.FindProperty("rewardsText").objectReferenceValue = rewardsTMP;
            pso.FindProperty("questGiverText").objectReferenceValue = giverTMP;
            pso.FindProperty("statusText").objectReferenceValue = statusTMP;
            pso.FindProperty("closeButton").objectReferenceValue = closeBtn;
            pso.FindProperty("trackButton").objectReferenceValue = trackBtn;
            pso.FindProperty("abandonButton").objectReferenceValue = abandonBtn;
            pso.ApplyModifiedProperties();

            overlay.SetActive(false);
            return overlay;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  QUEST ROW PREFAB
        // ─────────────────────────────────────────────────────────────────────
        private GameObject CreateQuestRowPrefab()
        {
            GameObject row = CreateUIObject("QuestRow", null);
            RectTransform rowRT = row.GetComponent<RectTransform>();
            rowRT.sizeDelta = new Vector2(0, 72);

            // Background
            Image rowBg = row.AddComponent<Image>();
            rowBg.color = RowBackground;

            // Make the whole row a clickable button
            Button rowBtn = row.AddComponent<Button>();
            rowBtn.targetGraphic = rowBg;
            ColorBlock rowColors = rowBtn.colors;
            rowColors.normalColor      = RowBackground;
            rowColors.highlightedColor = new Color(0.20f, 0.20f, 0.28f, 0.9f);
            rowColors.pressedColor     = new Color(0.10f, 0.10f, 0.14f, 0.9f);
            rowBtn.colors = rowColors;

            // Icon
            GameObject iconGO = CreateUIObject("QuestIcon", row.transform);
            RectTransform iconRT = iconGO.GetComponent<RectTransform>();
            iconRT.anchorMin = new Vector2(0, 0.5f);
            iconRT.anchorMax = new Vector2(0, 0.5f);
            iconRT.pivot     = new Vector2(0, 0.5f);
            iconRT.sizeDelta = new Vector2(48, 48);
            iconRT.anchoredPosition = new Vector2(10, 0);
            Image iconImg = iconGO.AddComponent<Image>();
            iconImg.color = TextSecondary;

            // Quest name
            GameObject nameGO = CreateUIObject("QuestName", row.transform);
            RectTransform nameRT = nameGO.GetComponent<RectTransform>();
            nameRT.anchorMin = new Vector2(0, 0.5f);
            nameRT.anchorMax = new Vector2(0.5f, 1);
            nameRT.offsetMin = new Vector2(66, 0);
            nameRT.offsetMax = new Vector2(0, -6);
            TextMeshProUGUI nameTMP = nameGO.AddComponent<TextMeshProUGUI>();
            nameTMP.text = "Quest Name";
            nameTMP.fontSize = 16;
            nameTMP.fontStyle = FontStyles.Bold;
            nameTMP.alignment = TextAlignmentOptions.MidlineLeft;
            nameTMP.color = TextPrimary;
            nameTMP.overflowMode = TextOverflowModes.Ellipsis;

            // Progress text
            GameObject progressGO = CreateUIObject("ProgressText", row.transform);
            RectTransform progressRT = progressGO.GetComponent<RectTransform>();
            progressRT.anchorMin = new Vector2(0, 0);
            progressRT.anchorMax = new Vector2(0.5f, 0.5f);
            progressRT.offsetMin = new Vector2(66, 6);
            progressRT.offsetMax = new Vector2(0, 0);
            TextMeshProUGUI progressTMP = progressGO.AddComponent<TextMeshProUGUI>();
            progressTMP.text = "3/5 enemies";
            progressTMP.fontSize = 13;
            progressTMP.alignment = TextAlignmentOptions.MidlineLeft;
            progressTMP.color = TextMuted;

            // Reward text
            GameObject rewardGO = CreateUIObject("RewardText", row.transform);
            RectTransform rewardRT = rewardGO.GetComponent<RectTransform>();
            rewardRT.anchorMin = new Vector2(0.5f, 0);
            rewardRT.anchorMax = new Vector2(0.72f, 1);
            rewardRT.offsetMin = new Vector2(8, 8);
            rewardRT.offsetMax = new Vector2(-8, -8);
            TextMeshProUGUI rewardTMP = rewardGO.AddComponent<TextMeshProUGUI>();
            rewardTMP.text = "500 Gold";
            rewardTMP.fontSize = 14;
            rewardTMP.alignment = TextAlignmentOptions.Midline;
            rewardTMP.color = new Color(0.90f, 0.75f, 0.30f);

            // Complete button (right side)
            GameObject completeBtnGO = CreateUIObject("CompleteButtonArea", row.transform);
            RectTransform completeAreaRT = completeBtnGO.GetComponent<RectTransform>();
            completeAreaRT.anchorMin = new Vector2(0.72f, 0);
            completeAreaRT.anchorMax = new Vector2(1, 1);
            completeAreaRT.offsetMin = new Vector2(4, 8);
            completeAreaRT.offsetMax = new Vector2(-8, -8);

            Image completeAreaImg = completeBtnGO.AddComponent<Image>();
            completeAreaImg.color = CompleteButtonColor;
            Button completeBtn = completeBtnGO.AddComponent<Button>();
            completeBtn.targetGraphic = completeAreaImg;
            ColorBlock compColors = completeBtn.colors;
            compColors.normalColor      = CompleteButtonColor;
            compColors.highlightedColor = new Color(0.28f, 0.68f, 0.33f, 1f);
            compColors.pressedColor     = new Color(0.14f, 0.40f, 0.18f, 1f);
            compColors.disabledColor    = new Color(0.25f, 0.25f, 0.25f, 0.5f);
            completeBtn.colors = compColors;

            GameObject completeLabelGO = CreateUIObject("Label", completeBtnGO.transform);
            StretchFull(completeLabelGO);
            TextMeshProUGUI completeLabelTMP = completeLabelGO.AddComponent<TextMeshProUGUI>();
            completeLabelTMP.text = "Complete";
            completeLabelTMP.fontSize = 14;
            completeLabelTMP.fontStyle = FontStyles.Bold;
            completeLabelTMP.alignment = TextAlignmentOptions.Center;
            completeLabelTMP.color = TextPrimary;

            // Bottom divider
            GameObject divider = CreateUIObject("Divider", row.transform);
            RectTransform dividerRT = divider.GetComponent<RectTransform>();
            dividerRT.anchorMin = new Vector2(0, 0);
            dividerRT.anchorMax = new Vector2(1, 0);
            dividerRT.pivot     = new Vector2(0.5f, 0);
            dividerRT.sizeDelta = new Vector2(0, 1);
            dividerRT.anchoredPosition = Vector2.zero;
            divider.AddComponent<Image>().color = new Color(1, 1, 1, 0.05f);

            // Wire QuestRowUI component
            QuestRowUI rowUI = row.AddComponent<QuestRowUI>();
            SerializedObject rso = new SerializedObject(rowUI);
            rso.FindProperty("questNameText").objectReferenceValue   = nameTMP;
            rso.FindProperty("rewardText").objectReferenceValue      = rewardTMP;
            rso.FindProperty("progressText").objectReferenceValue    = progressTMP;
            rso.FindProperty("questIcon").objectReferenceValue       = iconImg;
            rso.FindProperty("rowButton").objectReferenceValue       = rowBtn;
            rso.FindProperty("completeButton").objectReferenceValue  = completeBtn;
            rso.FindProperty("completeButtonObject").objectReferenceValue = completeBtnGO;
            rso.FindProperty("backgroundImage").objectReferenceValue = rowBg;
            rso.FindProperty("normalColor").colorValue               = RowBackground;
            rso.FindProperty("completableColor").colorValue          = RowCompletableColor;
            rso.ApplyModifiedProperties();

            // Save as prefab
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(row, QuestRowPrefabPath);
            DestroyImmediate(row);

            Debug.Log($"[QuestUISetupWizard] QuestRow prefab saved to: {QuestRowPrefabPath}");
            return prefab;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  OBJECTIVE ROW PREFAB
        // ─────────────────────────────────────────────────────────────────────
        private GameObject CreateObjectiveRowPrefab()
        {
            GameObject row = CreateUIObject("QuestObjectiveRow", null);
            RectTransform rowRT = row.GetComponent<RectTransform>();
            rowRT.sizeDelta = new Vector2(0, 30);

            HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 8;
            hlg.padding = new RectOffset(4, 4, 2, 2);
            hlg.childAlignment = TextAnchor.MiddleLeft;
            hlg.childForceExpandWidth = false;
            hlg.childForceExpandHeight = false;
            hlg.childControlHeight = false;

            // Checkmark icon
            GameObject checkGO = CreateUIObject("Checkmark", row.transform);
            RectTransform checkRT = checkGO.GetComponent<RectTransform>();
            checkRT.sizeDelta = new Vector2(20, 20);
            Image checkImg = checkGO.AddComponent<Image>();
            checkImg.color = CheckmarkColor;
            LayoutElement checkLE = checkGO.AddComponent<LayoutElement>();
            checkLE.preferredWidth = 20;
            checkLE.preferredHeight = 20;

            // Bullet icon
            GameObject bulletGO = CreateUIObject("Bullet", row.transform);
            RectTransform bulletRT = bulletGO.GetComponent<RectTransform>();
            bulletRT.sizeDelta = new Vector2(20, 20);
            Image bulletImg = bulletGO.AddComponent<Image>();
            bulletImg.color = BulletColor;
            LayoutElement bulletLE = bulletGO.AddComponent<LayoutElement>();
            bulletLE.preferredWidth = 20;
            bulletLE.preferredHeight = 20;

            // Objective text
            GameObject textGO = CreateUIObject("ObjectiveText", row.transform);
            RectTransform textRT = textGO.GetComponent<RectTransform>();
            textRT.sizeDelta = new Vector2(200, 24);
            TextMeshProUGUI textTMP = textGO.AddComponent<TextMeshProUGUI>();
            textTMP.text = "Objective text";
            textTMP.fontSize = 14;
            textTMP.color = TextSecondary;
            textTMP.alignment = TextAlignmentOptions.MidlineLeft;
            LayoutElement textLE = textGO.AddComponent<LayoutElement>();
            textLE.flexibleWidth = 1;
            textLE.preferredHeight = 24;

            // Wire QuestObjectiveRowUI
            QuestObjectiveRowUI objUI = row.AddComponent<QuestObjectiveRowUI>();
            SerializedObject oso = new SerializedObject(objUI);
            oso.FindProperty("objectiveText").objectReferenceValue = textTMP;
            oso.FindProperty("checkmarkIcon").objectReferenceValue = checkImg;
            oso.FindProperty("bulletIcon").objectReferenceValue    = bulletImg;
            oso.ApplyModifiedProperties();

            // Save as prefab
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(row, ObjectiveRowPrefabPath);
            DestroyImmediate(row);

            Debug.Log($"[QuestUISetupWizard] QuestObjectiveRow prefab saved to: {ObjectiveRowPrefabPath}");
            return prefab;
        }

        // ─────────────────────────────────────────────────────────────────────
        //  HELPERS
        // ─────────────────────────────────────────────────────────────────────
        private GameObject CreateUIObject(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.AddComponent<RectTransform>();
            if (parent != null)
            {
                go.transform.SetParent(parent, false);
            }
            return go;
        }

        private void StretchFull(GameObject go)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;
        }

        private void StretchWithOffsets(GameObject go, float left, float bottom, float right, float top)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
        }

        private GameObject CreateSectionLabel(Transform parent, string text, float yAnchorMin)
        {
            GameObject labelGO = CreateUIObject($"SectionLabel_{text}", parent);
            TextMeshProUGUI label = labelGO.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = 11;
            label.fontStyle = FontStyles.Bold;
            label.color = TextMuted;
            label.alignment = TextAlignmentOptions.MidlineLeft;
            return labelGO;
        }

        private (GameObject go, Button btn) CreateLabeledButton(Transform parent, string name,
            string label, Color color, Vector2 anchorMin, Vector2 anchorMax)
        {
            GameObject go = CreateUIObject(name, parent);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = new Vector2(8, 4);
            rt.offsetMax = new Vector2(-8, -4);

            Image img = go.AddComponent<Image>();
            img.color = color;

            Button btn = go.AddComponent<Button>();
            btn.targetGraphic = img;

            GameObject textGO = CreateUIObject("Label", go.transform);
            StretchFull(textGO);
            TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 13;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = TextPrimary;

            return (go, btn);
        }

        private void EnsureDirectory()
        {
            if (!System.IO.Directory.Exists(PrefabDirectory))
            {
                System.IO.Directory.CreateDirectory(PrefabDirectory);
            }
        }
    }
}
