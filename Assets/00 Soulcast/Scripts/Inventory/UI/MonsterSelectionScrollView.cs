using UnityEngine;
using System.Collections.Generic;
using System;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class MonsterSelectionScrollView : MonoBehaviour
    {
        public event Action<MonsterInstance> OnMonsterSelected;

        [Header("Scroll View References")]
        [SerializeField] private Transform contentContainer;
        [SerializeField] private GameObject monsterItemPrefab;

        [Header("Settings")]
        [SerializeField] private bool autoRefreshOnEnable = true;

        private List<GameObject> spawnedMonsterItems = new List<GameObject>();
        private MonsterInstance currentlySelectedMonster;

        private void OnEnable()
        {
            if (autoRefreshOnEnable)
            {
                RefreshMonsterList();
            }
        }

        public void RefreshMonsterList()
        {
            ClearMonsterList();

            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning("[MonsterSelectionScrollView] InventoryManager is null!");
                return;
            }

            var allMonsters = InventoryManager.Instance.GetAllMonsters();
            
            if (allMonsters == null || allMonsters.Count == 0)
            {
                Debug.Log("[MonsterSelectionScrollView] No monsters to display.");
                return;
            }

            SpawnMonsterItems(allMonsters);

            if (currentlySelectedMonster == null && allMonsters.Count > 0)
            {
                SelectMonster(allMonsters[0]);
            }
            else if (currentlySelectedMonster != null)
            {
                SelectMonster(currentlySelectedMonster);
            }
        }

        private void SpawnMonsterItems(List<MonsterInstance> monsters)
        {
            if (monsterItemPrefab == null || contentContainer == null)
            {
                Debug.LogWarning("[MonsterSelectionScrollView] MonsterItemPrefab or ContentContainer is not assigned!");
                return;
            }

            foreach (var monster in monsters)
            {
                GameObject itemObj = Instantiate(monsterItemPrefab, contentContainer);
                MonsterItem monsterItem = itemObj.GetComponent<MonsterItem>();

                if (monsterItem != null)
                {
                    monsterItem.Setup(monster);
                    
                    MonsterSelectionItem selectionItem = itemObj.GetComponent<MonsterSelectionItem>();
                    if (selectionItem == null)
                    {
                        selectionItem = itemObj.AddComponent<MonsterSelectionItem>();
                    }
                    
                    selectionItem.Initialize(monster, this);
                }

                spawnedMonsterItems.Add(itemObj);
            }
        }

        private void ClearMonsterList()
        {
            foreach (var item in spawnedMonsterItems)
            {
                if (item != null)
                {
                    Destroy(item);
                }
            }

            spawnedMonsterItems.Clear();
        }

        public void SelectMonster(MonsterInstance monster)
        {
            if (monster == null) return;

            currentlySelectedMonster = monster;

            UpdateSelectionVisuals();

            OnMonsterSelected?.Invoke(monster);
        }

        public void SelectMonsterSilently(MonsterInstance monster)
        {
            if (monster == null) return;

            currentlySelectedMonster = monster;

            UpdateSelectionVisuals();
        }

        private void UpdateSelectionVisuals()
        {
            foreach (var itemObj in spawnedMonsterItems)
            {
                if (itemObj == null) continue;

                MonsterSelectionItem selectionItem = itemObj.GetComponent<MonsterSelectionItem>();
                if (selectionItem != null)
                {
                    bool isSelected = selectionItem.MonsterInstance == currentlySelectedMonster;
                    selectionItem.SetSelected(isSelected);
                }
            }
        }

        public MonsterInstance GetCurrentlySelectedMonster()
        {
            return currentlySelectedMonster;
        }

        private void OnDisable()
        {
            ClearMonsterList();
        }
    }
}
