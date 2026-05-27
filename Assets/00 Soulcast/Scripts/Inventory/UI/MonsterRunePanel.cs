using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    [Obsolete("Replaced by new RuneInventoryPanelUI.")]
    public class MonsterRunePanel : MonoBehaviour
    {
        public event Action<int> OnRuneSlotClicked;

        [Header("Monster Rune Slots (6)")]
        [SerializeField] private MonsterRuneSlot[] runeSlots = new MonsterRuneSlot[6];

        [Header("Set Bonus Display")]
        [SerializeField] private TextMeshProUGUI setBonusText;
        [SerializeField] private Image setBonusIcon;

        [Header("Filters")]
        [SerializeField] private RuneSlotFilter slotFilter;
        [SerializeField] private RuneSetTypeFilter setTypeFilter;

        [Header("Rune Grid")]
        [SerializeField] private Transform runeGridContent;
        [SerializeField] private GameObject runeItemPrefab;
        [SerializeField] private ScrollRect runeGridScrollRect;

        [Header("Storage Info")]
        [SerializeField] private TextMeshProUGUI storageCountText;

        [Header("Management Buttons")]
        [SerializeField] private Button disassembleButton;
        [SerializeField] private Button autoEquipButton;

        private MonsterInstance currentMonster;
        private List<GameObject> spawnedRuneItems = new List<GameObject>();
        private RuneSlot? currentSlotFilter = null;
        private RuneSetType? currentSetTypeFilter = null;

        private void Awake()
        {
            InitializeRuneSlots();
            InitializeFilters();
            InitializeButtons();
        }

        private void OnEnable()
        {
            InventoryManager.OnRuneRemoved += HandleRuneRemoved;
        }

        private void OnDisable()
        {
            InventoryManager.OnRuneRemoved -= HandleRuneRemoved;
        }

        private void HandleRuneRemoved(string runeInstanceId)
        {
            if (currentMonster != null)
            {
                UpdateRuneGrid();
                UpdateStorageCount();
                UpdateSetTypeFilterCounts();
            }
        }

        private void InitializeRuneSlots()
        {
            for (int i = 0; i < runeSlots.Length; i++)
            {
                if (runeSlots[i] != null)
                {
                    int slotIndex = i;
                    runeSlots[i].OnSlotClicked += () => HandleSlotClicked(slotIndex);
                    
                    runeSlots[i].SetDragPreviewPrefab(runeItemPrefab);
                }
            }
        }

        private void InitializeFilters()
        {
            if (slotFilter != null)
            {
                slotFilter.OnSlotFilterChanged += OnSlotFilterChanged;
            }

            if (setTypeFilter != null)
            {
                Dictionary<RuneSetType, int> initialCounts = CalculateRuneSetCounts();
                setTypeFilter.Initialize(initialCounts);
                setTypeFilter.OnSetTypeFilterChanged += OnSetTypeFilterChanged;
            }
        }

        private void InitializeButtons()
        {
            if (disassembleButton != null)
            {
                disassembleButton.onClick.AddListener(OnDisassembleClicked);
            }

            if (autoEquipButton != null)
            {
                autoEquipButton.onClick.AddListener(OnAutoEquipClicked);
            }
        }

        public void UpdateRunes(MonsterInstance monster)
        {
            currentMonster = monster;

            if (monster == null)
            {
                ClearRunes();
                return;
            }

            UpdateMonsterRuneSlots(monster);
            UpdateSetBonus(monster);
            UpdateRuneGrid();
            UpdateStorageCount();
            UpdateSetTypeFilterCounts();
        }

        private void UpdateMonsterRuneSlots(MonsterInstance monster)
        {
            var equippedRunes = monster.EquippedRunes;

            for (int i = 0; i < runeSlots.Length; i++)
            {
                if (runeSlots[i] != null)
                {
                    RuneData rune = i < equippedRunes.Length ? equippedRunes[i] : null;
                    runeSlots[i].SetRune(rune, i + 1);
                }
            }
        }

        private void UpdateRuneGrid()
        {
            ClearRuneGrid();

            var filteredRunes = GetFilteredRunes();
            SpawnRuneItems(filteredRunes);
        }

        private List<RuneData> GetFilteredRunes()
        {
            if (InventoryManager.Instance == null)
            {
                return new List<RuneData>();
            }

            var allRunesWithIds = InventoryManager.Instance.GetAllRunesWithInstanceIds();
            var filteredList = new List<RuneData>();

            foreach (var kvp in allRunesWithIds)
            {
                RuneData rune = kvp.Value;
                
                if (IsRuneEquipped(rune))
                {
                    continue;
                }
                
                if (currentSlotFilter.HasValue && rune.Slot != currentSlotFilter.Value)
                {
                    continue;
                }

                if (currentSetTypeFilter.HasValue && rune.SetType != currentSetTypeFilter.Value)
                {
                    continue;
                }

                filteredList.Add(rune);
            }

            return filteredList.OrderByDescending(r => r.Rarity)
                              .ThenByDescending(r => r.Level)
                              .ThenBy(r => r.Slot)
                              .ToList();
        }

        private void SpawnRuneItems(List<RuneData> runes)
        {
            if (runeItemPrefab == null || runeGridContent == null)
            {
                Debug.LogWarning("RuneItemPrefab or runeGridContent is not assigned!");
                return;
            }

            var allRunesWithIds = InventoryManager.Instance?.GetAllRunesWithInstanceIds() 
                                 ?? new Dictionary<string, RuneData>();

            foreach (var rune in runes)
            {
                string instanceId = GetInstanceIdForRune(rune, allRunesWithIds);

                GameObject runeItemObj = Instantiate(runeItemPrefab, runeGridContent);
                RuneItem runeItem = runeItemObj.GetComponent<RuneItem>();

                if (runeItem != null)
                {
                    runeItem.Setup(rune, instanceId);
                    
                    if (runeItemObj.GetComponent<RuneItemEquipInteraction>() == null)
                    {
                        runeItemObj.AddComponent<RuneItemEquipInteraction>();
                    }

                    if (runeItemObj.GetComponent<CanvasGroup>() == null)
                    {
                        runeItemObj.AddComponent<CanvasGroup>();
                    }
                }
                else
                {
                    Debug.LogError("[MonsterRunePanel] RuneItemPrefab missing RuneItem component!");
                }

                spawnedRuneItems.Add(runeItemObj);
            }
        }

        private string GetInstanceIdForRune(RuneData rune, Dictionary<string, RuneData> allRunesWithIds)
        {
            foreach (var kvp in allRunesWithIds)
            {
                if (kvp.Value == rune)
                {
                    return kvp.Key;
                }
            }
            return string.Empty;
        }

        private bool IsRuneEquipped(RuneData rune)
        {
            if (rune == null)
            {
                return false;
            }

            if (InventoryManager.Instance == null)
            {
                return false;
            }

            var allMonsters = InventoryManager.Instance.GetAllMonsters();
            if (allMonsters == null)
            {
                return false;
            }

            foreach (var monster in allMonsters)
            {
                if (monster == null || monster.EquippedRunes == null)
                {
                    continue;
                }

                foreach (var equippedRune in monster.EquippedRunes)
                {
                    if (equippedRune == rune)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void ClearRuneGrid()
        {
            foreach (var item in spawnedRuneItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }

            spawnedRuneItems.Clear();
        }

        private void UpdateStorageCount()
        {
            if (storageCountText == null) return;

            if (InventoryManager.Instance == null)
            {
                storageCountText.text = "0/210";
                return;
            }

            var allRunes = InventoryManager.Instance.GetAllRunes();
            int unequippedCount = allRunes.Count(rune => !IsRuneEquipped(rune));
            int maxCount = 210;

            storageCountText.text = $"{unequippedCount}/{maxCount}";
        }

        private void UpdateSetTypeFilterCounts()
        {
            if (setTypeFilter == null) return;

            Dictionary<RuneSetType, int> counts = CalculateRuneSetCounts();
            setTypeFilter.UpdateCounts(counts);
        }

        private Dictionary<RuneSetType, int> CalculateRuneSetCounts()
        {
            Dictionary<RuneSetType, int> counts = new Dictionary<RuneSetType, int>();

            if (InventoryManager.Instance == null)
            {
                return counts;
            }

            var allRunes = InventoryManager.Instance.GetAllRunes();

            foreach (var rune in allRunes)
            {
                if (rune != null && !IsRuneEquipped(rune))
                {
                    if (!counts.ContainsKey(rune.SetType))
                    {
                        counts[rune.SetType] = 0;
                    }
                    counts[rune.SetType]++;
                }
            }

            return counts;
        }

        private void UpdateSetBonus(MonsterInstance monster)
        {
            if (setBonusText == null) return;

            var setInfo = CalculateSetBonus(monster.EquippedRunes);

            if (string.IsNullOrEmpty(setInfo))
            {
                setBonusText.text = "No Set Bonus";
                if (setBonusIcon != null) setBonusIcon.enabled = false;
            }
            else
            {
                setBonusText.text = setInfo;
                if (setBonusIcon != null) setBonusIcon.enabled = true;
            }
        }

        private string CalculateSetBonus(RuneData[] runes)
        {
            if (runes == null || runes.Length == 0)
                return "";

            var setCount = new System.Collections.Generic.Dictionary<RuneSetType, int>();

            foreach (var rune in runes)
            {
                if (rune != null)
                {
                    if (!setCount.ContainsKey(rune.SetType))
                        setCount[rune.SetType] = 0;
                    
                    setCount[rune.SetType]++;
                }
            }

            string bonusText = "";

            foreach (var kvp in setCount)
            {
                RuneSetType set = kvp.Key;
                int count = kvp.Value;
                int required = GetSetRequirement(set);

                if (count >= required)
                {
                    int completeSets = count / required;
                    string setName = GetSetName(set);
                    string setBonusDesc = GetSetBonusDescription(set);
                    
                    if (completeSets > 1)
                        bonusText += $"{setName} x{completeSets}: {setBonusDesc}\n";
                    else
                        bonusText += $"{setName}: {setBonusDesc}\n";
                }
            }

            return bonusText.TrimEnd();
        }

        private int GetSetRequirement(RuneSetType set)
        {
            return set switch
            {
                RuneSetType.Fatal or RuneSetType.Swift or RuneSetType.Violent or RuneSetType.Rage or RuneSetType.Despair or RuneSetType.Vampire or RuneSetType.Will => 4,
                _ => 2
            };
        }

        private string GetSetName(RuneSetType set)
        {
            return set.ToString();
        }

        private string GetSetBonusDescription(RuneSetType set)
        {
            return set switch
            {
                RuneSetType.Fatal => "ATK +30%",
                RuneSetType.Swift => "SPD +25%",
                RuneSetType.Rage => "CRI Dmg +40%",
                RuneSetType.Violent => "22% chance extra turn",
                RuneSetType.Despair => "25% chance to stun",
                RuneSetType.Vampire => "35% lifesteal",
                RuneSetType.Will => "Immunity 1 turn",
                RuneSetType.Energy => "HP +15%",
                RuneSetType.Guard => "DEF +15%",
                RuneSetType.Blade => "CRI Rate +12%",
                RuneSetType.Focus => "Accuracy +20%",
                RuneSetType.Endure => "Resistance +20%",
                RuneSetType.Shield => "Shield 15% HP",
                RuneSetType.Revenge => "22% counter chance",
                RuneSetType.Nemesis => "ATB +4% per hit",
                RuneSetType.Destroy => "Max HP -30% damage",
                RuneSetType.Fight => "ATK +8%",
                RuneSetType.Determination => "DEF +8%",
                RuneSetType.Enhance => "HP +8%",
                RuneSetType.Accuracy => "Accuracy +10%",
                RuneSetType.Tolerance => "Resistance +10%",
                _ => "Unknown bonus"
            };
        }

        private void ClearRunes()
        {
            foreach (var slot in runeSlots)
            {
                if (slot != null)
                    slot.SetRune(null, 0);
            }

            if (setBonusText != null)
                setBonusText.text = "No Set Bonus";

            ClearRuneGrid();
        }

        private void OnSlotFilterChanged(RuneSlot? slot)
        {
            currentSlotFilter = slot;
            UpdateRuneGrid();
        }

        private void OnSetTypeFilterChanged(RuneSetType? setType)
        {
            currentSetTypeFilter = setType;
            UpdateRuneGrid();
        }

        private void OnDisassembleClicked()
        {
            Debug.Log("Disassemble button clicked - functionality to be implemented");
        }

        private void OnAutoEquipClicked()
        {
            Debug.Log("Auto Equip button clicked - functionality to be implemented");
        }

        private void HandleSlotClicked(int slotIndex)
        {
            OnRuneSlotClicked?.Invoke(slotIndex);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < runeSlots.Length; i++)
            {
                if (runeSlots[i] != null)
                {
                    int slotIndex = i;
                    runeSlots[i].OnSlotClicked -= () => HandleSlotClicked(slotIndex);
                }
            }

            if (slotFilter != null)
            {
                slotFilter.OnSlotFilterChanged -= OnSlotFilterChanged;
            }

            if (setTypeFilter != null)
            {
                setTypeFilter.OnSetTypeFilterChanged -= OnSetTypeFilterChanged;
            }

            if (disassembleButton != null)
            {
                disassembleButton.onClick.RemoveListener(OnDisassembleClicked);
            }

            if (autoEquipButton != null)
            {
                autoEquipButton.onClick.RemoveListener(OnAutoEquipClicked);
            }

            ClearRuneGrid();
        }
    }
}
