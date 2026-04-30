using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class MonsterBookUI : MonoBehaviour
    {
        [Header("Panel References")]
        [SerializeField] private GameObject mainPanel;

        [Header("Element Filter Tabs")]
        [SerializeField] private Button allElementsButton;
        [SerializeField] private Button fireButton;
        [SerializeField] private Button waterButton;
        [SerializeField] private Button windButton;
        [SerializeField] private Button lightButton;
        [SerializeField] private Button darkButton;

        [Header("Monster Grid")]
        [SerializeField] private Transform monsterGridContainer;
        [SerializeField] private GameObject monsterBookItemPrefab;

        [Header("Monster Preview")]
        [SerializeField] private MonsterPreviewUI monsterPreviewUI;

        private List<GameObject> monsterBookItems = new List<GameObject>();
        private MonsterData selectedMonsterData;
        private ElementType currentFilter = ElementType.Neutral;

        private void Awake()
        {
            SetupButtons();
        }

        private void OnEnable()
        {
            RefreshMonsterBook();
            SubscribeToEvents();
        }

        private void OnDisable()
        {
            UnsubscribeFromEvents();
        }

        private void SetupButtons()
        {
            if (allElementsButton != null)
                allElementsButton.onClick.AddListener(() => FilterByElement(ElementType.Neutral));

            if (fireButton != null)
                fireButton.onClick.AddListener(() => FilterByElement(ElementType.Fire));

            if (waterButton != null)
                waterButton.onClick.AddListener(() => FilterByElement(ElementType.Water));

            if (windButton != null)
                windButton.onClick.AddListener(() => FilterByElement(ElementType.Earth));

            if (lightButton != null)
                lightButton.onClick.AddListener(() => FilterByElement(ElementType.Light));

            if (darkButton != null)
                darkButton.onClick.AddListener(() => FilterByElement(ElementType.Dark));
        }

        private void SubscribeToEvents()
        {
            InventoryManager.OnSoulFragmentsChanged += OnFragmentsChanged;
            InventoryManager.OnMonsterAdded += OnMonsterAdded;
        }

        private void UnsubscribeFromEvents()
        {
            InventoryManager.OnSoulFragmentsChanged -= OnFragmentsChanged;
            InventoryManager.OnMonsterAdded -= OnMonsterAdded;
        }

        public void RefreshMonsterBook()
        {
            if (InventoryManager.Instance == null || InventoryManager.Instance.MonsterDatabase == null)
            {
                Debug.LogWarning("[MonsterBookUI] InventoryManager or MonsterDatabase not found!");
                return;
            }

            ClearMonsterGrid();

            IReadOnlyList<MonsterData> allMonsters = InventoryManager.Instance.MonsterDatabase.AllMonsters;

            var filteredMonsters = currentFilter == ElementType.Neutral 
                ? allMonsters 
                : allMonsters.Where(m => m.Element?.ElementType == currentFilter).ToList();

            var sortedMonsters = filteredMonsters
                .OrderByDescending(m => m.BaseStars)
                .ThenBy(m => m.Element?.ElementType)
                .ThenBy(m => m.MonsterName)
                .ToList();

            foreach (var monsterData in sortedMonsters)
            {
                CreateMonsterBookItem(monsterData);
            }

            Debug.Log($"[MonsterBookUI] Displaying {sortedMonsters.Count} monsters");
        }

        private void CreateMonsterBookItem(MonsterData monsterData)
        {
            if (monsterBookItemPrefab == null || monsterGridContainer == null)
            {
                Debug.LogWarning("[MonsterBookUI] Monster book item prefab or container not assigned!");
                return;
            }

            GameObject itemObj = Instantiate(monsterBookItemPrefab, monsterGridContainer);
            monsterBookItems.Add(itemObj);

            MonsterBookItem bookItem = itemObj.GetComponent<MonsterBookItem>();
            if (bookItem != null)
            {
                bool isOwned = IsMonsterOwned(monsterData.MonsterId);
                int fragmentCount = InventoryManager.Instance.GetSoulFragments(monsterData.MonsterId);

                bookItem.Setup(monsterData, isOwned, fragmentCount);

                Button button = itemObj.GetComponent<Button>();
                if (button != null)
                {
                    button.onClick.RemoveAllListeners();
                    button.onClick.AddListener(() => SelectMonster(monsterData));
                }
            }
        }

        private void ClearMonsterGrid()
        {
            foreach (var item in monsterBookItems)
            {
                if (item != null)
                    Destroy(item);
            }
            monsterBookItems.Clear();
        }

        private bool IsMonsterOwned(string monsterId)
        {
            if (InventoryManager.Instance == null)
                return false;

            var allMonsters = InventoryManager.Instance.GetAllMonsters();
            return allMonsters.Any(m => m.MonsterId == monsterId);
        }

        public void SelectMonster(MonsterData monsterData)
        {
            if (monsterData == null)
                return;

            selectedMonsterData = monsterData;

            if (monsterPreviewUI != null)
                monsterPreviewUI.Show(monsterData);

            Debug.Log($"[MonsterBookUI] Selected monster: {monsterData.MonsterName}");
        }

        private int GetFragmentCostForStars(int stars)
        {
            switch (stars)
            {
                case 1: return 30;
                case 2: return 50;
                case 3: return 80;
                case 4: return 120;
                case 5: return 200;
                default: return 30;
            }
        }

        public void FilterByElement(ElementType elementType)
        {
            currentFilter = elementType;
            RefreshMonsterBook();
            Debug.Log($"[MonsterBookUI] Filtered by element: {elementType}");
        }

        private void OnFragmentsChanged(string monsterId, int newAmount)
        {
            RefreshMonsterBookItemFragments(monsterId, newAmount);
        }

        private void OnMonsterAdded(MonsterInstance monster)
        {
            RefreshMonsterBook();
        }

        private void RefreshMonsterBookItemFragments(string monsterId, int fragmentCount)
        {
            foreach (var itemObj in monsterBookItems)
            {
                MonsterBookItem bookItem = itemObj.GetComponent<MonsterBookItem>();
                if (bookItem != null && bookItem.GetMonsterId() == monsterId)
                {
                    bool isOwned = IsMonsterOwned(monsterId);
                    bookItem.UpdateFragments(fragmentCount, isOwned);
                }
            }
        }

        public void Show()
        {
            if (mainPanel != null)
                mainPanel.SetActive(true);

            RefreshMonsterBook();
        }

        public void Hide()
        {
            if (mainPanel != null)
                mainPanel.SetActive(false);
        }

        private void OnDestroy()
        {
            if (allElementsButton != null)
                allElementsButton.onClick.RemoveAllListeners();

            if (fireButton != null)
                fireButton.onClick.RemoveAllListeners();

            if (waterButton != null)
                waterButton.onClick.RemoveAllListeners();

            if (windButton != null)
                windButton.onClick.RemoveAllListeners();

            if (lightButton != null)
                lightButton.onClick.RemoveAllListeners();

            if (darkButton != null)
                darkButton.onClick.RemoveAllListeners();
        }
    }
}
