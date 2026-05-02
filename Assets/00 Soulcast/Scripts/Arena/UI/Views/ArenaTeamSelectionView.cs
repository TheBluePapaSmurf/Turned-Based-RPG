using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Soulcast.Arena.UI.Data;
using Soulcast.Arena;
using Soulcast.Combat.Monsters;
using Soulcast.Inventory;

namespace Soulcast.Arena.UI
{
    public class ArenaTeamSelectionView : MonoBehaviour
    {
        private const int RequiredTeamSize = 4;

        [Serializable]
        private class SelectedMonsterSlot
        {
            public GameObject Root;
            public Image BackgroundImage;
            public Image PortraitImage;
            public TextMeshProUGUI NameText;
            public TextMeshProUGUI MetaText;
        }

        [Header("References")]
        [SerializeField] private GameObject rootObject;
        [SerializeField] private Image backgroundPanel;
        [SerializeField] private Button closeButton;
        [SerializeField] private TextMeshProUGUI enemyTeamNameText;
        [SerializeField] private TextMeshProUGUI enemyRankText;
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private Transform inventoryGridParent;
        [SerializeField] private ArenaMonsterSelectionCardView monsterCardPrefab;
        [SerializeField] private List<SelectedMonsterSlot> selectedSlots = new List<SelectedMonsterSlot>();
        [SerializeField] private Button battleButton;
        [SerializeField] private TextMeshProUGUI battleButtonText;

        [Header("Battle Launch")]
        [SerializeField] private bool launchArenaSceneOnBattle = true;
        [SerializeField] private ArenaBattleLauncher battleLauncher;

        [Header("Inventory Source")]
        [Tooltip("Uses the real player monster inventory through InventoryManager. This data is rebuilt from Easy Save 3 by the existing save flow.")]
        [SerializeField] private bool usePlayerInventory = true;
        [SerializeField] private bool includeLockedMonsters = true;
        [SerializeField] private bool includePlayerCharacter = true;
        [SerializeField] private bool fallbackToMockInventoryIfPlayerInventoryEmpty = true;
        [SerializeField] private bool useMockInventory = true;
        [SerializeField] private List<ArenaMonsterUiData> mockInventory = new List<ArenaMonsterUiData>();

        [Header("Style")]
        [SerializeField] private Color backgroundColor = new Color(0.071f, 0.043f, 0.180f, 1f);
        [SerializeField] private Color slotColor = new Color(0.118f, 0.075f, 0.263f, 1f);
        [SerializeField] private Color accentColor = new Color(1f, 0.843f, 0f, 1f);
        [SerializeField] private Color textColor = new Color(0.878f, 0.878f, 0.984f, 1f);
        [SerializeField] private Color warningColor = new Color(1f, 0.843f, 0f, 1f);

        public event Action<ArenaRivalTeamUiData, IReadOnlyList<ArenaMonsterUiData>> BattleRequested;

        private readonly List<ArenaMonsterUiData> currentInventory = new List<ArenaMonsterUiData>();
        private readonly List<ArenaMonsterUiData> selectedMonsters = new List<ArenaMonsterUiData>();
        private readonly List<ArenaMonsterSelectionCardView> spawnedMonsterCards = new List<ArenaMonsterSelectionCardView>();
        private ArenaRivalTeamUiData selectedEnemyTeam;
        private bool isSubscribedToInventoryEvents;
        private bool isOpening;

        private void Awake()
        {
            if (rootObject == null)
                rootObject = gameObject;

            if (closeButton != null)
                closeButton.onClick.AddListener(Close);

            if (battleButton != null)
                battleButton.onClick.AddListener(RequestBattle);

            EnsureMockInventory();
            ApplyStyle();

            if (!isOpening)
                SetVisible(false);
        }

        private void OnEnable()
        {
            SubscribeToInventoryEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromInventoryEvents();
        }

        private void OnDestroy()
        {
            if (closeButton != null)
                closeButton.onClick.RemoveListener(Close);

            if (battleButton != null)
                battleButton.onClick.RemoveListener(RequestBattle);

            UnsubscribeFromInventoryEvents();
        }

