using Soulcast.Combat.Data;
using Soulcast.Inventory.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.EditorTools
{
    public static class RunePanelReworkPrefabBuilder
    {
        private const string PrefabPath = "Assets/00 Soulcast/Prefabs/UI/UI Folder.prefab";
        private const string RuneIconDatabasePath = "Assets/00 Soulcast/Data/RuneIconDatabase.asset";
        private const string RuneRarityDatabasePath = "Assets/00 Soulcast/Data/RuneRarityDatabase.asset";
        private const string StarPrefabPath = "Assets/00 Soulcast/Prefabs/UI/StarIcon.prefab";
        private const string PanelSpritePath = "Assets/00 Soulcast/2D/GUI/InfoPanelBG.png";
        private const string HeaderSpritePath = "Assets/00 Soulcast/2D/GUI/HeaderPanel.png";
        private const string ButtonSpritePath = "Assets/00 Soulcast/2D/GUI/Button.png";
        private const string HexagonSpritePath = "Assets/00 Soulcast/2D/GUI/Hexagon.png";
        private const string MonsterIconSpritePath = "Assets/00 Soulcast/2D/GUI/MonsterIcon.png";

        private const float RootPadding = 12f;
        private const float ContentSpacing = 10f;
        private const float MonsterColumnWidth = 440f;
        private const float FilterColumnWidth = 320f;
        private const float BottomStripHeight = 132f;
        private const float SlotSize = 104f;
        private const float RuneSlotRarityBackgroundSize = 80f;
        private const float RuneCardSize = 124f;
        private const float RuneCardRarityBackgroundSize = 88f;
        private const int RuneGridColumns = 5;
        private const int UiLayerFallback = 5;

        private static readonly Color PanelColor = new Color(0.09f, 0.08f, 0.09f, 0.86f);
        private static readonly Color SoftPanelColor = new Color(0.14f, 0.13f, 0.14f, 0.82f);
        private static readonly Color LightPanelColor = new Color(0.75f, 0.8f, 0.82f, 0.74f);
        private static readonly Color BluePanelColor = new Color(0.08f, 0.18f, 0.25f, 0.95f);
        private static readonly Color AccentBlue = new Color(0.48f, 0.78f, 1f, 1f);
        private static readonly Color Gold = new Color(1f, 0.82f, 0.28f, 1f);
        private static readonly Color White = Color.white;

        [MenuItem("Soulcast/UI/Rebuild Rune Panel Rework")]
        public static void RebuildRunePanel()
        {
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                Undo.RegisterFullObjectHierarchyUndo(prefabRoot, "Rebuild Rune Panel Rework");

                Transform runePanelTransform = FindChildByName(prefabRoot.transform, "RunePanel");
                if (runePanelTransform == null)
                {
                    Debug.LogError($"[RunePanelReworkPrefabBuilder] RunePanel was not found in {PrefabPath}.");
                    return;
                }

                RebuildPanel(runePanelTransform);
                WireMonsterInventory(prefabRoot, runePanelTransform.GetComponent<RuneInventoryPanelUI>());

                EditorUtility.SetDirty(prefabRoot);
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, PrefabPath);
                AssetDatabase.SaveAssets();
                Debug.Log("[RunePanelReworkPrefabBuilder] RunePanel rework prefab rebuilt successfully.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(prefabRoot);
            }
        }

        private static void RebuildPanel(Transform runePanelTransform)
        {
            ClearChildren(runePanelTransform);
            SetLayerRecursive(runePanelTransform.gameObject, GetUiLayer());

            RectTransform panelRect = runePanelTransform.GetComponent<RectTransform>();
            Stretch(panelRect, RootPadding, RootPadding, RootPadding, RootPadding);

            Image panelImage = runePanelTransform.GetComponent<Image>();
            if (panelImage != null)
            {
                panelImage.sprite = LoadSprite(PanelSpritePath);
                panelImage.type = Image.Type.Sliced;
                panelImage.color = new Color(0.28f, 0.09f, 0.1f, 0.72f);
                panelImage.raycastTarget = true;
            }

            RuneInventoryPanelUI panel = runePanelTransform.GetComponent<RuneInventoryPanelUI>();
            if (panel == null)
            {
                panel = runePanelTransform.gameObject.AddComponent<RuneInventoryPanelUI>();
            }

            GameObject root = CreateChild("RunePanelReworkRoot", runePanelTransform, typeof(VerticalLayoutGroup));
            Stretch(root.GetComponent<RectTransform>());
            VerticalLayoutGroup rootLayout = root.GetComponent<VerticalLayoutGroup>();
            rootLayout.padding = new RectOffset(0, 0, 0, 0);
            rootLayout.spacing = ContentSpacing;
            rootLayout.childControlWidth = true;
            rootLayout.childControlHeight = true;
            rootLayout.childForceExpandWidth = true;
            rootLayout.childForceExpandHeight = false;

            GameObject contentRow = CreateChild("RuneContentRow", root.transform, typeof(HorizontalLayoutGroup));
            SetLayoutElement(contentRow, flexibleWidth: 1f, flexibleHeight: 1f);
            HorizontalLayoutGroup contentLayout = contentRow.GetComponent<HorizontalLayoutGroup>();
            contentLayout.spacing = ContentSpacing;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = false;
            contentLayout.childForceExpandHeight = true;

            RuneMonsterSummaryUI summaryUI;
            RuneEquipmentPanelUI equipmentUI;
            RuneSetEffectsUI setEffectsUI;
            RuneStatsPreviewUI statsPreviewUI;
            CreateMonsterColumn(contentRow.transform, out summaryUI, out equipmentUI, out setEffectsUI, out statsPreviewUI);

            RuneInventoryFilterUI filterUI = CreateFilterColumn(contentRow.transform);

            RuneSlotTabFilterUI slotFilterUI;
            Transform runeCardsContainer;
            ScrollRect runeScrollRect;
            RuneCardUI runeCardTemplate;
            TextMeshProUGUI inventoryCountText;
            TextMeshProUGUI emptyInventoryText;
            Button equipButton;
            Button unequipButton;
            Button disassembleButton;
            Button autoEquipButton;
            TextMeshProUGUI selectedRuneText;
            CreateInventoryColumn(
                contentRow.transform,
                out slotFilterUI,
                out runeCardsContainer,
                out runeScrollRect,
                out runeCardTemplate,
                out inventoryCountText,
                out emptyInventoryText,
                out equipButton,
                out unequipButton,
                out disassembleButton,
                out autoEquipButton,
                out selectedRuneText);

            RuneMonsterStripUI monsterStripUI = CreateMonsterStrip(root.transform);

            SetObjectReference(panel, "monsterSummaryUI", summaryUI);
            SetObjectReference(panel, "equipmentPanel", equipmentUI);
            SetObjectReference(panel, "setEffectsUI", setEffectsUI);
            SetObjectReference(panel, "statsPreviewUI", statsPreviewUI);
            SetObjectReference(panel, "filterUI", filterUI);
            SetObjectReference(panel, "slotFilterUI", slotFilterUI);
            SetObjectReference(panel, "monsterStripUI", monsterStripUI);
            SetObjectReference(panel, "runeCardsContainer", runeCardsContainer);
            SetObjectReference(panel, "runeScrollRect", runeScrollRect);
            SetObjectReference(panel, "runeCardPrefab", runeCardTemplate);
            SetObjectReference(panel, "inventoryCountText", inventoryCountText);
            SetObjectReference(panel, "emptyInventoryText", emptyInventoryText);
            SetObjectReference(panel, "equipButton", equipButton);
            SetObjectReference(panel, "unequipButton", unequipButton);
            SetObjectReference(panel, "disassembleButton", disassembleButton);
            SetObjectReference(panel, "autoEquipButton", autoEquipButton);
            SetObjectReference(panel, "selectedRuneText", selectedRuneText);
        }

        private static void CreateMonsterColumn(
            Transform parent,
            out RuneMonsterSummaryUI summaryUI,
            out RuneEquipmentPanelUI equipmentUI,
            out RuneSetEffectsUI setEffectsUI,
            out RuneStatsPreviewUI statsPreviewUI)
        {
            GameObject column = CreatePanel("MonsterColumn", parent, PanelColor);
            SetLayoutElement(column, preferredWidth: MonsterColumnWidth, flexibleHeight: 1f);
            VerticalLayoutGroup columnLayout = column.AddComponent<VerticalLayoutGroup>();
            columnLayout.padding = new RectOffset(12, 12, 12, 12);
            columnLayout.spacing = 8f;
            columnLayout.childControlWidth = true;
            columnLayout.childControlHeight = true;
            columnLayout.childForceExpandHeight = false;

            summaryUI = CreateMonsterSummary(column.transform);
            equipmentUI = CreateEquipmentPanel(column.transform);
            setEffectsUI = CreateSetEffectsPanel(column.transform);
            statsPreviewUI = CreateStatsPreviewPanel(column.transform);
        }

        private static RuneMonsterSummaryUI CreateMonsterSummary(Transform parent)
        {
            GameObject summary = CreatePanel("SelectedMonsterSummary", parent, new Color(0.42f, 0.08f, 0.08f, 0.88f));
            SetLayoutElement(summary, flexibleWidth: 1f, preferredHeight: 178f);
            VerticalLayoutGroup summaryLayout = summary.AddComponent<VerticalLayoutGroup>();
            summaryLayout.padding = new RectOffset(12, 12, 10, 10);
            summaryLayout.spacing = 8f;
            summaryLayout.childControlWidth = true;
            summaryLayout.childControlHeight = true;
            summaryLayout.childForceExpandHeight = false;

            GameObject headerRow = CreateChild("HeaderRow", summary.transform, typeof(HorizontalLayoutGroup));
            SetLayoutElement(headerRow, flexibleWidth: 1f, preferredHeight: 118f);
            HorizontalLayoutGroup headerLayout = headerRow.GetComponent<HorizontalLayoutGroup>();
            headerLayout.spacing = 12f;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = false;

            GameObject portraitFrame = CreatePanel("PortraitFrame", headerRow.transform, BluePanelColor);
            SetLayoutElement(portraitFrame, preferredWidth: 112f, preferredHeight: 112f);
            Image portraitFrameImage = portraitFrame.GetComponent<Image>();
            portraitFrameImage.sprite = LoadSprite(MonsterIconSpritePath);
            portraitFrameImage.type = Image.Type.Sliced;

            Image portrait = CreateImage("Portrait", portraitFrame.transform, White);
            Stretch(portrait.GetComponent<RectTransform>(), 8f, 8f, 8f, 8f);

            GameObject infoStack = CreateChild("InfoStack", headerRow.transform, typeof(VerticalLayoutGroup));
            SetLayoutElement(infoStack, flexibleWidth: 1f, preferredHeight: 112f);
            VerticalLayoutGroup infoLayout = infoStack.GetComponent<VerticalLayoutGroup>();
            infoLayout.spacing = 4f;
            infoLayout.childControlWidth = true;
            infoLayout.childControlHeight = true;
            infoLayout.childForceExpandHeight = false;

            GameObject titleRow = CreateChild("TitleRow", infoStack.transform, typeof(HorizontalLayoutGroup));
            SetLayoutElement(titleRow, flexibleWidth: 1f, preferredHeight: 40f);
            HorizontalLayoutGroup titleLayout = titleRow.GetComponent<HorizontalLayoutGroup>();
            titleLayout.spacing = 8f;
            titleLayout.childAlignment = TextAnchor.MiddleLeft;

            Image elementIcon = CreateImage("ElementIcon", titleRow.transform, White);
            SetLayoutElement(elementIcon.gameObject, preferredWidth: 34f, preferredHeight: 34f);

            TextMeshProUGUI nameText = CreateText("MonsterName", titleRow.transform, "Monster", 28, White, TextAlignmentOptions.Left);
            SetLayoutElement(nameText.gameObject, flexibleWidth: 1f, preferredHeight: 40f);

            TextMeshProUGUI roleText = CreateText("RoleText", infoStack.transform, "Role", 16, new Color(0.82f, 0.9f, 1f), TextAlignmentOptions.Left);
            SetLayoutElement(roleText.gameObject, flexibleWidth: 1f, preferredHeight: 22f);

            Transform starsContainer = CreateHorizontalContainer("StarsContainer", infoStack.transform, 4f);
            SetLayoutElement(starsContainer.gameObject, flexibleWidth: 1f, preferredHeight: 24f);

            GameObject levelRow = CreateChild("LevelRow", summary.transform, typeof(HorizontalLayoutGroup));
            SetLayoutElement(levelRow, flexibleWidth: 1f, preferredHeight: 28f);
            HorizontalLayoutGroup levelLayout = levelRow.GetComponent<HorizontalLayoutGroup>();
            levelLayout.spacing = 8f;

            TextMeshProUGUI levelText = CreateText("LevelText", levelRow.transform, "Lv.1/15", 18, White, TextAlignmentOptions.Left);
            SetLayoutElement(levelText.gameObject, preferredWidth: 92f, preferredHeight: 28f);

            Slider expSlider = CreateSlider("ExperienceSlider", levelRow.transform);
            SetLayoutElement(expSlider.gameObject, flexibleWidth: 1f, preferredHeight: 20f);

            TextMeshProUGUI expText = CreateText("ExperienceText", levelRow.transform, "0/0", 16, White, TextAlignmentOptions.Right);
            SetLayoutElement(expText.gameObject, preferredWidth: 82f, preferredHeight: 28f);

            RuneMonsterSummaryUI summaryUI = summary.AddComponent<RuneMonsterSummaryUI>();
            SetObjectReference(summaryUI, "portraitImage", portrait);
            SetObjectReference(summaryUI, "elementIconImage", elementIcon);
            SetObjectReference(summaryUI, "nameText", nameText);
            SetObjectReference(summaryUI, "roleText", roleText);
            SetObjectReference(summaryUI, "levelText", levelText);
            SetObjectReference(summaryUI, "experienceSlider", expSlider);
            SetObjectReference(summaryUI, "experienceText", expText);
            SetObjectReference(summaryUI, "starsContainer", starsContainer);
            SetObjectReference(summaryUI, "starPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(StarPrefabPath));
            return summaryUI;
        }

        private static RuneEquipmentPanelUI CreateEquipmentPanel(Transform parent)
        {
            GameObject equipment = CreatePanel("EquippedRunes", parent, SoftPanelColor);
            SetLayoutElement(equipment, flexibleWidth: 1f, preferredHeight: 260f);
            VerticalLayoutGroup equipmentLayout = equipment.AddComponent<VerticalLayoutGroup>();
            equipmentLayout.padding = new RectOffset(8, 8, 8, 8);
            equipmentLayout.spacing = 4f;
            equipmentLayout.childControlWidth = true;
            equipmentLayout.childControlHeight = true;

            TextMeshProUGUI title = CreateText("EquippedRunesTitle", equipment.transform, "Equipped Runes", 18, Gold, TextAlignmentOptions.Center);
            SetLayoutElement(title.gameObject, flexibleWidth: 1f, preferredHeight: 24f);

            GameObject slotsContainer = CreatePanel("RuneSlotCircle", equipment.transform, new Color(0.18f, 0.12f, 0.18f, 0.64f));
            SetLayoutElement(slotsContainer, flexibleWidth: 1f, preferredHeight: 218f);

            RuneSlotUI[] slots = new RuneSlotUI[GameConstants.Runes.TotalRuneSlots];
            Vector2[] positions =
            {
                new Vector2(0f, 74f),
                new Vector2(108f, 30f),
                new Vector2(108f, -70f),
                new Vector2(0f, -112f),
                new Vector2(-108f, -70f),
                new Vector2(-108f, 30f)
            };

            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = CreateRuneSlot(slotsContainer.transform, i + 1, positions[i]);
            }

            RuneEquipmentPanelUI equipmentUI = equipment.AddComponent<RuneEquipmentPanelUI>();
            SetObjectReference(equipmentUI, "slotsContainer", slotsContainer.transform);
            SetObjectReferenceArray(equipmentUI, "slots", slots);
            return equipmentUI;
        }

        private static RuneSlotUI CreateRuneSlot(Transform parent, int slotNumber, Vector2 anchoredPosition)
        {
            GameObject slot = CreatePanel($"Slot{slotNumber}", parent, BluePanelColor, typeof(Button));
            RectTransform rect = slot.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(SlotSize, SlotSize * 0.92f);

            Button button = slot.GetComponent<Button>();
            button.targetGraphic = slot.GetComponent<Image>();

            Image rarityBackground = CreateImage("RarityBackground", slot.transform, White);
            Anchor(
                rarityBackground.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(RuneSlotRarityBackgroundSize, RuneSlotRarityBackgroundSize));
            rarityBackground.preserveAspect = true;
            rarityBackground.gameObject.SetActive(true);
            rarityBackground.enabled = false;

            TextMeshProUGUI slotText = CreateText("SlotNumber", slot.transform, slotNumber.ToString(), 18, White, TextAlignmentOptions.Center);
            Anchor(slotText.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -20f), new Vector2(34f, 28f));

            Image runeIcon = CreateImage("RuneIcon", slot.transform, White);
            Anchor(runeIcon.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48f, 48f));
            runeIcon.raycastTarget = false;

            GameObject equippedRoot = CreateChild("EquippedRoot", slot.transform);
            Stretch(equippedRoot.GetComponent<RectTransform>());

            TextMeshProUGUI setText = CreateText("SetText", equippedRoot.transform, "Fatal", 13, White, TextAlignmentOptions.Center);
            Anchor(setText.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -16f), new Vector2(-8f, 20f));

            TextMeshProUGUI rarityText = CreateText("RarityText", equippedRoot.transform, "***", 13, Gold, TextAlignmentOptions.Left);
            Anchor(rarityText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(4f, 13f), new Vector2(-4f, 20f));

            TextMeshProUGUI levelText = CreateText("LevelText", equippedRoot.transform, "+0", 16, White, TextAlignmentOptions.Right);
            Anchor(levelText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 12f), new Vector2(-4f, 22f));

            TextMeshProUGUI mainStatText = CreateText("MainStatText", equippedRoot.transform, "ATK +0", 12, White, TextAlignmentOptions.Center);
            Anchor(mainStatText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(4f, 1f), new Vector2(-4f, 18f));

            TextMeshProUGUI emptyText = CreateText("EmptyText", slot.transform, "Empty", 16, new Color(0.78f, 0.84f, 0.9f), TextAlignmentOptions.Center);
            Stretch(emptyText.GetComponent<RectTransform>());

            Image selectionFrame = CreateSelectionFrame(slot.transform);

            RuneSlotUI slotUI = slot.AddComponent<RuneSlotUI>();
            SetObjectReference(slotUI, "button", button);
            SetObjectReference(slotUI, "background", slot.GetComponent<Image>());
            SetObjectReference(slotUI, "rarityBackground", rarityBackground);
            SetObjectReference(slotUI, "selectionFrame", selectionFrame);
            SetObjectReference(slotUI, "runeIcon", runeIcon);
            SetObjectReference(slotUI, "slotNumberText", slotText);
            SetObjectReference(slotUI, "setText", setText);
            SetObjectReference(slotUI, "levelText", levelText);
            SetObjectReference(slotUI, "rarityText", rarityText);
            SetObjectReference(slotUI, "mainStatText", mainStatText);
            SetObjectReference(slotUI, "emptyText", emptyText);
            SetObjectReference(slotUI, "emptyRoot", emptyText.gameObject);
            SetObjectReference(slotUI, "equippedRoot", equippedRoot);
            SetObjectReference(slotUI, "rarityDatabase", AssetDatabase.LoadAssetAtPath<RuneRarityDatabase>(RuneRarityDatabasePath));
            return slotUI;
        }

        private static RuneSetEffectsUI CreateSetEffectsPanel(Transform parent)
        {
            GameObject setEffects = CreatePanel("SetEffects", parent, SoftPanelColor);
            SetLayoutElement(setEffects, flexibleWidth: 1f, preferredHeight: 94f);
            VerticalLayoutGroup layout = setEffects.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 8, 8);
            layout.spacing = 4f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;

            TextMeshProUGUI title = CreateText("SetEffectsTitle", setEffects.transform, "Set Effects", 17, Gold, TextAlignmentOptions.Left);
            SetLayoutElement(title.gameObject, flexibleWidth: 1f, preferredHeight: 22f);

            Transform rows = CreateVerticalContainer("SetEffectRows", setEffects.transform, 3f);
            SetLayoutElement(rows.gameObject, flexibleWidth: 1f, flexibleHeight: 1f);

            TextMeshProUGUI emptyText = CreateText("EmptySetEffects", rows, "No active set effects", 15, new Color(0.8f, 0.82f, 0.84f), TextAlignmentOptions.Center);
            SetLayoutElement(emptyText.gameObject, flexibleWidth: 1f, preferredHeight: 22f);

            TextMeshProUGUI rowTemplate = CreateText("SetEffectRowTemplate", rows, "Fatal: ATK +35%", 15, AccentBlue, TextAlignmentOptions.Left);
            SetLayoutElement(rowTemplate.gameObject, flexibleWidth: 1f, preferredHeight: 20f);
            rowTemplate.gameObject.SetActive(false);

            RuneSetEffectsUI setEffectsUI = setEffects.AddComponent<RuneSetEffectsUI>();
            SetObjectReference(setEffectsUI, "rowsContainer", rows);
            SetObjectReference(setEffectsUI, "rowTextPrefab", rowTemplate);
            SetObjectReference(setEffectsUI, "emptyStateText", emptyText);
            return setEffectsUI;
        }

        private static RuneStatsPreviewUI CreateStatsPreviewPanel(Transform parent)
        {
            GameObject stats = CreatePanel("StatsPreview", parent, SoftPanelColor);
            SetLayoutElement(stats, flexibleWidth: 1f, flexibleHeight: 1f);
            VerticalLayoutGroup layout = stats.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 8, 8);
            layout.spacing = 4f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;

            TextMeshProUGUI title = CreateText("StatsTitle", stats.transform, "Stats", 17, Gold, TextAlignmentOptions.Left);
            SetLayoutElement(title.gameObject, flexibleWidth: 1f, preferredHeight: 24f);

            Transform rows = CreateVerticalContainer("StatRows", stats.transform, 3f);
            SetLayoutElement(rows.gameObject, flexibleWidth: 1f, flexibleHeight: 1f);

            TextMeshProUGUI emptyText = CreateText("EmptyStats", rows, "No monster selected", 16, new Color(0.8f, 0.82f, 0.84f), TextAlignmentOptions.Center);
            SetLayoutElement(emptyText.gameObject, flexibleWidth: 1f, preferredHeight: 24f);

            RuneStatsPreviewUI statsUI = stats.AddComponent<RuneStatsPreviewUI>();
            SetObjectReference(statsUI, "rowsContainer", rows);
            SetObjectReference(statsUI, "emptyStateText", emptyText);
            return statsUI;
        }

        private static RuneInventoryFilterUI CreateFilterColumn(Transform parent)
        {
            GameObject column = CreatePanel("RuneSetFilterColumn", parent, LightPanelColor);
            SetLayoutElement(column, preferredWidth: FilterColumnWidth, flexibleHeight: 1f);
            VerticalLayoutGroup layout = column.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;

            TextMeshProUGUI title = CreateText("FilterTitle", column.transform, "Rune Sets", 22, White, TextAlignmentOptions.Center);
            SetLayoutElement(title.gameObject, flexibleWidth: 1f, preferredHeight: 34f);

            ScrollRect scrollRect = CreateScrollRect("RuneSetFilterScroll", column.transform, true, false, out Transform content);
            SetLayoutElement(scrollRect.gameObject, flexibleWidth: 1f, flexibleHeight: 1f);
            VerticalLayoutGroup contentLayout = content.gameObject.AddComponent<VerticalLayoutGroup>();
            contentLayout.padding = new RectOffset(4, 4, 4, 4);
            contentLayout.spacing = 8f;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandHeight = false;
            ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            RuneSetFilterRowUI rowTemplate = CreateFilterRowTemplate(content);

            TextMeshProUGUI emptyText = CreateText("MissingFilterSetupText", column.transform, "Filter setup missing", 16, White, TextAlignmentOptions.Center);
            SetLayoutElement(emptyText.gameObject, flexibleWidth: 1f, preferredHeight: 24f);
            emptyText.gameObject.SetActive(false);

            RuneInventoryFilterUI filterUI = column.AddComponent<RuneInventoryFilterUI>();
            SetObjectReference(filterUI, "rowContainer", content);
            SetObjectReference(filterUI, "filterRowPrefab", rowTemplate);
            SetObjectReference(filterUI, "iconDatabase", AssetDatabase.LoadAssetAtPath<RuneIconDatabase>(RuneIconDatabasePath));
            SetObjectReference(filterUI, "emptyText", emptyText);
            return filterUI;
        }

        private static RuneSetFilterRowUI CreateFilterRowTemplate(Transform parent)
        {
            GameObject row = CreatePanel("RuneSetFilterRowTemplate", parent, new Color(0.48f, 0.55f, 0.6f, 0.9f), typeof(Button));
            SetLayoutElement(row, flexibleWidth: 1f, preferredHeight: 72f);
            Button button = row.GetComponent<Button>();
            button.targetGraphic = row.GetComponent<Image>();

            HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(10, 8, 8, 8);
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;

            Image icon = CreateImage("SetIcon", row.transform, White);
            SetLayoutElement(icon.gameObject, preferredWidth: 42f, preferredHeight: 42f);

            GameObject textStack = CreateChild("TextStack", row.transform, typeof(VerticalLayoutGroup));
            SetLayoutElement(textStack, flexibleWidth: 1f, preferredHeight: 56f);
            VerticalLayoutGroup textLayout = textStack.GetComponent<VerticalLayoutGroup>();
            textLayout.spacing = 2f;
            textLayout.childControlWidth = true;
            textLayout.childControlHeight = true;
            textLayout.childForceExpandHeight = false;

            TextMeshProUGUI nameText = CreateText("Name", textStack.transform, "Fatal", 20, White, TextAlignmentOptions.Left);
            SetLayoutElement(nameText.gameObject, flexibleWidth: 1f, preferredHeight: 24f);
            TextMeshProUGUI bonusText = CreateText("Bonus", textStack.transform, "Set of 4: ATK +35%", 16, AccentBlue, TextAlignmentOptions.Left);
            SetLayoutElement(bonusText.gameObject, flexibleWidth: 1f, preferredHeight: 22f);

            TextMeshProUGUI countText = CreateText("Count", row.transform, "0", 18, White, TextAlignmentOptions.Center);
            SetLayoutElement(countText.gameObject, preferredWidth: 42f, preferredHeight: 34f);

            RuneSetFilterRowUI rowUI = row.AddComponent<RuneSetFilterRowUI>();
            SetObjectReference(rowUI, "button", button);
            SetObjectReference(rowUI, "background", row.GetComponent<Image>());
            SetObjectReference(rowUI, "iconImage", icon);
            SetObjectReference(rowUI, "nameText", nameText);
            SetObjectReference(rowUI, "bonusText", bonusText);
            SetObjectReference(rowUI, "countText", countText);
            row.SetActive(false);
            return rowUI;
        }

        private static void CreateInventoryColumn(
            Transform parent,
            out RuneSlotTabFilterUI slotFilterUI,
            out Transform runeCardsContainer,
            out ScrollRect runeScrollRect,
            out RuneCardUI runeCardTemplate,
            out TextMeshProUGUI inventoryCountText,
            out TextMeshProUGUI emptyInventoryText,
            out Button equipButton,
            out Button unequipButton,
            out Button disassembleButton,
            out Button autoEquipButton,
            out TextMeshProUGUI selectedRuneText)
        {
            GameObject column = CreatePanel("RuneInventoryColumn", parent, new Color(0.93f, 0.9f, 0.84f, 0.96f));
            SetLayoutElement(column, flexibleWidth: 1f, flexibleHeight: 1f);
            VerticalLayoutGroup layout = column.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;

            GameObject headerRow = CreateChild("InventoryHeader", column.transform, typeof(HorizontalLayoutGroup));
            SetLayoutElement(headerRow, flexibleWidth: 1f, preferredHeight: 42f);
            HorizontalLayoutGroup headerLayout = headerRow.GetComponent<HorizontalLayoutGroup>();
            headerLayout.spacing = 10f;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;

            TextMeshProUGUI title = CreateText("InventoryTitle", headerRow.transform, "Rune Storage", 24, new Color(0.12f, 0.16f, 0.2f), TextAlignmentOptions.Left);
            title.fontStyle = FontStyles.Bold;
            SetLayoutElement(title.gameObject, flexibleWidth: 1f, preferredHeight: 38f);

            inventoryCountText = CreateText("RuneStorageCount", headerRow.transform, "0/0", 22, new Color(0.2f, 0.32f, 0.4f), TextAlignmentOptions.Right);
            SetLayoutElement(inventoryCountText.gameObject, preferredWidth: 110f, preferredHeight: 38f);

            slotFilterUI = CreateSlotTabs(column.transform);

            runeScrollRect = CreateScrollRect("RuneGridScroll", column.transform, true, false, out runeCardsContainer);
            SetLayoutElement(runeScrollRect.gameObject, flexibleWidth: 1f, flexibleHeight: 1f);
            GridLayoutGroup grid = runeCardsContainer.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(RuneCardSize, RuneCardSize);
            grid.spacing = new Vector2(8f, 8f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = RuneGridColumns;
            grid.childAlignment = TextAnchor.UpperLeft;
            ContentSizeFitter contentSizeFitter = runeCardsContainer.gameObject.AddComponent<ContentSizeFitter>();
            contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            runeCardTemplate = CreateRuneCardTemplate(runeCardsContainer);

            emptyInventoryText = CreateText("EmptyInventoryText", runeScrollRect.viewport, "No runes in inventory", 22, new Color(0.24f, 0.3f, 0.34f), TextAlignmentOptions.Center);
            Stretch(emptyInventoryText.GetComponent<RectTransform>());
            emptyInventoryText.gameObject.SetActive(false);

            GameObject footer = CreateChild("RuneInventoryFooter", column.transform, typeof(HorizontalLayoutGroup));
            SetLayoutElement(footer, flexibleWidth: 1f, preferredHeight: 58f);
            HorizontalLayoutGroup footerLayout = footer.GetComponent<HorizontalLayoutGroup>();
            footerLayout.spacing = 8f;
            footerLayout.childControlWidth = true;
            footerLayout.childControlHeight = true;

            selectedRuneText = CreateText("SelectedRuneText", footer.transform, "Select a rune", 18, new Color(0.12f, 0.16f, 0.2f), TextAlignmentOptions.Left);
            SetLayoutElement(selectedRuneText.gameObject, flexibleWidth: 1f, preferredHeight: 48f);

            equipButton = CreateTextButton("EquipButton", footer.transform, "Equip", new Color(0.18f, 0.38f, 0.52f), White);
            unequipButton = CreateTextButton("UnequipButton", footer.transform, "Unequip", new Color(0.62f, 0.22f, 0.24f), White);
            disassembleButton = CreateTextButton("DisassembleButton", footer.transform, "Disassemble", new Color(0.22f, 0.32f, 0.4f), White);
            autoEquipButton = CreateTextButton("AutoEquipButton", footer.transform, "Auto Equip", new Color(0.22f, 0.32f, 0.4f), White);
            disassembleButton.interactable = false;
            autoEquipButton.interactable = false;
        }

        private static RuneSlotTabFilterUI CreateSlotTabs(Transform parent)
        {
            GameObject tabs = CreateChild("RuneSlotTabs", parent, typeof(HorizontalLayoutGroup));
            SetLayoutElement(tabs, flexibleWidth: 1f, preferredHeight: 46f);
            HorizontalLayoutGroup layout = tabs.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;

            Button allButton = CreateTextButton("AllSlotButton", tabs.transform, "All", new Color(0.58f, 0.8f, 0.96f), new Color(0.12f, 0.16f, 0.2f), 90f, 40f);
            Button[] slotButtons = new Button[GameConstants.Runes.TotalRuneSlots];
            for (int i = 0; i < slotButtons.Length; i++)
            {
                slotButtons[i] = CreateTextButton($"Slot{i + 1}Button", tabs.transform, (i + 1).ToString(), new Color(0.82f, 0.84f, 0.82f), new Color(0.12f, 0.16f, 0.2f), 74f, 40f);
            }

            RuneSlotTabFilterUI filterUI = tabs.AddComponent<RuneSlotTabFilterUI>();
            SetObjectReference(filterUI, "allButton", allButton);
            SetObjectReferenceArray(filterUI, "slotButtons", slotButtons);
            return filterUI;
        }

        private static RuneCardUI CreateRuneCardTemplate(Transform parent)
        {
            GameObject card = CreatePanel("RuneCardTemplate", parent, BluePanelColor, typeof(Button));
            Button button = card.GetComponent<Button>();
            button.targetGraphic = card.GetComponent<Image>();

            Image rarityBackground = CreateImage("RarityBackground", card.transform, White);
            Anchor(
                rarityBackground.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 2f),
                new Vector2(RuneCardRarityBackgroundSize, RuneCardRarityBackgroundSize));
            rarityBackground.preserveAspect = true;
            rarityBackground.gameObject.SetActive(true);
            rarityBackground.enabled = false;

            TextMeshProUGUI rarityText = CreateText("RarityText", card.transform, "***", 16, Gold, TextAlignmentOptions.Left);
            Anchor(rarityText.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(6f, -10f), new Vector2(-6f, 24f));

            Image runeIcon = CreateImage("RuneIcon", card.transform, White);
            Anchor(runeIcon.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(58f, 58f));
            runeIcon.raycastTarget = false;

            TextMeshProUGUI slotText = CreateText("SlotText", card.transform, "1", 20, AccentBlue, TextAlignmentOptions.Center);
            Anchor(slotText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(18f, 18f), new Vector2(34f, 30f));

            TextMeshProUGUI levelText = CreateText("LevelText", card.transform, "+0", 18, White, TextAlignmentOptions.Right);
            Anchor(levelText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(6f, 16f), new Vector2(-6f, 28f));

            TextMeshProUGUI setText = CreateText("SetText", card.transform, "Fatal", 14, White, TextAlignmentOptions.Center);
            Anchor(setText.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(4f, -32f), new Vector2(-4f, 20f));

            TextMeshProUGUI mainStatText = CreateText("MainStatText", card.transform, "ATK +0", 12, White, TextAlignmentOptions.Center);
            Anchor(mainStatText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(4f, 2f), new Vector2(-4f, 18f));

            TextMeshProUGUI subStatsText = CreateText("SubStatsText", card.transform, "", 10, White, TextAlignmentOptions.Left);
            subStatsText.gameObject.SetActive(false);

            TextMeshProUGUI equippedText = CreateText("EquippedText", card.transform, "Equipped", 16, AccentBlue, TextAlignmentOptions.Center);
            Anchor(equippedText.GetComponent<RectTransform>(), new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(4f, 14f), new Vector2(-4f, 26f));
            equippedText.gameObject.SetActive(false);

            TextMeshProUGUI ownerText = CreateText("OwnerText", card.transform, "", 10, AccentBlue, TextAlignmentOptions.Left);
            Anchor(ownerText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(4f, 34f), new Vector2(-4f, 16f));
            ownerText.gameObject.SetActive(false);

            Image selectionFrame = CreateSelectionFrame(card.transform);

            RuneCardUI cardUI = card.AddComponent<RuneCardUI>();
            SetObjectReference(cardUI, "button", button);
            SetObjectReference(cardUI, "background", card.GetComponent<Image>());
            SetObjectReference(cardUI, "rarityBackground", rarityBackground);
            SetObjectReference(cardUI, "selectionFrame", selectionFrame);
            SetObjectReference(cardUI, "runeIcon", runeIcon);
            SetObjectReference(cardUI, "setText", setText);
            SetObjectReference(cardUI, "slotText", slotText);
            SetObjectReference(cardUI, "mainStatText", mainStatText);
            SetObjectReference(cardUI, "subStatsText", subStatsText);
            SetObjectReference(cardUI, "levelText", levelText);
            SetObjectReference(cardUI, "rarityText", rarityText);
            SetObjectReference(cardUI, "equippedText", equippedText);
            SetObjectReference(cardUI, "ownerText", ownerText);
            SetObjectReference(cardUI, "rarityDatabase", AssetDatabase.LoadAssetAtPath<RuneRarityDatabase>(RuneRarityDatabasePath));
            card.SetActive(false);
            return cardUI;
        }

        private static RuneMonsterStripUI CreateMonsterStrip(Transform parent)
        {
            GameObject strip = CreatePanel("RuneMonsterStrip", parent, PanelColor);
            SetLayoutElement(strip, flexibleWidth: 1f, preferredHeight: BottomStripHeight);
            HorizontalLayoutGroup layout = strip.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(10, 10, 10, 10);
            layout.spacing = 10f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;

            TextMeshProUGUI title = CreateText("MonsterStripTitle", strip.transform, "Monsters", 20, Gold, TextAlignmentOptions.Center);
            SetLayoutElement(title.gameObject, preferredWidth: 110f, preferredHeight: 104f);

            ScrollRect scrollRect = CreateScrollRect("MonsterStripScroll", strip.transform, false, true, out Transform content);
            SetLayoutElement(scrollRect.gameObject, flexibleWidth: 1f, preferredHeight: 104f);
            HorizontalLayoutGroup contentLayout = content.gameObject.AddComponent<HorizontalLayoutGroup>();
            contentLayout.padding = new RectOffset(4, 4, 4, 4);
            contentLayout.spacing = 8f;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = false;
            ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            RuneMonsterStripItemUI itemTemplate = CreateMonsterStripItemTemplate(content);
            TextMeshProUGUI emptyText = CreateText("EmptyMonsterStripText", scrollRect.viewport, "No monsters in inventory", 18, White, TextAlignmentOptions.Center);
            Stretch(emptyText.GetComponent<RectTransform>());
            emptyText.gameObject.SetActive(false);

            RuneMonsterStripUI stripUI = strip.AddComponent<RuneMonsterStripUI>();
            SetObjectReference(stripUI, "itemContainer", content);
            SetObjectReference(stripUI, "scrollRect", scrollRect);
            SetObjectReference(stripUI, "itemPrefab", itemTemplate);
            SetObjectReference(stripUI, "emptyText", emptyText);
            return stripUI;
        }

        private static RuneMonsterStripItemUI CreateMonsterStripItemTemplate(Transform parent)
        {
            GameObject item = CreatePanel("MonsterStripItemTemplate", parent, BluePanelColor, typeof(Button));
            SetLayoutElement(item, preferredWidth: 96f, preferredHeight: 96f);
            Button button = item.GetComponent<Button>();
            button.targetGraphic = item.GetComponent<Image>();

            GameObject selectedRoot = CreatePanel("SelectedFrame", item.transform, AccentBlue);
            Stretch(selectedRoot.GetComponent<RectTransform>(), -3f, -3f, -3f, -3f);
            selectedRoot.SetActive(false);

            Image portrait = CreateImage("Portrait", item.transform, White);
            Stretch(portrait.GetComponent<RectTransform>(), 8f, 8f, 8f, 8f);
            portrait.raycastTarget = false;

            Image elementIcon = CreateImage("ElementIcon", item.transform, White);
            Anchor(elementIcon.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -18f), new Vector2(24f, 24f));

            TextMeshProUGUI levelText = CreateText("LevelText", item.transform, "1", 16, White, TextAlignmentOptions.Right);
            Anchor(levelText.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(4f, 16f), new Vector2(-4f, 24f));

            Transform stars = CreateHorizontalContainer("Stars", item.transform, 1f);
            Anchor(stars.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(4f, -10f), new Vector2(-4f, 18f));

            RuneMonsterStripItemUI itemUI = item.AddComponent<RuneMonsterStripItemUI>();
            SetObjectReference(itemUI, "button", button);
            SetObjectReference(itemUI, "background", item.GetComponent<Image>());
            SetObjectReference(itemUI, "portraitImage", portrait);
            SetObjectReference(itemUI, "elementIconImage", elementIcon);
            SetObjectReference(itemUI, "levelText", levelText);
            SetObjectReference(itemUI, "starsContainer", stars);
            SetObjectReference(itemUI, "starPrefab", AssetDatabase.LoadAssetAtPath<GameObject>(StarPrefabPath));
            SetObjectReference(itemUI, "selectedRoot", selectedRoot);
            item.SetActive(false);
            return itemUI;
        }

        private static void WireMonsterInventory(GameObject prefabRoot, RuneInventoryPanelUI runePanel)
        {
            if (runePanel == null)
            {
                return;
            }

            MonsterInventoryUI monsterInventoryUI = prefabRoot.GetComponentInChildren<MonsterInventoryUI>(true);
            if (monsterInventoryUI == null)
            {
                Debug.LogWarning("[RunePanelReworkPrefabBuilder] MonsterInventoryUI was not found in UI Folder.prefab.");
                return;
            }

            SetObjectReference(monsterInventoryUI, "runeInventoryPanel", runePanel);
        }

        private static Transform CreateVerticalContainer(string name, Transform parent, float spacing)
        {
            GameObject container = CreateChild(name, parent, typeof(VerticalLayoutGroup));
            VerticalLayoutGroup layout = container.GetComponent<VerticalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = false;
            return container.transform;
        }

        private static Transform CreateHorizontalContainer(string name, Transform parent, float spacing)
        {
            GameObject container = CreateChild(name, parent, typeof(HorizontalLayoutGroup));
            HorizontalLayoutGroup layout = container.GetComponent<HorizontalLayoutGroup>();
            layout.spacing = spacing;
            layout.childControlWidth = false;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            return container.transform;
        }

        private static ScrollRect CreateScrollRect(string name, Transform parent, bool vertical, bool horizontal, out Transform content)
        {
            GameObject scrollObject = CreatePanel(name, parent, new Color(0f, 0f, 0f, 0.08f), typeof(ScrollRect));
            ScrollRect scrollRect = scrollObject.GetComponent<ScrollRect>();
            scrollRect.vertical = vertical;
            scrollRect.horizontal = horizontal;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;

            GameObject viewportObject = CreateChild("Viewport", scrollObject.transform, typeof(Image), typeof(Mask));
            Stretch(viewportObject.GetComponent<RectTransform>());
            Image viewportImage = viewportObject.GetComponent<Image>();
            viewportImage.color = new Color(1f, 1f, 1f, 0.03f);
            viewportImage.raycastTarget = true;
            viewportObject.GetComponent<Mask>().showMaskGraphic = false;

            GameObject contentObject = CreateChild("Content", viewportObject.transform);
            RectTransform contentRect = contentObject.GetComponent<RectTransform>();
            if (vertical)
            {
                contentRect.anchorMin = new Vector2(0f, 1f);
                contentRect.anchorMax = new Vector2(1f, 1f);
                contentRect.pivot = new Vector2(0.5f, 1f);
                contentRect.anchoredPosition = Vector2.zero;
                contentRect.sizeDelta = Vector2.zero;
            }
            else
            {
                contentRect.anchorMin = new Vector2(0f, 0f);
                contentRect.anchorMax = new Vector2(0f, 1f);
                contentRect.pivot = new Vector2(0f, 0.5f);
                contentRect.anchoredPosition = Vector2.zero;
                contentRect.sizeDelta = Vector2.zero;
            }

            scrollRect.viewport = viewportObject.GetComponent<RectTransform>();
            scrollRect.content = contentRect;
            content = contentObject.transform;
            return scrollRect;
        }

        private static Slider CreateSlider(string name, Transform parent)
        {
            GameObject sliderObject = CreateChild(name, parent, typeof(Slider));
            Slider slider = sliderObject.GetComponent<Slider>();
            slider.interactable = false;

            GameObject background = CreatePanel("Background", sliderObject.transform, new Color(0.12f, 0.18f, 0.22f, 0.9f));
            Stretch(background.GetComponent<RectTransform>());

            GameObject fillArea = CreateChild("Fill Area", sliderObject.transform);
            Stretch(fillArea.GetComponent<RectTransform>(), 2f, 2f, 2f, 2f);

            Image fill = CreateImage("Fill", fillArea.transform, AccentBlue);
            Stretch(fill.GetComponent<RectTransform>());

            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.targetGraphic = fill;
            return slider;
        }

        private static Button CreateTextButton(string name, Transform parent, string label, Color buttonColor, Color textColor, float width = 128f, float height = 48f)
        {
            GameObject buttonObject = CreatePanel(name, parent, buttonColor, typeof(Button));
            SetLayoutElement(buttonObject, preferredWidth: width, preferredHeight: height);
            Image image = buttonObject.GetComponent<Image>();
            image.sprite = LoadSprite(ButtonSpritePath);
            image.type = Image.Type.Sliced;

            Button button = buttonObject.GetComponent<Button>();
            button.targetGraphic = image;

            TextMeshProUGUI text = CreateText("Label", buttonObject.transform, label, 20, textColor, TextAlignmentOptions.Center);
            text.fontStyle = FontStyles.Bold;
            Stretch(text.GetComponent<RectTransform>(), 4f, 4f, 4f, 4f);
            return button;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color, params System.Type[] extraComponents)
        {
            GameObject panel = CreateChild(name, parent, MergeComponentTypes(typeof(Image), extraComponents));
            Image image = panel.GetComponent<Image>();
            image.sprite = LoadSprite(HeaderSpritePath);
            image.type = Image.Type.Sliced;
            image.color = color;
            image.raycastTarget = true;
            return panel;
        }

        private static Image CreateImage(string name, Transform parent, Color color)
        {
            GameObject imageObject = CreateChild(name, parent, typeof(Image));
            Image image = imageObject.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Image CreateSelectionFrame(Transform parent)
        {
            Image selectionFrame = CreateImage("SelectionFrame", parent, AccentBlue);
            selectionFrame.sprite = LoadSprite(HeaderSpritePath);
            selectionFrame.type = Image.Type.Sliced;
            selectionFrame.fillCenter = false;
            Stretch(selectionFrame.GetComponent<RectTransform>(), -3f, -3f, -3f, -3f);
            selectionFrame.gameObject.SetActive(false);
            return selectionFrame;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string text, int fontSize, Color color, TextAlignmentOptions alignment)
        {
            GameObject textObject = CreateChild(name, parent, typeof(TextMeshProUGUI));
            TextMeshProUGUI textComponent = textObject.GetComponent<TextMeshProUGUI>();
            textComponent.text = text;
            textComponent.fontSize = fontSize;
            textComponent.color = color;
            textComponent.alignment = alignment;
            textComponent.textWrappingMode = TextWrappingModes.NoWrap;
            textComponent.raycastTarget = false;
            return textComponent;
        }

        private static GameObject CreateChild(string name, Transform parent, params System.Type[] components)
        {
            GameObject child = new GameObject(name, MergeComponentTypes(typeof(RectTransform), components));
            child.layer = GetUiLayer();
            child.transform.SetParent(parent, false);
            return child;
        }

        private static System.Type[] MergeComponentTypes(System.Type requiredType, System.Type[] extraTypes)
        {
            int extraLength = extraTypes != null ? extraTypes.Length : 0;
            System.Type[] componentTypes = new System.Type[extraLength + 1];
            componentTypes[0] = requiredType;

            for (int i = 0; i < extraLength; i++)
            {
                componentTypes[i + 1] = extraTypes[i];
            }

            return componentTypes;
        }

        private static Sprite LoadSprite(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void SetLayoutElement(GameObject target, float preferredWidth = -1f, float preferredHeight = -1f, float flexibleWidth = 0f, float flexibleHeight = 0f)
        {
            LayoutElement layoutElement = target.GetComponent<LayoutElement>();
            if (layoutElement == null)
            {
                layoutElement = target.AddComponent<LayoutElement>();
            }

            layoutElement.preferredWidth = preferredWidth;
            layoutElement.preferredHeight = preferredHeight;
            layoutElement.flexibleWidth = flexibleWidth;
            layoutElement.flexibleHeight = flexibleHeight;
        }

        private static void Stretch(RectTransform rectTransform, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = new Vector2(left, bottom);
            rectTransform.offsetMax = new Vector2(-right, -top);
        }

        private static void Anchor(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 sizeDelta)
        {
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = sizeDelta;
        }

        private static void ClearChildren(Transform transform)
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(transform.GetChild(i).gameObject);
            }
        }

        private static Transform FindChildByName(Transform root, string childName)
        {
            if (root.name == childName)
            {
                return root;
            }

            for (int i = 0; i < root.childCount; i++)
            {
                Transform result = FindChildByName(root.GetChild(i), childName);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private static void SetObjectReference(Object target, string propertyName, Object value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"[RunePanelReworkPrefabBuilder] Serialized property '{propertyName}' was not found on {target.name}.");
                return;
            }

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetObjectReferenceArray<T>(Object target, string propertyName, T[] values) where T : Object
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null || !property.isArray)
            {
                Debug.LogWarning($"[RunePanelReworkPrefabBuilder] Serialized array property '{propertyName}' was not found on {target.name}.");
                return;
            }

            property.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static int GetUiLayer()
        {
            int uiLayer = LayerMask.NameToLayer("UI");
            return uiLayer >= 0 ? uiLayer : UiLayerFallback;
        }

        private static void SetLayerRecursive(GameObject gameObject, int layer)
        {
            gameObject.layer = layer;
            for (int i = 0; i < gameObject.transform.childCount; i++)
            {
                SetLayerRecursive(gameObject.transform.GetChild(i).gameObject, layer);
            }
        }
    }
}
