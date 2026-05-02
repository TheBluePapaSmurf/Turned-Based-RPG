using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Soulcast.Arena.UI.Data;

namespace Soulcast.Arena.UI
{
    public class ArenaRivalTeamCardView : MonoBehaviour
    {
        private const float PreferredCardHeight = 240f;

        [Serializable]
        private class MonsterPreviewSlot
        {
            public GameObject Root;
            public Image BackgroundImage;
            public Image PortraitImage;
            public Image ElementIconImage;
            public TextMeshProUGUI LevelText;
            public Transform StarContainer;
            public GameObject StarPrefab;

            // Legacy prefab references. Existing prefabs can keep these assigned until they are rebuilt.
            public TextMeshProUGUI NameText;
            public TextMeshProUGUI MetaText;
        }

        [Header("References")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI teamNameText;
        [SerializeField] private TextMeshProUGUI rankTierText;
        [SerializeField] private TextMeshProUGUI teamPowerText;
        [SerializeField] private GameObject bossBadgeObject;
        [SerializeField] private Button battleButton;
        [SerializeField] private TextMeshProUGUI battleButtonText;
        [SerializeField] private List<MonsterPreviewSlot> monsterPreviewSlots = new List<MonsterPreviewSlot>();

        [Header("Style")]
        [SerializeField] private Color cardColor = new Color(0.118f, 0.075f, 0.263f, 1f);
        [SerializeField] private Color slotColor = new Color(0.071f, 0.043f, 0.180f, 1f);
        [SerializeField] private Color accentColor = new Color(1f, 0.843f, 0f, 1f);
        [SerializeField] private Color textColor = new Color(0.878f, 0.878f, 0.984f, 1f);
        [SerializeField] private Color secondaryTextColor = new Color(0.878f, 0.878f, 0.984f, 0.72f);

        private ArenaRivalTeamUiData teamData;
        private Action<ArenaRivalTeamUiData> onBattleClicked;

        private void Awake()
        {
            EnsureRootLayoutElement();

            if (battleButton != null)
                battleButton.onClick.AddListener(HandleBattleClicked);
        }

        private void OnDestroy()
        {
            if (battleButton != null)
                battleButton.onClick.RemoveListener(HandleBattleClicked);
        }

        public void Bind(ArenaRivalTeamUiData data, Action<ArenaRivalTeamUiData> battleClickedCallback)
        {
            EnsureRootLayoutElement();

            teamData = data;
            onBattleClicked = battleClickedCallback;

            if (teamNameText != null)
            {
                teamNameText.text = data != null ? data.TeamName : "Unknown Rival";
                teamNameText.color = textColor;
            }

            if (rankTierText != null)
            {
                rankTierText.text = data != null ? data.RankTier : "Unknown Rank";
                rankTierText.color = accentColor;
            }

            if (teamPowerText != null)
            {
                int teamPower = data != null ? data.TeamPower : 0;
                teamPowerText.text = $"Power {teamPower}";
                teamPowerText.color = secondaryTextColor;
            }

            if (bossBadgeObject != null)
                bossBadgeObject.SetActive(data != null && data.IsBossTeam);

            if (battleButtonText != null)
            {
                battleButtonText.text = "Battle";
                battleButtonText.color = Color.black;
            }

            ApplyStyle();
            RefreshMonsterSlots();
        }

        private void RefreshMonsterSlots()
        {
            List<ArenaMonsterUiData> previews = teamData != null ? teamData.MonsterPreviews : null;

            for (int i = 0; i < monsterPreviewSlots.Count; i++)
            {
                MonsterPreviewSlot slot = monsterPreviewSlots[i];
                if (slot == null)
                    continue;

                EnsureSlotRuntimeReferences(slot);

                bool hasMonster = previews != null && i < previews.Count && i < 4 && previews[i] != null;
                if (slot.Root != null)
                    slot.Root.SetActive(hasMonster);

                if (!hasMonster)
                {
                    ClearSpawnedStars(slot);
                    SetElementIcon(slot, null);
                    SetLevelText(slot, string.Empty);
                    HideLegacyMeta(slot);
                    continue;
                }

                ArenaMonsterUiData monster = previews[i];

                if (slot.BackgroundImage != null)
                    slot.BackgroundImage.color = slotColor;

                SetPortraitImage(slot, monster.Portrait);

                SetElementIcon(slot, monster.ElementIcon);
                SetLevelText(slot, $"Lv.{monster.Level}");
                RefreshStars(slot, monster.RarityStars);
                HideLegacyMeta(slot);
            }
        }

        private void SetPortraitImage(MonsterPreviewSlot slot, Sprite portrait)
        {
            if (slot.PortraitImage == null)
                return;

            if (portrait != null)
                slot.PortraitImage.sprite = portrait;

            //slot.PortraitImage.enabled = slot.PortraitImage.sprite != null;
            //slot.PortraitImage.color = Color.white;
            //slot.PortraitImage.raycastTarget = false;
            //slot.PortraitImage.maskable = true;
            //slot.PortraitImage.preserveAspect = true;
        }

        private void SetElementIcon(MonsterPreviewSlot slot, Sprite elementIcon)
        {
            if (slot.ElementIconImage == null)
                return;

            slot.ElementIconImage.sprite = elementIcon;
            slot.ElementIconImage.enabled = elementIcon != null;
            slot.ElementIconImage.color = Color.white;
        }

        private void SetLevelText(MonsterPreviewSlot slot, string levelText)
        {
            if (slot.LevelText != null)
            {
                slot.LevelText.gameObject.SetActive(true);
                slot.LevelText.text = levelText;
                slot.LevelText.color = textColor;

                if (slot.NameText != null)
                    slot.NameText.gameObject.SetActive(false);

                return;
            }

            if (slot.NameText != null)
            {
                slot.NameText.gameObject.SetActive(true);
                slot.NameText.text = levelText;
                slot.NameText.color = textColor;
            }
        }

        private void RefreshStars(MonsterPreviewSlot slot, int starCount)
        {
            ClearSpawnedStars(slot);

            if (slot.StarContainer == null || slot.StarPrefab == null)
                return;

            int clampedStarCount = Mathf.Clamp(starCount, 1, 6);
            for (int i = 0; i < clampedStarCount; i++)
            {
                GameObject star = Instantiate(slot.StarPrefab, slot.StarContainer);
                star.name = $"Star_{i + 1}";
                star.SetActive(true);

                Image starImage = star.GetComponent<Image>();
                if (starImage != null)
                    starImage.color = accentColor;

                TextMeshProUGUI starText = star.GetComponent<TextMeshProUGUI>();
                if (starText != null)
                    starText.color = accentColor;
            }
        }

        private void ClearSpawnedStars(MonsterPreviewSlot slot)
        {
            if (slot.StarContainer == null)
                return;

            for (int i = slot.StarContainer.childCount - 1; i >= 0; i--)
            {
                Transform child = slot.StarContainer.GetChild(i);
                if (slot.StarPrefab != null && child.gameObject == slot.StarPrefab)
                    continue;

                Destroy(child.gameObject);
            }
        }

        private void HideLegacyMeta(MonsterPreviewSlot slot)
        {
            if (slot.MetaText != null)
            {
                slot.MetaText.text = string.Empty;
                slot.MetaText.gameObject.SetActive(false);
            }
        }

        private void EnsureSlotRuntimeReferences(MonsterPreviewSlot slot)
        {
            if (slot.Root == null)
                return;

            if (slot.ElementIconImage == null)
                slot.ElementIconImage = FindOrCreateElementIcon(slot);

            if (slot.LevelText == null)
                slot.LevelText = FindChildComponent<TextMeshProUGUI>(slot.Root.transform, "LevelText")
                    ?? FindChildComponent<TextMeshProUGUI>(slot.Root.transform, "LvlText");

            if (slot.StarContainer == null)
                slot.StarContainer = FindOrCreateStarContainer(slot.Root.transform);

            if (slot.StarPrefab == null && slot.StarContainer != null)
                slot.StarPrefab = FindOrCreateStarPrefab(slot.StarContainer);
        }

        private Image FindOrCreateElementIcon(MonsterPreviewSlot slot)
        {
            Transform parent = slot.PortraitImage != null ? slot.PortraitImage.transform : slot.Root.transform;
            Image existing = FindChildComponent<Image>(parent, "ElementIcon");
            if (existing != null)
                return existing;

            GameObject iconObject = new GameObject("ElementIcon", typeof(RectTransform), typeof(Image));
            iconObject.transform.SetParent(parent, false);

            RectTransform rectTransform = iconObject.GetComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0f, 1f);
            rectTransform.anchorMax = new Vector2(0f, 1f);
            rectTransform.pivot = new Vector2(0f, 1f);
            rectTransform.anchoredPosition = new Vector2(6f, -6f);
            rectTransform.sizeDelta = new Vector2(24f, 24f);

            Image image = iconObject.GetComponent<Image>();
            image.raycastTarget = false;
            image.enabled = false;
            return image;
        }

