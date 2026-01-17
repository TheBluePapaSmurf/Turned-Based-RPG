using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Data;
using Soulcast.Combat;
using Soulcast.Inventory;

namespace Soulcast.UI
{
    public class TeamMonsterListView : MonoBehaviour
    {
        [Header("Scroll View References")]
        [SerializeField] private Transform contentContainer;
        [SerializeField] private GameObject monsterListItemPrefab;
        
        [Header("Filter Settings")]
        [SerializeField] private TMPro.TMP_Dropdown elementFilterDropdown;
        [SerializeField] private TMPro.TMP_Dropdown rarityFilterDropdown;
        [SerializeField] private UnityEngine.UI.Toggle sortByLevelToggle;
        
        private List<GameObject> spawnedItems = new List<GameObject>();
        private List<MonsterInstance> allMonsters = new List<MonsterInstance>();
        private ElementType currentElementFilter = ElementType.Neutral;
        private int currentRarityFilter = 0;
        private bool sortByLevel = false;
        
        private void OnEnable()
        {
            if (InventoryManager.Instance != null)
            {
                RefreshMonsterList();
            }
            
            SetupFilters();
        }
        
        private void SetupFilters()
        {
            if (elementFilterDropdown != null)
            {
                elementFilterDropdown.onValueChanged.RemoveAllListeners();
                elementFilterDropdown.onValueChanged.AddListener(OnElementFilterChanged);
            }
            
            if (rarityFilterDropdown != null)
            {
                rarityFilterDropdown.onValueChanged.RemoveAllListeners();
                rarityFilterDropdown.onValueChanged.AddListener(OnRarityFilterChanged);
            }
            
            if (sortByLevelToggle != null)
            {
                sortByLevelToggle.onValueChanged.RemoveAllListeners();
                sortByLevelToggle.onValueChanged.AddListener(OnSortByLevelChanged);
            }
        }
        
        public void RefreshMonsterList()
        {
            ClearList();
            
            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning("[TeamMonsterListView] InventoryManager is null!");
                return;
            }
            
            allMonsters = InventoryManager.Instance.GetAllMonsters();
            
            if (allMonsters == null || allMonsters.Count == 0)
            {
                Debug.Log("[TeamMonsterListView] No monsters to display.");
                return;
            }
            
            var filteredMonsters = ApplyFilters(allMonsters);
            SpawnMonsterItems(filteredMonsters);
        }
        
        private List<MonsterInstance> ApplyFilters(List<MonsterInstance> monsters)
        {
            var filtered = new List<MonsterInstance>(monsters);
            
            if (TeamCompositionManager.Instance != null)
            {
                filtered = filtered.Where(m => !TeamCompositionManager.Instance.IsMonsterInTeam(m)).ToList();
            }
            
            if (currentElementFilter != ElementType.Neutral)
            {
                filtered = filtered.Where(m => m.Element == currentElementFilter).ToList();
            }
            
            if (currentRarityFilter > 0)
            {
                filtered = filtered.Where(m => m.CurrentStars == currentRarityFilter).ToList();
            }
            
            if (sortByLevel)
            {
                filtered = filtered.OrderByDescending(m => m.CurrentLevel).ToList();
            }
            else
            {
                filtered = filtered.OrderByDescending(m => m.CurrentStars)
                    .ThenByDescending(m => m.CurrentLevel)
                    .ToList();
            }
            
            return filtered;
        }
        
        private void SpawnMonsterItems(List<MonsterInstance> monsters)
        {
            if (monsterListItemPrefab == null || contentContainer == null)
            {
                Debug.LogWarning("[TeamMonsterListView] Monster list item prefab or content container is not assigned!");
                return;
            }
            
            foreach (var monster in monsters)
            {
                GameObject itemObj = Instantiate(monsterListItemPrefab, contentContainer);
                TeamMonsterListItem listItem = itemObj.GetComponent<TeamMonsterListItem>();
                
                if (listItem != null)
                {
                    listItem.Setup(monster, OnMonsterClicked);
                }
                
                spawnedItems.Add(itemObj);
            }
        }
        
        private void OnMonsterClicked(MonsterInstance monster)
        {
            if (monster == null) return;
            
            if (TeamCompositionManager.Instance != null)
            {
                TeamCompositionManager.Instance.AddMonsterToTeam(monster);
                RefreshMonsterList();
            }
        }
        
        private void ClearList()
        {
            foreach (var item in spawnedItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }
            
            spawnedItems.Clear();
        }
        
        private void OnElementFilterChanged(int index)
        {
            currentElementFilter = (ElementType)index;
            RefreshMonsterList();
        }
        
        private void OnRarityFilterChanged(int index)
        {
            currentRarityFilter = index;
            RefreshMonsterList();
        }
        
        private void OnSortByLevelChanged(bool value)
        {
            sortByLevel = value;
            RefreshMonsterList();
        }
        
        private void OnDisable()
        {
            ClearList();
        }
    }
}
