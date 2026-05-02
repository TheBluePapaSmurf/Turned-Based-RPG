#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Soulcast.Arena;
using Soulcast.Arena.UI.Data;

namespace Soulcast.Arena.UI.Editor
{
    public static class ArenaCanvasPrefabBuilder
    {
        private const string PrefabFolder = "Assets/00 Soulcast/Prefabs/UI/Arena";
        private const string ArenaScenePath = "Assets/00 Soulcast/Scenes/ArenaScene.unity";
        private const string CanvasPrefabPath = PrefabFolder + "/ArenaCanvas.prefab";
        private const string RivalCardPrefabPath = PrefabFolder + "/ArenaRivalTeamCard.prefab";
        private const string MonsterCardPrefabPath = PrefabFolder + "/ArenaMonsterSelectionCard.prefab";

        private static readonly Color Primary = HexColor("120B2E");
        private static readonly Color Card = HexColor("1E1343");
        private static readonly Color Secondary = HexColor("8A4FFF");
        private static readonly Color Accent = HexColor("FFD700");
        private static readonly Color Text = HexColor("E0E0FB");
        private static readonly Color TextMuted = new Color(0.878f, 0.878f, 0.984f, 0.7f);

        [MenuItem("Soul Casters/Arena UI/Rebuild Arena Canvas Prefab + Scene")]
        public static void RebuildArenaCanvasPrefabAndScene()
        {
            BuildPrefabAssets();
            PlaceArenaCanvasInArenaScene();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[ArenaCanvasPrefabBuilder] ArenaCanvas prefab and ArenaScene UI have been rebuilt.");
        }

        public static void BuildFromCommandLine()
        {
            RebuildArenaCanvasPrefabAndScene();
        }

        private static void BuildPrefabAssets()
        {
            EnsureFolder("Assets/00 Soulcast/Prefabs/UI");
            EnsureFolder(PrefabFolder);

            ArenaRivalTeamCardView rivalCardPrefab = CreateRivalCardPrefab();
            ArenaMonsterSelectionCardView monsterCardPrefab = CreateMonsterCardPrefab();
            CreateCanvasPrefab(rivalCardPrefab, monsterCardPrefab);
        }