        private Transform FindOrCreateStarContainer(Transform parent)
        {
            Transform existing = parent.Find("StarContainer");
            if (existing != null)
                return existing;

            GameObject container = new GameObject("StarContainer", typeof(RectTransform));
            container.transform.SetParent(parent, false);

            HorizontalLayoutGroup layoutGroup = container.AddComponent<HorizontalLayoutGroup>();
            layoutGroup.spacing = 2f;
            layoutGroup.childAlignment = TextAnchor.MiddleCenter;
            layoutGroup.childControlWidth = true;
            layoutGroup.childControlHeight = true;
            layoutGroup.childForceExpandWidth = false;
            layoutGroup.childForceExpandHeight = false;

            LayoutElement layoutElement = container.AddComponent<LayoutElement>();
            layoutElement.preferredHeight = 18f;
            layoutElement.flexibleWidth = 1f;
            layoutElement.flexibleHeight = 0f;

            return container.transform;
        }

        private GameObject FindOrCreateStarPrefab(Transform starContainer)
        {
            Transform existing = starContainer.Find("StarPrefab");
            if (existing != null)
                return existing.gameObject;

            GameObject starObject = new GameObject("StarPrefab", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(LayoutElement));
            starObject.transform.SetParent(starContainer, false);

            TextMeshProUGUI starText = starObject.GetComponent<TextMeshProUGUI>();
            starText.text = "\u2605";
            starText.fontSize = 15f;
            starText.alignment = TextAlignmentOptions.Center;
            starText.color = accentColor;
            starText.raycastTarget = false;

            LayoutElement layoutElement = starObject.GetComponent<LayoutElement>();
            layoutElement.preferredWidth = 14f;
            layoutElement.preferredHeight = 18f;

            starObject.SetActive(false);
            return starObject;
        }

        private static T FindChildComponent<T>(Transform parent, string childName) where T : Component
        {
            Transform child = parent != null ? parent.Find(childName) : null;
            return child != null ? child.GetComponent<T>() : null;
        }

        private void ApplyStyle()
        {
            if (backgroundImage != null)
                backgroundImage.color = cardColor;

            if (battleButton != null && battleButton.image != null)
                battleButton.image.color = accentColor;
        }

        private void EnsureRootLayoutElement()
        {
            LayoutElement layoutElement = GetComponent<LayoutElement>();
            if (layoutElement == null)
                layoutElement = gameObject.AddComponent<LayoutElement>();

            layoutElement.minHeight = PreferredCardHeight;
            layoutElement.preferredHeight = PreferredCardHeight;
            layoutElement.flexibleWidth = 1f;
            layoutElement.flexibleHeight = 0f;
        }

        private void HandleBattleClicked()
        {
            if (teamData == null)
            {
                Debug.LogWarning("[ArenaRivalTeamCardView] Battle clicked without team data.");
                return;
            }

            onBattleClicked?.Invoke(teamData);
        }

        private void OnValidate()
        {
            ApplyStyle();
        }
    }
}
