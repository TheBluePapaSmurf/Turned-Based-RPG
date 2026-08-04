using System;
using System.Collections.Generic;
using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class RuneMonsterStripUI : MonoBehaviour
    {
        private const string EmptyInventoryLabel = "No monsters in inventory";

        public event Action<MonsterInstance> OnMonsterSelected;

        [Header("Inventory")]
        [SerializeField] private Transform itemContainer;
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private RuneMonsterStripItemUI itemPrefab;
        [SerializeField] private TextMeshProUGUI emptyText;

        private readonly List<RuneMonsterStripItemUI> _spawnedItems = new List<RuneMonsterStripItemUI>();
        private MonsterInstance _selectedMonster;

        private void OnDestroy()
        {
            ClearItems();
        }

        public void Refresh(MonsterInstance selectedMonster)
        {
            _selectedMonster = selectedMonster;
            ClearItems();

            if (InventoryManager.Instance == null)
            {
                SetEmptyState(true);
                return;
            }

            List<MonsterInstance> monsters = InventoryManager.Instance.GetAllMonsters();
            SetEmptyState(monsters.Count == 0);

            for (int i = 0; i < monsters.Count; i++)
            {
                CreateItem(monsters[i]);
            }

            if (scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                scrollRect.horizontalNormalizedPosition = 0f;
            }
        }

        public void SetSelectedMonster(MonsterInstance selectedMonster)
        {
            _selectedMonster = selectedMonster;

            for (int i = 0; i < _spawnedItems.Count; i++)
            {
                RuneMonsterStripItemUI item = _spawnedItems[i];
                if (item != null)
                {
                    item.SetSelected(item.Monster != null && _selectedMonster != null && item.Monster.InstanceId == _selectedMonster.InstanceId);
                }
            }
        }

        private void CreateItem(MonsterInstance monster)
        {
            if (itemPrefab == null || itemContainer == null)
            {
                Debug.LogWarning("[RuneMonsterStripUI] Item prefab or container is not assigned.");
                return;
            }

            RuneMonsterStripItemUI item = Instantiate(itemPrefab, itemContainer);
            item.gameObject.SetActive(true);
            item.Setup(monster, _selectedMonster != null && monster.InstanceId == _selectedMonster.InstanceId);
            item.OnClicked += HandleItemClicked;
            _spawnedItems.Add(item);
        }

        private void HandleItemClicked(RuneMonsterStripItemUI item)
        {
            if (item == null || item.Monster == null)
            {
                return;
            }

            SetSelectedMonster(item.Monster);
            OnMonsterSelected?.Invoke(item.Monster);
        }

        private void ClearItems()
        {
            for (int i = 0; i < _spawnedItems.Count; i++)
            {
                RuneMonsterStripItemUI item = _spawnedItems[i];
                if (item != null)
                {
                    item.OnClicked -= HandleItemClicked;
                    Destroy(item.gameObject);
                }
            }

            _spawnedItems.Clear();
        }

        private void SetEmptyState(bool empty)
        {
            if (emptyText != null)
            {
                emptyText.gameObject.SetActive(empty);
                emptyText.text = EmptyInventoryLabel;
            }
        }
    }
}