        private static ArenaRivalTeamCardView CreateRivalCardPrefab()
        {
            GameObject root = CreateUiObject("ArenaRivalTeamCard", null);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(660f, 240f);
            AddLayoutElement(root, -1, 240f, 1f, 0f);

            Image background = root.AddComponent<Image>();
            background.color = Card;

            VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(18, 18, 16, 16);
            layout.spacing = 12f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            ArenaRivalTeamCardView cardView = root.AddComponent<ArenaRivalTeamCardView>();

            GameObject header = CreateUiObject("Header", root.transform);
            AddLayoutElement(header, -1, 62, 0, 0);
            HorizontalLayoutGroup headerLayout = header.AddComponent<HorizontalLayoutGroup>();
            headerLayout.spacing = 12f;
            headerLayout.childControlWidth = true;
            headerLayout.childControlHeight = true;
            headerLayout.childForceExpandWidth = false;
            headerLayout.childForceExpandHeight = true;

            GameObject textStack = CreateUiObject("TextStack", header.transform);
            AddLayoutElement(textStack, 0, -1, 1, 0);
            VerticalLayoutGroup textStackLayout = textStack.AddComponent<VerticalLayoutGroup>();
            textStackLayout.spacing = 2f;
            textStackLayout.childControlWidth = true;
            textStackLayout.childControlHeight = true;
            textStackLayout.childForceExpandWidth = true;
            textStackLayout.childForceExpandHeight = false;

            TextMeshProUGUI teamNameText = CreateText("TeamNameText", textStack.transform, "Bronze Wardens", 26, Text, TextAlignmentOptions.MidlineLeft);
            AddLayoutElement(teamNameText.gameObject, -1, 28, 0, 0);
            TextMeshProUGUI rankTierText = CreateText("RankTierText", textStack.transform, "Bronze I", 18, Accent, TextAlignmentOptions.MidlineLeft);
            AddLayoutElement(rankTierText.gameObject, -1, 22, 0, 0);
            TextMeshProUGUI teamPowerText = CreateText("TeamPowerText", textStack.transform, "Power 4200", 17, TextMuted, TextAlignmentOptions.MidlineLeft);
            AddLayoutElement(teamPowerText.gameObject, -1, 20, 0, 0);

            GameObject bossBadge = CreatePanel("BossBadge", header.transform, Accent);
            AddLayoutElement(bossBadge, 82, 32, 0, 0);
            TextMeshProUGUI bossText = CreateText("BossText", bossBadge.transform, "BOSS", 16, Color.black, TextAlignmentOptions.Center);
            Stretch(bossText.rectTransform);
            bossBadge.SetActive(false);

            Button battleButton = CreateButton("BattleButton", header.transform, "Battle", Accent, Color.black, out TextMeshProUGUI battleButtonText);
            AddLayoutElement(battleButton.gameObject, 132, 48, 0, 0);

            GameObject previewRow = CreateUiObject("MonsterPreviewRow", root.transform);
            AddLayoutElement(previewRow, -1, 124, 0, 0);
            HorizontalLayoutGroup previewLayout = previewRow.AddComponent<HorizontalLayoutGroup>();
            previewLayout.spacing = 10f;
            previewLayout.childControlWidth = true;
            previewLayout.childControlHeight = true;
            previewLayout.childForceExpandWidth = true;
            previewLayout.childForceExpandHeight = true;

            List<GameObject> slotRoots = new List<GameObject>();
            List<Image> slotBackgrounds = new List<Image>();
            List<Image> slotPortraits = new List<Image>();
            List<Image> slotElementIcons = new List<Image>();
            List<TextMeshProUGUI> slotLevels = new List<TextMeshProUGUI>();
            List<Transform> slotStarContainers = new List<Transform>();
            List<GameObject> slotStarPrefabs = new List<GameObject>();

            for (int i = 0; i < 4; i++)
            {
                GameObject slot = CreatePanel($"MonsterSlot_{i + 1}", previewRow.transform, Primary);
                AddLayoutElement(slot, 0, -1, 1, 0);
                VerticalLayoutGroup slotLayout = slot.AddComponent<VerticalLayoutGroup>();
                slotLayout.padding = new RectOffset(8, 8, 8, 8);
                slotLayout.spacing = 4f;
                slotLayout.childControlWidth = true;
                slotLayout.childControlHeight = true;
                slotLayout.childForceExpandWidth = true;
                slotLayout.childForceExpandHeight = false;

                GameObject portrait = CreatePanel("Portrait", slot.transform, new Color(1f, 1f, 1f, 0.08f));
                AddLayoutElement(portrait, -1, 48, 0, 0);
                Image portraitImage = portrait.GetComponent<Image>();

                GameObject elementIcon = CreateUiObject("ElementIcon", portrait.transform);
                Image elementIconImage = elementIcon.AddComponent<Image>();
                elementIconImage.color = Color.white;
                elementIconImage.raycastTarget = false;
                elementIconImage.enabled = false;
                SetAnchor(elementIcon.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(6f, -6f), Vector2.zero, new Vector2(0f, 1f), new Vector2(24f, 24f));

                TextMeshProUGUI levelText = CreateText("LevelText", slot.transform, "Lv.20", 15, Text, TextAlignmentOptions.Center);
                AddLayoutElement(levelText.gameObject, -1, 22, 0, 0);

                GameObject starContainer = CreateUiObject("StarContainer", slot.transform);
                AddLayoutElement(starContainer, -1, 18, 0, 0);
                HorizontalLayoutGroup starLayout = starContainer.AddComponent<HorizontalLayoutGroup>();
                starLayout.spacing = 2f;
                starLayout.childAlignment = TextAnchor.MiddleCenter;
                starLayout.childControlWidth = true;
                starLayout.childControlHeight = true;
                starLayout.childForceExpandWidth = false;
                starLayout.childForceExpandHeight = false;

                TextMeshProUGUI starPrefab = CreateText("StarPrefab", starContainer.transform, "\u2605", 15, Accent, TextAlignmentOptions.Center);
                AddLayoutElement(starPrefab.gameObject, 14, 18, 0, 0);
                starPrefab.gameObject.SetActive(false);

                for (int previewStarIndex = 0; previewStarIndex < 3; previewStarIndex++)
                {
                    TextMeshProUGUI previewStar = CreateText($"StarPreview_{previewStarIndex + 1}", starContainer.transform, "\u2605", 15, Accent, TextAlignmentOptions.Center);
                    AddLayoutElement(previewStar.gameObject, 14, 18, 0, 0);
                }

                slotRoots.Add(slot);
                slotBackgrounds.Add(slot.GetComponent<Image>());
                slotPortraits.Add(portraitImage);
                slotElementIcons.Add(elementIconImage);
                slotLevels.Add(levelText);
                slotStarContainers.Add(starContainer.transform);
                slotStarPrefabs.Add(starPrefab.gameObject);
            }

            SetObject(cardView, "backgroundImage", background);
            SetObject(cardView, "teamNameText", teamNameText);
            SetObject(cardView, "rankTierText", rankTierText);
            SetObject(cardView, "teamPowerText", teamPowerText);
            SetObject(cardView, "bossBadgeObject", bossBadge);
            SetObject(cardView, "battleButton", battleButton);
            SetObject(cardView, "battleButtonText", battleButtonText);
            SetRivalPreviewSlots(cardView, slotRoots, slotBackgrounds, slotPortraits, slotElementIcons, slotLevels, slotStarContainers, slotStarPrefabs);

            ArenaRivalTeamCardView prefab = SavePrefab(root, RivalCardPrefabPath).GetComponent<ArenaRivalTeamCardView>();
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static ArenaMonsterSelectionCardView CreateMonsterCardPrefab()
        {
            GameObject root = CreatePanel("ArenaMonsterSelectionCard", null, Card);
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(210f, 270f);

            Button button = root.AddComponent<Button>();
            ConfigureButton(button);

            VerticalLayoutGroup layout = root.AddComponent<VerticalLayoutGroup>();
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.spacing = 8f;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;

            ArenaMonsterSelectionCardView cardView = root.AddComponent<ArenaMonsterSelectionCardView>();
            Image background = root.GetComponent<Image>();

            GameObject selectedIndicator = CreatePanel("SelectedIndicator", root.transform, Accent);
            RectTransform indicatorRect = selectedIndicator.GetComponent<RectTransform>();
            indicatorRect.anchorMin = new Vector2(1f, 1f);
            indicatorRect.anchorMax = new Vector2(1f, 1f);
            indicatorRect.pivot = new Vector2(1f, 1f);
            indicatorRect.anchoredPosition = new Vector2(-8f, -8f);
            indicatorRect.sizeDelta = new Vector2(28f, 28f);
            selectedIndicator.SetActive(false);
            TextMeshProUGUI checkText = CreateText("Check", selectedIndicator.transform, "✓", 18, Color.black, TextAlignmentOptions.Center);
            Stretch(checkText.rectTransform);

            GameObject portrait = CreatePanel("Portrait", root.transform, new Color(1f, 1f, 1f, 0.08f));
            AddLayoutElement(portrait, -1, 112, 0, 0);
            Image portraitImage = portrait.GetComponent<Image>();

            TextMeshProUGUI nameText = CreateText("NameText", root.transform, "Monster", 18, Text, TextAlignmentOptions.Center);
            AddLayoutElement(nameText.gameObject, -1, 28, 0, 0);
            TextMeshProUGUI elementText = CreateText("ElementText", root.transform, "Fire", 15, TextMuted, TextAlignmentOptions.Center);
            AddLayoutElement(elementText.gameObject, -1, 22, 0, 0);
            TextMeshProUGUI rarityText = CreateText("RarityText", root.transform, "4 Stars", 15, Accent, TextAlignmentOptions.Center);
            AddLayoutElement(rarityText.gameObject, -1, 22, 0, 0);
            TextMeshProUGUI levelText = CreateText("LevelText", root.transform, "Lv.30", 15, Text, TextAlignmentOptions.Center);
            AddLayoutElement(levelText.gameObject, -1, 22, 0, 0);

            SetObject(cardView, "button", button);
            SetObject(cardView, "backgroundImage", background);
            SetObject(cardView, "portraitImage", portraitImage);
            SetObject(cardView, "nameText", nameText);
            SetObject(cardView, "elementText", elementText);
            SetObject(cardView, "rarityText", rarityText);
            SetObject(cardView, "levelText", levelText);
            SetObject(cardView, "selectedIndicator", selectedIndicator);

            ArenaMonsterSelectionCardView prefab = SavePrefab(root, MonsterCardPrefabPath).GetComponent<ArenaMonsterSelectionCardView>();
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static void CreateCanvasPrefab(ArenaRivalTeamCardView rivalCardPrefab, ArenaMonsterSelectionCardView monsterCardPrefab)
        {
            GameObject canvasRoot = CreateUiObject("ArenaCanvas", null);
            Canvas canvas = canvasRoot.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 25;

            CanvasScaler scaler = canvasRoot.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasRoot.AddComponent<GraphicRaycaster>();
            ArenaBattleLauncher battleLauncher = canvasRoot.AddComponent<ArenaBattleLauncher>();
            ArenaMenuView menuView = canvasRoot.AddComponent<ArenaMenuView>();

            GameObject background = CreatePanel("ArenaBackground", canvasRoot.transform, Primary);
            Stretch(background.GetComponent<RectTransform>());
            Image backgroundImage = background.GetComponent<Image>();

            GameObject header = CreateUiObject("Header", background.transform);
            RectTransform headerRect = header.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.offsetMin = new Vector2(32f, -180f);
            headerRect.offsetMax = new Vector2(-32f, -24f);

            TextMeshProUGUI titleText = CreateText("TitleText", header.transform, "Arena", 50, Accent, TextAlignmentOptions.Left);
            SetAnchor(titleText.rectTransform, new Vector2(0f, 0.42f), new Vector2(0.65f, 1f), new Vector2(0f, 0f), new Vector2(0f, 0f));
            TextMeshProUGUI subtitleText = CreateText("SubtitleText", header.transform, "Soul Casters PvP", 24, TextMuted, TextAlignmentOptions.Left);
            SetAnchor(subtitleText.rectTransform, new Vector2(0f, 0f), new Vector2(0.65f, 0.42f), new Vector2(0f, 0f), new Vector2(0f, 0f));

            Button closeButton = CreateButton("CloseButton", header.transform, "X", Card, Text, out _);
            SetAnchor(closeButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-74f, -74f), new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(58f, 58f));

            GameObject tabBar = CreatePanel("TabBar", background.transform, Card);
            RectTransform tabBarRect = tabBar.GetComponent<RectTransform>();
            tabBarRect.anchorMin = new Vector2(0f, 1f);
            tabBarRect.anchorMax = new Vector2(1f, 1f);
            tabBarRect.pivot = new Vector2(0.5f, 1f);
            tabBarRect.offsetMin = new Vector2(28f, -266f);
            tabBarRect.offsetMax = new Vector2(-28f, -188f);
            HorizontalLayoutGroup tabLayout = tabBar.AddComponent<HorizontalLayoutGroup>();
            tabLayout.padding = new RectOffset(8, 8, 8, 8);
            tabLayout.spacing = 8f;
            tabLayout.childControlWidth = true;
            tabLayout.childControlHeight = true;
            tabLayout.childForceExpandWidth = true;
            tabLayout.childForceExpandHeight = true;

            ArenaTabButton matchupsButton = CreateTabButton("MatchupsTabButton", tabBar.transform, "Match-ups");
            ArenaTabButton rivalsButton = CreateTabButton("RivalsTabButton", tabBar.transform, "Rivals");
            ArenaTabButton historyButton = CreateTabButton("HistoryTabButton", tabBar.transform, "History");
            ArenaTabButton rewardsButton = CreateTabButton("WeeklyRewardsTabButton", tabBar.transform, "Rewards");

            GameObject contentRoot = CreateUiObject("ContentRoot", background.transform);
            SetAnchor(contentRoot.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(28f, 32f), new Vector2(-28f, -288f));

            GameObject matchupsPanel = CreatePlaceholderPanel("MatchupsPanel", contentRoot.transform, "Online match-ups coming soon.", out ArenaMatchupsView matchupsView, true);
            GameObject rivalsPanel = CreateRivalsPanel("RivalsPanel", contentRoot.transform, rivalCardPrefab, out ArenaRivalsView rivalsView);
            GameObject historyPanel = CreatePlaceholderPanel("HistoryPanel", contentRoot.transform, "Battle history coming soon.", out ArenaHistoryView historyView);
            GameObject rewardsPanel = CreateWeeklyRewardsPanel("WeeklyRewardsPanel", contentRoot.transform, out ArenaWeeklyRewardsView rewardsView);

            GameObject teamSelectionOverlay = CreateTeamSelectionOverlay(background.transform, monsterCardPrefab, battleLauncher, out ArenaTeamSelectionView teamSelectionView);

            SetObject(menuView, "menuRootObject", canvasRoot);
            SetObject(menuView, "closeButton", closeButton);
            SetObject(menuView, "backgroundPanel", backgroundImage);
            SetObject(menuView, "teamSelectionView", teamSelectionView);
            SetEnum(menuView, "defaultTab", (int)ArenaMenuTabType.Rivals);
            SetTabs(menuView, new[]
            {
                (ArenaMenuTabType.Matchups, "Match-ups", matchupsButton, matchupsPanel),
                (ArenaMenuTabType.Rivals, "Rivals", rivalsButton, rivalsPanel),
                (ArenaMenuTabType.History, "History", historyButton, historyPanel),
                (ArenaMenuTabType.WeeklyRewards, "Weekly Rewards", rewardsButton, rewardsPanel)
            });

            SetObject(rivalsView, "teamSelectionView", teamSelectionView);
            SetObject(rivalsView, "cardPrefab", rivalCardPrefab);

            matchupsPanel.SetActive(false);
            rivalsPanel.SetActive(true);
            historyPanel.SetActive(false);
            rewardsPanel.SetActive(false);
            teamSelectionOverlay.SetActive(false);

            SavePrefab(canvasRoot, CanvasPrefabPath);
            UnityEngine.Object.DestroyImmediate(canvasRoot);
        }

        private static GameObject CreateRivalsPanel(string name, Transform parent, ArenaRivalTeamCardView rivalCardPrefab, out ArenaRivalsView rivalsView)
        {
            GameObject panel = CreatePanel(name, parent, Primary);
            Stretch(panel.GetComponent<RectTransform>());
            rivalsView = panel.AddComponent<ArenaRivalsView>();
            Image panelImage = panel.GetComponent<Image>();

            TextMeshProUGUI emptyText = CreateText("EmptyStateText", panel.transform, "No rivals available.", 24, TextMuted, TextAlignmentOptions.Center);
            Stretch(emptyText.rectTransform);
            emptyText.gameObject.SetActive(false);

            GameObject scrollRoot = CreateUiObject("RivalsScrollRect", panel.transform);
            SetAnchor(scrollRoot.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);
            ScrollRect scrollRect = scrollRoot.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;

            GameObject viewport = CreatePanel("Viewport", scrollRoot.transform, new Color(0f, 0f, 0f, 0f));
            Stretch(viewport.GetComponent<RectTransform>());
            viewport.AddComponent<RectMask2D>();

            GameObject content = CreateUiObject("Content", viewport.transform);
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.offsetMin = new Vector2(0f, 0f);
            contentRect.offsetMax = new Vector2(0f, 0f);

            VerticalLayoutGroup contentLayout = content.AddComponent<VerticalLayoutGroup>();
            contentLayout.padding = new RectOffset(2, 2, 2, 24);
            contentLayout.spacing = 16f;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;

            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewport.GetComponent<RectTransform>();
            scrollRect.content = contentRect;

            SetObject(rivalsView, "backgroundPanel", panelImage);
            SetObject(rivalsView, "cardsContainer", content.transform);
            SetObject(rivalsView, "cardPrefab", rivalCardPrefab);
            SetObject(rivalsView, "emptyStateText", emptyText);
            SetBool(rivalsView, "useMockData", true);

            return panel;
        }

        private static GameObject CreatePlaceholderPanel(string name, Transform parent, string message, out ArenaMatchupsView view, bool matchups)
        {
            GameObject panel = CreatePanel(name, parent, Primary);
            Stretch(panel.GetComponent<RectTransform>());
            view = panel.AddComponent<ArenaMatchupsView>();

            GameObject card = CreatePanel("MessageCard", panel.transform, Card);
            SetAnchor(card.GetComponent<RectTransform>(), new Vector2(0.08f, 0.36f), new Vector2(0.92f, 0.64f), Vector2.zero, Vector2.zero);
            TextMeshProUGUI text = CreateText("PlaceholderText", card.transform, message, 28, Text, TextAlignmentOptions.Center);
            Stretch(text.rectTransform, 24f, 24f, 24f, 24f);

            SetObject(view, "backgroundPanel", panel.GetComponent<Image>());
            SetObject(view, "placeholderText", text);
            return panel;
        }

        private static GameObject CreatePlaceholderPanel(string name, Transform parent, string message, out ArenaHistoryView view)
        {
            GameObject panel = CreatePanel(name, parent, Primary);
            Stretch(panel.GetComponent<RectTransform>());
            view = panel.AddComponent<ArenaHistoryView>();

            GameObject card = CreatePanel("MessageCard", panel.transform, Card);
            SetAnchor(card.GetComponent<RectTransform>(), new Vector2(0.08f, 0.36f), new Vector2(0.92f, 0.64f), Vector2.zero, Vector2.zero);
            TextMeshProUGUI text = CreateText("PlaceholderText", card.transform, message, 28, Text, TextAlignmentOptions.Center);
            Stretch(text.rectTransform, 24f, 24f, 24f, 24f);

            SetObject(view, "backgroundPanel", panel.GetComponent<Image>());
            SetObject(view, "placeholderText", text);
            return panel;
        }

        private static GameObject CreateWeeklyRewardsPanel(string name, Transform parent, out ArenaWeeklyRewardsView rewardsView)
        {
            GameObject panel = CreatePanel(name, parent, Primary);
            Stretch(panel.GetComponent<RectTransform>());
            rewardsView = panel.AddComponent<ArenaWeeklyRewardsView>();

            TextMeshProUGUI currentRank = CreateText("CurrentRankText", panel.transform, "Bronze I", 42, Accent, TextAlignmentOptions.Left);
            SetAnchor(currentRank.rectTransform, new Vector2(0f, 0.84f), new Vector2(1f, 1f), new Vector2(24f, 0f), new Vector2(-24f, 0f));

            TextMeshProUGUI arenaPoints = CreateText("ArenaPointsText", panel.transform, "1000 Arena Points", 24, Text, TextAlignmentOptions.Left);
            SetAnchor(arenaPoints.rectTransform, new Vector2(0f, 0.77f), new Vector2(1f, 0.86f), new Vector2(24f, 0f), new Vector2(-24f, 0f));

            TextMeshProUGUI claimStatus = CreateText("ClaimStatusText", panel.transform, "Claim status placeholder", 22, TextMuted, TextAlignmentOptions.Left);
            SetAnchor(claimStatus.rectTransform, new Vector2(0f, 0.69f), new Vector2(1f, 0.78f), new Vector2(24f, 0f), new Vector2(-24f, 0f));

            GameObject rewardsGrid = CreateUiObject("RewardCards", panel.transform);
            SetAnchor(rewardsGrid.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(1f, 0.66f), new Vector2(0f, 0f), new Vector2(0f, -10f));
            VerticalLayoutGroup gridLayout = rewardsGrid.AddComponent<VerticalLayoutGroup>();
            gridLayout.padding = new RectOffset(0, 0, 0, 0);
            gridLayout.spacing = 14f;
            gridLayout.childControlWidth = true;
            gridLayout.childControlHeight = true;
            gridLayout.childForceExpandWidth = true;
            gridLayout.childForceExpandHeight = false;

            List<GameObject> roots = new List<GameObject>();
            List<Image> backgrounds = new List<Image>();
            List<Image> icons = new List<Image>();
            List<TextMeshProUGUI> names = new List<TextMeshProUGUI>();
            List<TextMeshProUGUI> amounts = new List<TextMeshProUGUI>();
            List<TextMeshProUGUI> types = new List<TextMeshProUGUI>();
            List<TextMeshProUGUI> statuses = new List<TextMeshProUGUI>();

            for (int i = 0; i < 3; i++)
            {
                GameObject rewardCard = CreatePanel($"RewardCard_{i + 1}", rewardsGrid.transform, Card);
                AddLayoutElement(rewardCard, -1, 120, 0, 0);
                HorizontalLayoutGroup rewardLayout = rewardCard.AddComponent<HorizontalLayoutGroup>();
                rewardLayout.padding = new RectOffset(14, 14, 12, 12);
                rewardLayout.spacing = 14f;
                rewardLayout.childControlWidth = true;
                rewardLayout.childControlHeight = true;
                rewardLayout.childForceExpandWidth = false;
                rewardLayout.childForceExpandHeight = true;

                GameObject icon = CreatePanel("Icon", rewardCard.transform, new Color(1f, 0.843f, 0f, 0.18f));
                AddLayoutElement(icon, 74, 74, 0, 0);

                GameObject textStack = CreateUiObject("RewardTextStack", rewardCard.transform);
                AddLayoutElement(textStack, 0, -1, 1, 0);
                VerticalLayoutGroup textLayout = textStack.AddComponent<VerticalLayoutGroup>();
                textLayout.spacing = 2f;
                textLayout.childControlWidth = true;
                textLayout.childControlHeight = true;
                textLayout.childForceExpandWidth = true;
                textLayout.childForceExpandHeight = false;

                TextMeshProUGUI rewardName = CreateText("RewardNameText", textStack.transform, "Gold", 22, Text, TextAlignmentOptions.Left);
                AddLayoutElement(rewardName.gameObject, -1, 28, 0, 0);
                TextMeshProUGUI rewardType = CreateText("RewardTypeText", textStack.transform, "Currency", 16, TextMuted, TextAlignmentOptions.Left);
                AddLayoutElement(rewardType.gameObject, -1, 22, 0, 0);
                TextMeshProUGUI rewardStatus = CreateText("ClaimStatusText", textStack.transform, "Not claimable yet", 16, TextMuted, TextAlignmentOptions.Left);
                AddLayoutElement(rewardStatus.gameObject, -1, 22, 0, 0);

                TextMeshProUGUI amount = CreateText("RewardAmountText", rewardCard.transform, "x2500", 24, Accent, TextAlignmentOptions.Center);
                AddLayoutElement(amount.gameObject, 96, 74, 0, 0);

                roots.Add(rewardCard);
                backgrounds.Add(rewardCard.GetComponent<Image>());
                icons.Add(icon.GetComponent<Image>());
                names.Add(rewardName);
                amounts.Add(amount);
                types.Add(rewardType);
                statuses.Add(rewardStatus);
            }

            SetObject(rewardsView, "backgroundPanel", panel.GetComponent<Image>());
            SetObject(rewardsView, "currentRankText", currentRank);
            SetObject(rewardsView, "arenaPointsText", arenaPoints);
            SetObject(rewardsView, "claimStatusText", claimStatus);
            SetRewardCardSlots(rewardsView, roots, backgrounds, icons, names, amounts, types, statuses);

            return panel;
        }

        private static GameObject CreateTeamSelectionOverlay(Transform parent, ArenaMonsterSelectionCardView monsterCardPrefab, ArenaBattleLauncher battleLauncher, out ArenaTeamSelectionView selectionView)
        {
            GameObject overlay = CreatePanel("TeamSelectionOverlay", parent, new Color(0.02f, 0.015f, 0.05f, 0.96f));
            Stretch(overlay.GetComponent<RectTransform>());
            selectionView = overlay.AddComponent<ArenaTeamSelectionView>();

            Button closeButton = CreateButton("CloseButton", overlay.transform, "X", Card, Text, out _);
            SetAnchor(closeButton.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-90f, -90f), Vector2.zero, new Vector2(1f, 1f), new Vector2(60f, 60f));

            TextMeshProUGUI enemyName = CreateText("EnemyTeamNameText", overlay.transform, "Enemy Team", 38, Text, TextAlignmentOptions.Left);
            SetAnchor(enemyName.rectTransform, new Vector2(0f, 0.88f), new Vector2(1f, 0.97f), new Vector2(34f, 0f), new Vector2(-110f, 0f));

            TextMeshProUGUI enemyRank = CreateText("EnemyRankText", overlay.transform, "Bronze I", 24, Accent, TextAlignmentOptions.Left);
            SetAnchor(enemyRank.rectTransform, new Vector2(0f, 0.83f), new Vector2(1f, 0.89f), new Vector2(34f, 0f), new Vector2(-34f, 0f));

            TextMeshProUGUI instruction = CreateText("InstructionText", overlay.transform, "Select 4 monsters to start.", 22, Accent, TextAlignmentOptions.Center);
            SetAnchor(instruction.rectTransform, new Vector2(0f, 0.765f), new Vector2(1f, 0.825f), new Vector2(34f, 0f), new Vector2(-34f, 0f));

            GameObject selectedSlotsRoot = CreateUiObject("SelectedTeamSlots", overlay.transform);
            SetAnchor(selectedSlotsRoot.GetComponent<RectTransform>(), new Vector2(0f, 0.62f), new Vector2(1f, 0.755f), new Vector2(34f, 0f), new Vector2(-34f, 0f));
            HorizontalLayoutGroup selectedLayout = selectedSlotsRoot.AddComponent<HorizontalLayoutGroup>();
            selectedLayout.spacing = 10f;
            selectedLayout.childControlWidth = true;
            selectedLayout.childControlHeight = true;
            selectedLayout.childForceExpandWidth = true;
            selectedLayout.childForceExpandHeight = true;

            List<GameObject> slotRoots = new List<GameObject>();
            List<Image> slotBackgrounds = new List<Image>();
            List<Image> slotPortraits = new List<Image>();
            List<TextMeshProUGUI> slotNames = new List<TextMeshProUGUI>();
            List<TextMeshProUGUI> slotMetas = new List<TextMeshProUGUI>();

            for (int i = 0; i < 4; i++)
            {
                GameObject slot = CreatePanel($"SelectedSlot_{i + 1}", selectedSlotsRoot.transform, Card);
                AddLayoutElement(slot, 0, -1, 1, 0);
                VerticalLayoutGroup slotLayout = slot.AddComponent<VerticalLayoutGroup>();
                slotLayout.padding = new RectOffset(8, 8, 8, 8);
                slotLayout.spacing = 4f;
                slotLayout.childControlWidth = true;
                slotLayout.childControlHeight = true;
                slotLayout.childForceExpandWidth = true;
                slotLayout.childForceExpandHeight = false;

                GameObject portrait = CreatePanel("Portrait", slot.transform, new Color(1f, 1f, 1f, 0.08f));
                AddLayoutElement(portrait, -1, 42, 0, 0);
                TextMeshProUGUI nameText = CreateText("NameText", slot.transform, $"Slot {i + 1}", 15, Text, TextAlignmentOptions.Center);
                AddLayoutElement(nameText.gameObject, -1, 22, 0, 0);
                TextMeshProUGUI metaText = CreateText("MetaText", slot.transform, "Empty", 13, TextMuted, TextAlignmentOptions.Center);
                AddLayoutElement(metaText.gameObject, -1, 18, 0, 0);

                slotRoots.Add(slot);
                slotBackgrounds.Add(slot.GetComponent<Image>());
                slotPortraits.Add(portrait.GetComponent<Image>());
                slotNames.Add(nameText);
                slotMetas.Add(metaText);
            }

            GameObject inventoryScroll = CreateUiObject("InventoryScrollRect", overlay.transform);
            SetAnchor(inventoryScroll.GetComponent<RectTransform>(), new Vector2(0f, 0.12f), new Vector2(1f, 0.60f), new Vector2(34f, 0f), new Vector2(-34f, 0f));
            ScrollRect scrollRect = inventoryScroll.AddComponent<ScrollRect>();
            scrollRect.horizontal = false;
            scrollRect.vertical = true;

            GameObject viewport = CreatePanel("Viewport", inventoryScroll.transform, new Color(0f, 0f, 0f, 0f));
            Stretch(viewport.GetComponent<RectTransform>());
            viewport.AddComponent<RectMask2D>();

            GameObject content = CreateUiObject("InventoryGrid", viewport.transform);
            RectTransform contentRect = content.GetComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0f, 1f);
            contentRect.anchorMax = new Vector2(1f, 1f);
            contentRect.pivot = new Vector2(0.5f, 1f);
            contentRect.offsetMin = new Vector2(0f, 0f);
            contentRect.offsetMax = new Vector2(0f, 0f);