        public void Open(ArenaRivalTeamUiData enemyTeam)
        {
            selectedEnemyTeam = enemyTeam;
            selectedMonsters.Clear();

            isOpening = true;
            SetVisible(true);
            isOpening = false;

            if (enemyTeamNameText != null)
            {
                enemyTeamNameText.text = enemyTeam != null ? enemyTeam.TeamName : "Unknown Rival";
                enemyTeamNameText.color = textColor;
            }

            if (enemyRankText != null)
            {
                enemyRankText.text = enemyTeam != null ? enemyTeam.RankTier : "Unknown Rank";
                enemyRankText.color = accentColor;
            }

            LoadInventoryForSelection();
            RefreshSelectionState();
        }

        public void Close()
        {
            selectedMonsters.Clear();
            selectedEnemyTeam = null;
            RefreshSelectionState();
            SetVisible(false);
        }

        public void SetInventory(IEnumerable<ArenaMonsterUiData> monsters)
        {
            currentInventory.Clear();

            if (monsters != null)
                currentInventory.AddRange(monsters);

            PruneSelectedMonstersNotInInventory();
            RenderInventory();
        }

        private void PruneSelectedMonstersNotInInventory()
        {
            if (selectedMonsters.Count == 0)
                return;

            HashSet<string> availableIds = new HashSet<string>(
                currentInventory
                    .Where(monster => monster != null && !string.IsNullOrEmpty(monster.InternalId))
                    .Select(monster => monster.InternalId));

            selectedMonsters.RemoveAll(monster =>
                monster == null ||
                string.IsNullOrEmpty(monster.InternalId) ||
                !availableIds.Contains(monster.InternalId));
        }

        private void LoadInventoryForSelection()
        {
            if (usePlayerInventory)
            {
                List<ArenaMonsterUiData> playerInventory = BuildPlayerInventoryUiData();
                bool hasPlayerInventory = playerInventory.Count > 0;

                if (hasPlayerInventory || !fallbackToMockInventoryIfPlayerInventoryEmpty)
                {
                    SetInventory(playerInventory);
                    return;
                }

                Debug.LogWarning("[ArenaTeamSelectionView] Player inventory is empty or unavailable. Falling back to mock inventory.");
            }

            if (useMockInventory)
            {
                SetInventory(mockInventory);
                return;
            }

            SetInventory(Array.Empty<ArenaMonsterUiData>());
        }

        private List<ArenaMonsterUiData> BuildPlayerInventoryUiData()
        {
            List<ArenaMonsterUiData> result = new List<ArenaMonsterUiData>();
            InventoryManager inventoryManager = FindAnyObjectByType<InventoryManager>();

            if (inventoryManager == null)
            {
                Debug.LogWarning("[ArenaTeamSelectionView] No InventoryManager found. Open Arena after the save/inventory bootstrap has loaded, or enable mock fallback for standalone UI testing.");
                return result;
            }

            List<MonsterInstance> ownedMonsters = inventoryManager.GetAllMonsters();
            foreach (MonsterInstance monster in ownedMonsters)
            {
                ArenaMonsterUiData uiData = CreateMonsterUiData(monster);
                if (uiData != null)
                    result.Add(uiData);
            }

            Debug.Log($"[ArenaTeamSelectionView] Loaded {result.Count} player monsters from InventoryManager.");
            return result;
        }

        private ArenaMonsterUiData CreateMonsterUiData(MonsterInstance monster)
        {
            if (monster == null || monster.MonsterData == null)
                return null;

            if (!includeLockedMonsters && monster.IsLocked)
                return null;

            if (!includePlayerCharacter && monster.IsPlayerCharacter)
                return null;

            string instanceId = string.IsNullOrEmpty(monster.InstanceId) ? monster.MonsterId : monster.InstanceId;
            string displayName = string.IsNullOrEmpty(monster.MonsterName) ? "Unknown Monster" : monster.MonsterName;
            string elementName = monster.MonsterData.Element != null && !string.IsNullOrEmpty(monster.MonsterData.Element.ElementName)
                ? monster.MonsterData.Element.ElementName
                : monster.Element.ToString();

            return new ArenaMonsterUiData(
                instanceId,
                displayName,
                elementName,
                monster.CurrentStars,
                monster.CurrentLevel,
                monster.CurrentEvolutionStage,
                monster.GetCurrentPortrait(),
                monster.MonsterData);
        }

