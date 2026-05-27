using System.Collections.Generic;
using System.Linq;
using Soulcast.Audio;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneInventoryPanelUI : MonoBehaviour
    {
        [Header("Panel Sections")]
        [SerializeField] private RuneEquipmentPanelUI equipmentPanel;
        [SerializeField] private RuneSetEffectsUI setEffectsUI;
        [SerializeField] private RuneStatsPreviewUI statsPreviewUI;
        [SerializeField] private RuneInventoryFilterUI filterUI;

        [Header("Inventory")]
        [SerializeField] private Transform runeCardsContainer;
        [SerializeField] private ScrollRect runeScrollRect;
        [SerializeField] private RuneCardUI runeCardPrefab;
        [SerializeField] private TextMeshProUGUI inventoryCountText;
        [SerializeField] private TextMeshProUGUI emptyInventoryText;

        [Header("Actions")]
        [SerializeField] private Button equipButton;
        [SerializeField] private Button unequipButton;
        [SerializeField] private TextMeshProUGUI selectedRuneText;

        [Header("Runtime Layout")]
        [SerializeField] private bool generateMissingLayout = true;
        [SerializeField] private bool hideLegacyChildrenWhenGenerated = true;

        private readonly List<RuneCardUI> spawnedCards = new List<RuneCardUI>();
        private MonsterInstance currentMonster;
        private RuneData selectedRune;
        private string selectedRuneInstanceId;
        private RuneSetType? currentSetFilter;
        private Transform generatedRoot;

        private struct RuneEntry
        {
            public string InstanceId;
            public RuneData Rune;
            public bool IsEquipped;
        }

        private void Awake()
        {
            ResolveReferences();

            if (equipmentPanel != null)
            {
                equipmentPanel.OnSlotSelected += HandleEquipmentSlotSelected;
            }

            if (filterUI != null)
            {
                filterUI.OnFilterChanged += HandleSetFilterChanged;
            }

            if (equipButton != null)
            {
                equipButton.onClick.AddListener(EquipSelectedRune);
            }

            if (unequipButton != null)
            {
                unequipButton.onClick.AddListener(UnequipSelectedRune);
            }
        }

        private void OnEnable()
        {
            InventoryManager.OnRuneAdded += HandleRuneAdded;
            InventoryManager.OnRuneRemoved += HandleRuneRemoved;
            InventoryManager.OnInventoryLoaded += RefreshAll;
            RefreshAll();
        }

        private void OnDisable()
        {
            InventoryManager.OnRuneAdded -= HandleRuneAdded;
            InventoryManager.OnRuneRemoved -= HandleRuneRemoved;
            InventoryManager.OnInventoryLoaded -= RefreshAll;
        }

        private void OnDestroy()
        {
            if (equipmentPanel != null)
            {
                equipmentPanel.OnSlotSelected -= HandleEquipmentSlotSelected;
            }

            if (filterUI != null)
            {
                filterUI.OnFilterChanged -= HandleSetFilterChanged;
            }

            if (equipButton != null)
            {
                equipButton.onClick.RemoveListener(EquipSelectedRune);
            }

            if (unequipButton != null)
            {
                unequipButton.onClick.RemoveListener(UnequipSelectedRune);
            }
        }

        public void SetMonster(MonsterInstance monster)
        {
            currentMonster = monster;
            selectedRune = null;
            selectedRuneInstanceId = string.Empty;
            RefreshAll();
        }

        public void RefreshAll()
        {
            ResolveReferences();

            if (equipmentPanel != null)
            {
                equipmentPanel.SetMonster(currentMonster);
            }

            RefreshSetEffects();
            RefreshStatsPreview();
            RefreshInventory();
            UpdateSelectedRuneState();
        }

        private void RefreshSetEffects()
        {
            if (setEffectsUI != null)
            {
                setEffectsUI.SetRunes(currentMonster?.EquippedRunes);
            }
        }

        private void RefreshStatsPreview()
        {
            if (statsPreviewUI != null)
            {
                statsPreviewUI.SetStats(currentMonster, selectedRune);
            }
        }

        private void RefreshInventory()
        {
            ClearCards();

            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning("[RuneInventoryPanelUI] InventoryManager.Instance is missing; rune inventory cannot be shown.");
                SetEmptyInventoryState(true);
                return;
            }

            List<RuneEntry> entries = GetRuneEntries();
            Dictionary<RuneSetType, int> counts = CountSets(entries);
            if (filterUI != null)
            {
                filterUI.BuildFilters(counts);
            }

            List<RuneEntry> filteredEntries = entries
                .Where(entry => entry.Rune != null)
                .Where(entry => !currentSetFilter.HasValue || entry.Rune.SetType == currentSetFilter.Value)
                .OrderByDescending(entry => entry.Rune.Rarity)
                .ThenByDescending(entry => entry.Rune.Level)
                .ThenBy(entry => entry.Rune.Slot)
                .ThenBy(entry => entry.Rune.SetType)
                .ToList();

            if (inventoryCountText != null)
            {
                inventoryCountText.text = $"{filteredEntries.Count}/{entries.Count}";
            }

            SetEmptyInventoryState(filteredEntries.Count == 0);

            foreach (RuneEntry entry in filteredEntries)
            {
                CreateRuneCard(entry);
            }

            if (runeScrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                runeScrollRect.horizontalNormalizedPosition = 0f;
                runeScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private List<RuneEntry> GetRuneEntries()
        {
            Dictionary<string, RuneData> runesById = InventoryManager.Instance.GetAllRunesWithInstanceIds();
            List<RuneEntry> entries = new List<RuneEntry>();

            foreach (KeyValuePair<string, RuneData> pair in runesById)
            {
                entries.Add(new RuneEntry
                {
                    InstanceId = pair.Key,
                    Rune = pair.Value,
                    IsEquipped = RuneUIFormatting.IsRuneEquipped(pair.Value)
                });
            }

            return entries;
        }

        private Dictionary<RuneSetType, int> CountSets(List<RuneEntry> entries)
        {
            Dictionary<RuneSetType, int> counts = new Dictionary<RuneSetType, int>();
            foreach (RuneEntry entry in entries)
            {
                if (entry.Rune == null || entry.Rune.SetType == RuneSetType.None)
                {
                    continue;
                }

                if (!counts.ContainsKey(entry.Rune.SetType))
                {
                    counts[entry.Rune.SetType] = 0;
                }

                counts[entry.Rune.SetType]++;
            }

            return counts;
        }

        private void CreateRuneCard(RuneEntry entry)
        {
            if (runeCardsContainer == null)
            {
                Debug.LogWarning("[RuneInventoryPanelUI] Rune cards container is missing.");
                return;
            }

            RuneCardUI card = runeCardPrefab != null
                ? Instantiate(runeCardPrefab, runeCardsContainer)
                : CreateRuntimeRuneCard();

            card.Setup(entry.Rune, entry.InstanceId, entry.IsEquipped, entry.Rune == selectedRune);
            card.OnClicked += HandleRuneCardClicked;
            spawnedCards.Add(card);
        }

        private RuneCardUI CreateRuntimeRuneCard()
        {
            GameObject cardObject = new GameObject("Rune Card", typeof(RectTransform), typeof(Image), typeof(Button), typeof(RuneCardUI));
            cardObject.transform.SetParent(runeCardsContainer, false);
            RuneUIFactory.AddLayoutElement(cardObject, 150f, 190f);
            return cardObject.GetComponent<RuneCardUI>();
        }

        private void HandleRuneCardClicked(RuneCardUI card)
        {
            if (card == null)
            {
                return;
            }

            selectedRune = card.Rune;
            selectedRuneInstanceId = card.InstanceId;

            foreach (RuneCardUI spawnedCard in spawnedCards)
            {
                spawnedCard.SetSelected(spawnedCard == card);
            }

            UpdateSelectedRuneState();
        }

        private void HandleEquipmentSlotSelected(int slotNumber, RuneData rune)
        {
            selectedRune = rune;
            selectedRuneInstanceId = rune != null
                ? RuneUIFormatting.GetRuneInstanceId(rune, InventoryManager.Instance?.GetAllRunesWithInstanceIds())
                : string.Empty;

            foreach (RuneCardUI card in spawnedCards)
            {
                card.SetSelected(card.Rune == selectedRune);
            }

            UpdateSelectedRuneState();
        }

        private void HandleSetFilterChanged(RuneSetType? setType)
        {
            currentSetFilter = setType;
            RefreshInventory();
        }

        private void UpdateSelectedRuneState()
        {
            RefreshStatsPreview();

            bool canEquip = CanEquipSelectedRune();
            bool canUnequip = IsSelectedRuneEquippedOnCurrentMonster();

            if (equipButton != null)
            {
                equipButton.interactable = canEquip;
            }

            if (unequipButton != null)
            {
                unequipButton.interactable = canUnequip;
            }

            if (selectedRuneText != null)
            {
                selectedRuneText.text = selectedRune == null
                    ? "Select a rune"
                    : $"{selectedRune.SetType} Slot {(int)selectedRune.Slot} +{selectedRune.Level} - {RuneUIFormatting.FormatRuneStat(selectedRune.MainStat, selectedRune.MainStatValue)}";
            }
        }

        private bool CanEquipSelectedRune()
        {
            if (currentMonster == null || selectedRune == null)
            {
                return false;
            }

            int slotIndex = (int)selectedRune.Slot - 1;
            if (slotIndex < 0 || slotIndex >= 6)
            {
                return false;
            }

            return currentMonster.EquippedRunes == null ||
                   slotIndex >= currentMonster.EquippedRunes.Length ||
                   currentMonster.EquippedRunes[slotIndex] != selectedRune;
        }

        private bool IsSelectedRuneEquippedOnCurrentMonster()
        {
            if (currentMonster == null || selectedRune == null || currentMonster.EquippedRunes == null)
            {
                return false;
            }

            foreach (RuneData rune in currentMonster.EquippedRunes)
            {
                if (rune == selectedRune)
                {
                    return true;
                }
            }

            return false;
        }

        private void EquipSelectedRune()
        {
            if (!CanEquipSelectedRune())
            {
                return;
            }

            UnequipRuneFromOtherMonsters(selectedRune);

            if (currentMonster.EquipRune(selectedRune))
            {
                if (UIInventorySound.Instance != null)
                {
                    UIInventorySound.Instance.PlayRuneEquip();
                }

                RefreshAll();
            }
            else
            {
                Debug.LogWarning($"[RuneInventoryPanelUI] Failed to equip rune {selectedRune.RuneName}.");
            }
        }

        private void UnequipSelectedRune()
        {
            if (!IsSelectedRuneEquippedOnCurrentMonster())
            {
                return;
            }

            RuneSlot slot = selectedRune.Slot;
            if (currentMonster.UnequipRune(slot))
            {
                if (UIInventorySound.Instance != null)
                {
                    UIInventorySound.Instance.PlayRuneUnequip();
                }

                selectedRune = null;
                selectedRuneInstanceId = string.Empty;
                RefreshAll();
            }
        }

        private void UnequipRuneFromOtherMonsters(RuneData rune)
        {
            if (InventoryManager.Instance == null || rune == null)
            {
                return;
            }

            List<MonsterInstance> monsters = InventoryManager.Instance.GetAllMonsters();
            foreach (MonsterInstance monster in monsters)
            {
                if (monster == null || monster == currentMonster || monster.EquippedRunes == null)
                {
                    continue;
                }

                foreach (RuneData equippedRune in monster.EquippedRunes)
                {
                    if (equippedRune == rune)
                    {
                        monster.UnequipRune(rune.Slot);
                        break;
                    }
                }
            }
        }

        private void ClearCards()
        {
            foreach (RuneCardUI card in spawnedCards)
            {
                if (card != null)
                {
                    card.OnClicked -= HandleRuneCardClicked;
                    Destroy(card.gameObject);
                }
            }

            spawnedCards.Clear();
        }

        private void SetEmptyInventoryState(bool isEmpty)
        {
            if (emptyInventoryText != null)
            {
                emptyInventoryText.gameObject.SetActive(isEmpty);
                emptyInventoryText.text = currentSetFilter.HasValue ? "No runes for this set" : "No runes in inventory";
            }
        }

        private void HandleRuneAdded(string runeInstanceId, int level)
        {
            RefreshInventory();
        }

        private void HandleRuneRemoved(string runeInstanceId)
        {
            if (selectedRuneInstanceId == runeInstanceId)
            {
                selectedRune = null;
                selectedRuneInstanceId = string.Empty;
            }

            RefreshAll();
        }

        private void ResolveReferences()
        {
            equipmentPanel ??= GetComponentInChildren<RuneEquipmentPanelUI>(true);
            setEffectsUI ??= GetComponentInChildren<RuneSetEffectsUI>(true);
            statsPreviewUI ??= GetComponentInChildren<RuneStatsPreviewUI>(true);
            filterUI ??= GetComponentInChildren<RuneInventoryFilterUI>(true);

            if (!generateMissingLayout)
            {
                return;
            }

            if (equipmentPanel != null && setEffectsUI != null && statsPreviewUI != null && filterUI != null && runeCardsContainer != null)
            {
                return;
            }

            CreateRuntimeLayout();
        }

        private void CreateRuntimeLayout()
        {
            if (generatedRoot != null)
            {
                return;
            }

            if (hideLegacyChildrenWhenGenerated)
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    transform.GetChild(i).gameObject.SetActive(false);
                }
            }

            GameObject rootObject = new GameObject("Generated Rune Inventory Root", typeof(RectTransform), typeof(VerticalLayoutGroup));
            rootObject.transform.SetParent(transform, false);
            generatedRoot = rootObject.transform;

            VerticalLayoutGroup rootLayout = rootObject.GetComponent<VerticalLayoutGroup>();
            rootLayout.padding = new RectOffset(10, 10, 10, 10);
            rootLayout.spacing = 10f;
            rootLayout.childControlHeight = true;
            rootLayout.childControlWidth = true;
            rootLayout.childForceExpandHeight = false;

            GameObject topObject = new GameObject("Rune Top Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            topObject.transform.SetParent(generatedRoot, false);
            HorizontalLayoutGroup topLayout = topObject.GetComponent<HorizontalLayoutGroup>();
            topLayout.spacing = 12f;
            topLayout.childControlWidth = true;
            topLayout.childControlHeight = true;
            RuneUIFactory.AddLayoutElement(topObject, flexibleWidth: 1, preferredHeight: 360f);

            equipmentPanel = CreateSection<RuneEquipmentPanelUI>(topObject.transform, "Rune Equipment", 340f, 350f);

            GameObject rightObject = new GameObject("Rune Info Panel", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            rightObject.transform.SetParent(topObject.transform, false);
            rightObject.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.06f, 0.88f);
            VerticalLayoutGroup rightLayout = rightObject.GetComponent<VerticalLayoutGroup>();
            rightLayout.padding = new RectOffset(12, 12, 12, 12);
            rightLayout.spacing = 8f;
            RuneUIFactory.AddLayoutElement(rightObject, 520f, 350f, 1);

            RuneUIFactory.CreateText(rightObject.transform, "Set Effects Title", 20, new Color(1f, 0.78f, 0.36f), TextAlignmentOptions.Center).text = "SET EFFECTS";
            setEffectsUI = CreateSection<RuneSetEffectsUI>(rightObject.transform, "Set Effects", -1f, 110f);
            RuneUIFactory.CreateText(rightObject.transform, "Stats Preview Title", 20, new Color(1f, 0.78f, 0.36f), TextAlignmentOptions.Center).text = "STATS PREVIEW";
            statsPreviewUI = CreateSection<RuneStatsPreviewUI>(rightObject.transform, "Stats Preview", -1f, 190f);

            GameObject actionRow = new GameObject("Rune Actions", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            actionRow.transform.SetParent(rightObject.transform, false);
            actionRow.GetComponent<HorizontalLayoutGroup>().spacing = 8f;
            selectedRuneText = RuneUIFactory.CreateText(actionRow.transform, "Selected Rune", 14, Color.white, TextAlignmentOptions.Left);
            RuneUIFactory.AddLayoutElement(selectedRuneText.gameObject, 240f, 42f, 1);
            equipButton = CreateActionButton(actionRow.transform, "Equip");
            unequipButton = CreateActionButton(actionRow.transform, "Unequip");

            GameObject inventoryObject = new GameObject("Rune Inventory", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(Image));
            inventoryObject.transform.SetParent(generatedRoot, false);
            inventoryObject.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.05f, 0.9f);
            VerticalLayoutGroup inventoryLayout = inventoryObject.GetComponent<VerticalLayoutGroup>();
            inventoryLayout.padding = new RectOffset(10, 10, 10, 10);
            inventoryLayout.spacing = 8f;
            RuneUIFactory.AddLayoutElement(inventoryObject, flexibleWidth: 1, flexibleHeight: 1, preferredHeight: 260f);

            GameObject inventoryHeader = new GameObject("Rune Inventory Header", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            inventoryHeader.transform.SetParent(inventoryObject.transform, false);
            RuneUIFactory.CreateText(inventoryHeader.transform, "Rune Inventory Title", 20, new Color(1f, 0.78f, 0.36f), TextAlignmentOptions.Left).text = "RUNE INVENTORY";
            inventoryCountText = RuneUIFactory.CreateText(inventoryHeader.transform, "Rune Count", 16, Color.white, TextAlignmentOptions.Right);

            filterUI = CreateSection<RuneInventoryFilterUI>(inventoryObject.transform, "Rune Filters", -1f, 62f);

            CreateScrollView(inventoryObject.transform);
            emptyInventoryText = RuneUIFactory.CreateText(inventoryObject.transform, "Empty Inventory", 18, new Color(0.78f, 0.72f, 0.62f), TextAlignmentOptions.Center);
        }

        private T CreateSection<T>(Transform parent, string name, float width, float height) where T : Component
        {
            GameObject sectionObject = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(T));
            sectionObject.transform.SetParent(parent, false);
            sectionObject.GetComponent<Image>().color = new Color(0.06f, 0.06f, 0.08f, 0.72f);
            RuneUIFactory.AddLayoutElement(sectionObject, width, height, width < 0f ? 1 : 0);
            return sectionObject.GetComponent<T>();
        }

        private Button CreateActionButton(Transform parent, string label)
        {
            Button button = RuneUIFactory.CreateButton(parent, $"{label} Button", new Color(0.16f, 0.09f, 0.03f, 0.95f));
            TextMeshProUGUI text = RuneUIFactory.CreateText(button.transform, "Label", 15, new Color(1f, 0.78f, 0.36f), TextAlignmentOptions.Center);
            text.text = label;
            RuneUIFactory.AddLayoutElement(button.gameObject, 90f, 42f);
            return button;
        }

        private void CreateScrollView(Transform parent)
        {
            GameObject scrollObject = new GameObject("Rune Scroll View", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollObject.transform.SetParent(parent, false);
            scrollObject.GetComponent<Image>().color = new Color(0.02f, 0.025f, 0.03f, 0.92f);
            RuneUIFactory.AddLayoutElement(scrollObject, flexibleWidth: 1, flexibleHeight: 1);

            GameObject viewportObject = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewportObject.transform.SetParent(scrollObject.transform, false);
            viewportObject.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.05f);
            viewportObject.GetComponent<Mask>().showMaskGraphic = false;

            GameObject contentObject = new GameObject("Content", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(ContentSizeFitter));
            contentObject.transform.SetParent(viewportObject.transform, false);
            HorizontalLayoutGroup contentLayout = contentObject.GetComponent<HorizontalLayoutGroup>();
            contentLayout.padding = new RectOffset(8, 8, 8, 8);
            contentLayout.spacing = 8f;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = false;
            contentObject.GetComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            RectTransform scrollRect = scrollObject.GetComponent<RectTransform>();
            RectTransform viewportRect = viewportObject.GetComponent<RectTransform>();
            RectTransform contentRect = contentObject.GetComponent<RectTransform>();
            Stretch(viewportRect);
            contentRect.anchorMin = new Vector2(0f, 0f);
            contentRect.anchorMax = new Vector2(0f, 1f);
            contentRect.pivot = new Vector2(0f, 0.5f);
            contentRect.offsetMin = Vector2.zero;
            contentRect.offsetMax = Vector2.zero;

            runeScrollRect = scrollObject.GetComponent<ScrollRect>();
            runeScrollRect.viewport = viewportRect;
            runeScrollRect.content = contentRect;
            runeScrollRect.horizontal = true;
            runeScrollRect.vertical = false;
            runeCardsContainer = contentObject.transform;
        }

        private void Stretch(RectTransform rectTransform)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}