            GridLayoutGroup grid = content.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(218f, 278f);
            grid.spacing = new Vector2(14f, 14f);
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            grid.childAlignment = TextAnchor.UpperCenter;

            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scrollRect.viewport = viewport.GetComponent<RectTransform>();
            scrollRect.content = contentRect;

            Button battleButton = CreateButton("BattleButton", overlay.transform, "Battle", Accent, Color.black, out TextMeshProUGUI battleText);
            SetAnchor(battleButton.GetComponent<RectTransform>(), new Vector2(0.18f, 0.035f), new Vector2(0.82f, 0.095f), Vector2.zero, Vector2.zero);

            SetObject(selectionView, "rootObject", overlay);
            SetObject(selectionView, "backgroundPanel", overlay.GetComponent<Image>());
            SetObject(selectionView, "closeButton", closeButton);
            SetObject(selectionView, "enemyTeamNameText", enemyName);
            SetObject(selectionView, "enemyRankText", enemyRank);
            SetObject(selectionView, "instructionText", instruction);
            SetObject(selectionView, "inventoryGridParent", content.transform);
            SetObject(selectionView, "monsterCardPrefab", monsterCardPrefab);
            SetObject(selectionView, "battleButton", battleButton);
            SetObject(selectionView, "battleButtonText", battleText);
            SetBool(selectionView, "launchArenaSceneOnBattle", true);
            SetObject(selectionView, "battleLauncher", battleLauncher);
            SetBool(selectionView, "usePlayerInventory", true);
            SetBool(selectionView, "fallbackToMockInventoryIfPlayerInventoryEmpty", true);
            SetBool(selectionView, "useMockInventory", true);
            SetSelectedSlots(selectionView, slotRoots, slotBackgrounds, slotPortraits, slotNames, slotMetas);