        private void RenderInventory()
        {
            ClearMonsterCards();

            if (inventoryGridParent == null || monsterCardPrefab == null)
            {
                Debug.LogWarning("[ArenaTeamSelectionView] Inventory grid parent or monster card prefab is not assigned.");
                return;
            }

            foreach (ArenaMonsterUiData monster in currentInventory)
            {
                ArenaMonsterSelectionCardView card = Instantiate(monsterCardPrefab, inventoryGridParent);
                card.Bind(monster, IsSelected(monster), ToggleMonsterSelection);
                spawnedMonsterCards.Add(card);
            }
        }

        private void ToggleMonsterSelection(ArenaMonsterUiData monster, ArenaMonsterSelectionCardView card)
        {
            if (monster == null)
                return;

            int existingIndex = selectedMonsters.FindIndex(selected => selected != null && selected.InternalId == monster.InternalId);
            if (existingIndex >= 0)
            {
                selectedMonsters.RemoveAt(existingIndex);
                RefreshSelectionState();
                return;
            }

            if (selectedMonsters.Count >= RequiredTeamSize)
            {
                if (instructionText != null)
                {
                    instructionText.text = "Maximum 4 monsters selected.";
                    instructionText.color = warningColor;
                }

                if (card != null)
                    card.SetSelected(false);

                return;
            }

            selectedMonsters.Add(monster);
            RefreshSelectionState();
        }

        private void RefreshSelectionState()
        {
            RefreshSelectedSlots();
            RefreshMonsterCardStates();
            RefreshBattleButton();
        }

        private void RefreshSelectedSlots()
        {
            for (int i = 0; i < selectedSlots.Count; i++)
            {
                SelectedMonsterSlot slot = selectedSlots[i];
                if (slot == null)
                    continue;

                bool hasMonster = i < selectedMonsters.Count && selectedMonsters[i] != null;

                if (slot.Root != null)
                    slot.Root.SetActive(true);

                if (slot.BackgroundImage != null)
                    slot.BackgroundImage.color = hasMonster ? accentColor : slotColor;

                if (slot.PortraitImage != null)
                {
                    slot.PortraitImage.sprite = hasMonster ? selectedMonsters[i].Portrait : null;
                    slot.PortraitImage.enabled = hasMonster && selectedMonsters[i].Portrait != null;
                    slot.PortraitImage.color = Color.white;
                }

                if (slot.NameText != null)
                {
                    slot.NameText.text = hasMonster ? selectedMonsters[i].DisplayName : $"Slot {i + 1}";
                    slot.NameText.color = hasMonster ? Color.black : textColor;
                }

                if (slot.MetaText != null)
                {
                    slot.MetaText.text = hasMonster
                        ? $"{selectedMonsters[i].Element} | Lv.{selectedMonsters[i].Level} | Evo {selectedMonsters[i].EvolutionStage}"
                        : "Empty";
                    slot.MetaText.color = hasMonster ? Color.black : textColor;
                }
            }
        }

        private void RefreshMonsterCardStates()
        {
            foreach (ArenaMonsterSelectionCardView card in spawnedMonsterCards)
            {
                if (card == null)
                    continue;

                card.SetSelected(IsSelected(card.MonsterData));
            }
        }

        private void RefreshBattleButton()
        {
            bool canBattle = selectedMonsters.Count == RequiredTeamSize;

            if (battleButton != null)
                battleButton.interactable = canBattle;

            if (battleButtonText != null)
            {
                battleButtonText.text = "Battle";
                battleButtonText.color = Color.black;
            }

            if (instructionText != null)
            {
                instructionText.text = canBattle ? "Team ready." : "Select 4 monsters to start.";
                instructionText.color = canBattle ? textColor : warningColor;
            }
        }

        private bool IsSelected(ArenaMonsterUiData monster)
        {
            if (monster == null)
                return false;

            return selectedMonsters.Any(selected => selected != null && selected.InternalId == monster.InternalId);
        }

        private void RequestBattle()
        {
            if (selectedMonsters.Count != RequiredTeamSize)
            {
                RefreshBattleButton();
                return;
            }

            string enemyTeamId = selectedEnemyTeam != null ? selectedEnemyTeam.TeamInternalId : "UnknownEnemyTeam";
            string selectedMonsterIds = string.Join(", ", selectedMonsters.Select(monster => monster.InternalId));

            Debug.Log($"Arena battle requested... EnemyTeam={enemyTeamId}, PlayerTeam=[{selectedMonsterIds}]");

            BattleRequested?.Invoke(selectedEnemyTeam, selectedMonsters.AsReadOnly());

            if (launchArenaSceneOnBattle)
            {
                ArenaBattleLauncher launcher = ResolveBattleLauncher();
                if (launcher == null)
                {
                    Debug.LogError("[ArenaTeamSelectionView] ArenaBattleLauncher is missing. Cannot load ArenaScene.");
                    return;
                }

                launcher.LaunchArenaBattle(selectedEnemyTeam, selectedMonsters.AsReadOnly());
            }
        }

        private ArenaBattleLauncher ResolveBattleLauncher()
        {
            if (battleLauncher != null)
                return battleLauncher;

            battleLauncher = GetComponentInParent<ArenaBattleLauncher>();

            if (battleLauncher == null)
                battleLauncher = FindAnyObjectByType<ArenaBattleLauncher>();

            if (battleLauncher == null)
                battleLauncher = gameObject.AddComponent<ArenaBattleLauncher>();

            return battleLauncher;
        }

        private void SubscribeToInventoryEvents()
        {
            if (isSubscribedToInventoryEvents)
                return;

            InventoryManager.OnInventoryLoaded += HandleInventoryLoaded;
            InventoryManager.OnMonsterAdded += HandleMonsterInventoryChanged;
            InventoryManager.OnMonsterRemoved += HandleMonsterRemoved;
            InventoryManager.OnMonsterEvolved += HandleMonsterInventoryChanged;
            isSubscribedToInventoryEvents = true;
        }

        private void UnsubscribeFromInventoryEvents()
        {
            if (!isSubscribedToInventoryEvents)
                return;

            InventoryManager.OnInventoryLoaded -= HandleInventoryLoaded;
            InventoryManager.OnMonsterAdded -= HandleMonsterInventoryChanged;
            InventoryManager.OnMonsterRemoved -= HandleMonsterRemoved;
            InventoryManager.OnMonsterEvolved -= HandleMonsterInventoryChanged;
            isSubscribedToInventoryEvents = false;
        }

        private void HandleInventoryLoaded()
        {
            RefreshPlayerInventoryIfOpen();
        }

        private void HandleMonsterInventoryChanged(MonsterInstance monster)
        {
            RefreshPlayerInventoryIfOpen();
        }

        private void HandleMonsterRemoved(string monsterInstanceId)
        {
            RefreshPlayerInventoryIfOpen();
        }

        private void RefreshPlayerInventoryIfOpen()
        {
            if (rootObject == null)
                rootObject = gameObject;

            if (!usePlayerInventory || rootObject == null || !rootObject.activeInHierarchy)
                return;

            LoadInventoryForSelection();
            RefreshSelectionState();
        }

        private void ClearMonsterCards()
        {
            for (int i = spawnedMonsterCards.Count - 1; i >= 0; i--)
            {
                if (spawnedMonsterCards[i] != null)
                    Destroy(spawnedMonsterCards[i].gameObject);
            }

            spawnedMonsterCards.Clear();
        }

        private void EnsureMockInventory()
        {
            if (mockInventory.Count > 0)
                return;

            mockInventory.Add(new ArenaMonsterUiData("player_mock_ember_knight", "Ember Knight", "Fire", 4, 30));
            mockInventory.Add(new ArenaMonsterUiData("player_mock_tide_oracle", "Tide Oracle", "Water", 4, 29));
            mockInventory.Add(new ArenaMonsterUiData("player_mock_grove_guardian", "Grove Guardian", "Earth", 4, 31));
            mockInventory.Add(new ArenaMonsterUiData("player_mock_storm_duelist", "Storm Duelist", "Wind", 4, 30));
            mockInventory.Add(new ArenaMonsterUiData("player_mock_dawn_healer", "Dawn Healer", "Light", 5, 34));
            mockInventory.Add(new ArenaMonsterUiData("player_mock_night_reaper", "Night Reaper", "Dark", 5, 34));
        }

        private void ApplyStyle()
        {
            if (backgroundPanel != null)
                backgroundPanel.color = backgroundColor;

            if (battleButton != null && battleButton.image != null)
                battleButton.image.color = accentColor;
        }

        private void SetVisible(bool visible)
        {
            if (rootObject == null)
                rootObject = gameObject;

            if (rootObject != null)
                rootObject.SetActive(visible);
        }

        private void OnValidate()
        {
            if (rootObject == null)
                rootObject = gameObject;

            ApplyStyle();
        }
    }
}