            return overlay;
        }

        private static ArenaTabButton CreateTabButton(string name, Transform parent, string label)
        {
            Button button = CreateButton(name, parent, label, Primary, Text, out TextMeshProUGUI labelText);
            ArenaTabButton tabButton = button.gameObject.AddComponent<ArenaTabButton>();
            SetObject(tabButton, "button", button);
            SetObject(tabButton, "backgroundImage", button.GetComponent<Image>());
            SetObject(tabButton, "labelText", labelText);
            return tabButton;
        }

        private static Button CreateButton(string name, Transform parent, string label, Color backgroundColor, Color textColor, out TextMeshProUGUI labelText)
        {
            GameObject buttonObject = CreatePanel(name, parent, backgroundColor);
            Button button = buttonObject.AddComponent<Button>();
            ConfigureButton(button);

            labelText = CreateText("Label", buttonObject.transform, label, 22, textColor, TextAlignmentOptions.Center);
            Stretch(labelText.rectTransform, 8f, 8f, 8f, 8f);

            return button;
        }

        private static void ConfigureButton(Button button)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 1f, 1f, 0.92f);
            colors.pressedColor = new Color(1f, 1f, 1f, 0.78f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            button.colors = colors;
        }

        private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, Color color, TextAlignmentOptions alignment)
        {
            GameObject textObject = CreateUiObject(name, parent);
            TextMeshProUGUI tmp = textObject.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color color)
        {
            GameObject panel = CreateUiObject(name, parent);
            Image image = panel.AddComponent<Image>();
            image.color = color;
            return panel;
        }

        private static GameObject CreateUiObject(string name, Transform parent)
        {
            GameObject gameObject = new GameObject(name, typeof(RectTransform));
            gameObject.layer = LayerMask.NameToLayer("UI");
            if (parent != null)
                gameObject.transform.SetParent(parent, false);

            return gameObject;
        }

        private static GameObject SavePrefab(GameObject root, string path)
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            if (prefab == null)
                throw new InvalidOperationException($"Failed to save prefab at {path}");

            return prefab;
        }

        private static void PlaceArenaCanvasInArenaScene()
        {
            Scene scene = EditorSceneManager.OpenScene(ArenaScenePath, OpenSceneMode.Single);

            GameObject existing = GameObject.Find("ArenaCanvas");
            if (existing != null)
                UnityEngine.Object.DestroyImmediate(existing);

            GameObject canvasPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CanvasPrefabPath);
            if (canvasPrefab == null)
                throw new InvalidOperationException($"ArenaCanvas prefab not found at {CanvasPrefabPath}");

            GameObject canvasInstance = (GameObject)PrefabUtility.InstantiatePrefab(canvasPrefab, scene);
            canvasInstance.name = "ArenaCanvas";

            EnsureEventSystem(scene);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void EnsureEventSystem(Scene scene)
        {
            EventSystem existing = UnityEngine.Object.FindAnyObjectByType<EventSystem>();
            if (existing != null && existing.gameObject.scene == scene)
                return;

            GameObject eventSystemObject = new GameObject("EventSystem");
            SceneManager.MoveGameObjectToScene(eventSystemObject, scene);
            eventSystemObject.AddComponent<EventSystem>();

            Type inputSystemModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModuleType != null)
            {
                eventSystemObject.AddComponent(inputSystemModuleType);
            }
            else
            {
                eventSystemObject.AddComponent<StandaloneInputModule>();
            }
        }

        private static void AddLayoutElement(GameObject gameObject, float preferredWidth, float preferredHeight, float flexibleWidth, float flexibleHeight)
        {
            LayoutElement layoutElement = gameObject.GetComponent<LayoutElement>();
            if (layoutElement == null)
                layoutElement = gameObject.AddComponent<LayoutElement>();

            if (preferredWidth >= 0f)
                layoutElement.preferredWidth = preferredWidth;
            if (preferredHeight >= 0f)
                layoutElement.preferredHeight = preferredHeight;

            layoutElement.flexibleWidth = flexibleWidth;
            layoutElement.flexibleHeight = flexibleHeight;
        }

        private static void Stretch(RectTransform rectTransform, float left = 0f, float right = 0f, float top = 0f, float bottom = 0f)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = new Vector2(left, bottom);
            rectTransform.offsetMax = new Vector2(-right, -top);
        }

        private static void SetAnchor(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = offsetMin;
            rectTransform.offsetMax = offsetMax;
        }

        private static void SetAnchor(RectTransform rectTransform, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPosition, Vector2 unused, Vector2 pivot, Vector2 sizeDelta)
        {
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.pivot = pivot;
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = sizeDelta;
        }

        private static void SetObject(UnityEngine.Object target, string propertyName, UnityEngine.Object value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
                throw new InvalidOperationException($"Property '{propertyName}' not found on {target.GetType().Name}");

            property.objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetBool(UnityEngine.Object target, string propertyName, bool value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
                throw new InvalidOperationException($"Property '{propertyName}' not found on {target.GetType().Name}");

            property.boolValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetEnum(UnityEngine.Object target, string propertyName, int enumIndex)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
                throw new InvalidOperationException($"Property '{propertyName}' not found on {target.GetType().Name}");

            property.enumValueIndex = enumIndex;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetTabs(ArenaMenuView target, IReadOnlyList<(ArenaMenuTabType Tab, string DisplayName, ArenaTabButton Button, GameObject Panel)> bindings)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty tabs = serializedObject.FindProperty("tabs");
            tabs.arraySize = bindings.Count;

            for (int i = 0; i < bindings.Count; i++)
            {
                SerializedProperty element = tabs.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("TabType").enumValueIndex = (int)bindings[i].Tab;
                element.FindPropertyRelative("DisplayName").stringValue = bindings[i].DisplayName;
                element.FindPropertyRelative("TabButton").objectReferenceValue = bindings[i].Button;
                element.FindPropertyRelative("Panel").objectReferenceValue = bindings[i].Panel;
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRivalPreviewSlots(
            ArenaRivalTeamCardView target,
            IReadOnlyList<GameObject> roots,
            IReadOnlyList<Image> backgrounds,
            IReadOnlyList<Image> portraits,
            IReadOnlyList<Image> elementIcons,
            IReadOnlyList<TextMeshProUGUI> levels,
            IReadOnlyList<Transform> starContainers,
            IReadOnlyList<GameObject> starPrefabs)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty slots = serializedObject.FindProperty("monsterPreviewSlots");
            slots.arraySize = roots.Count;

            for (int i = 0; i < roots.Count; i++)
            {
                SerializedProperty slot = slots.GetArrayElementAtIndex(i);
                slot.FindPropertyRelative("Root").objectReferenceValue = roots[i];
                slot.FindPropertyRelative("BackgroundImage").objectReferenceValue = backgrounds[i];
                slot.FindPropertyRelative("PortraitImage").objectReferenceValue = portraits[i];
                slot.FindPropertyRelative("ElementIconImage").objectReferenceValue = elementIcons[i];
                slot.FindPropertyRelative("LevelText").objectReferenceValue = levels[i];
                slot.FindPropertyRelative("StarContainer").objectReferenceValue = starContainers[i];
                slot.FindPropertyRelative("StarPrefab").objectReferenceValue = starPrefabs[i];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSelectedSlots(
            ArenaTeamSelectionView target,
            IReadOnlyList<GameObject> roots,
            IReadOnlyList<Image> backgrounds,
            IReadOnlyList<Image> portraits,
            IReadOnlyList<TextMeshProUGUI> names,
            IReadOnlyList<TextMeshProUGUI> metas)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty slots = serializedObject.FindProperty("selectedSlots");
            slots.arraySize = roots.Count;

            for (int i = 0; i < roots.Count; i++)
            {
                SerializedProperty slot = slots.GetArrayElementAtIndex(i);
                slot.FindPropertyRelative("Root").objectReferenceValue = roots[i];
                slot.FindPropertyRelative("BackgroundImage").objectReferenceValue = backgrounds[i];
                slot.FindPropertyRelative("PortraitImage").objectReferenceValue = portraits[i];
                slot.FindPropertyRelative("NameText").objectReferenceValue = names[i];
                slot.FindPropertyRelative("MetaText").objectReferenceValue = metas[i];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetRewardCardSlots(
            ArenaWeeklyRewardsView target,
            IReadOnlyList<GameObject> roots,
            IReadOnlyList<Image> backgrounds,
            IReadOnlyList<Image> icons,
            IReadOnlyList<TextMeshProUGUI> names,
            IReadOnlyList<TextMeshProUGUI> amounts,
            IReadOnlyList<TextMeshProUGUI> types,
            IReadOnlyList<TextMeshProUGUI> statuses)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            SerializedProperty slots = serializedObject.FindProperty("rewardCardSlots");
            slots.arraySize = roots.Count;

            for (int i = 0; i < roots.Count; i++)
            {
                SerializedProperty slot = slots.GetArrayElementAtIndex(i);
                slot.FindPropertyRelative("Root").objectReferenceValue = roots[i];
                slot.FindPropertyRelative("BackgroundImage").objectReferenceValue = backgrounds[i];
                slot.FindPropertyRelative("IconImage").objectReferenceValue = icons[i];
                slot.FindPropertyRelative("RewardNameText").objectReferenceValue = names[i];
                slot.FindPropertyRelative("RewardAmountText").objectReferenceValue = amounts[i];
                slot.FindPropertyRelative("RewardTypeText").objectReferenceValue = types[i];
                slot.FindPropertyRelative("ClaimStatusText").objectReferenceValue = statuses[i];
            }

            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string folderPath)
        {
            if (AssetDatabase.IsValidFolder(folderPath))
                return;

            string parent = System.IO.Path.GetDirectoryName(folderPath)?.Replace("\\", "/");
            string folderName = System.IO.Path.GetFileName(folderPath);

            if (string.IsNullOrEmpty(parent) || string.IsNullOrEmpty(folderName))
                throw new InvalidOperationException($"Invalid folder path: {folderPath}");

            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, folderName);
        }

        private static Color HexColor(string hex)
        {
            if (ColorUtility.TryParseHtmlString("#" + hex, out Color color))
                return color;

            return Color.white;
        }
    }
}
#endif
