using UnityEngine;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class MonsterSelectionDebugger : MonoBehaviour
    {
        [Header("Debug Settings")]
        [SerializeField] private bool enableDebugLogs = true;

        private void Start()
        {
            if (!enableDebugLogs) return;

            MonsterSelectionScrollView scrollView = GetComponentInChildren<MonsterSelectionScrollView>();
            MonsterHeaderDisplay headerDisplay = GetComponentInChildren<MonsterHeaderDisplay>();
            RunePanelMonsterSelector selector = GetComponent<RunePanelMonsterSelector>();

            Debug.Log($"[MonsterSelectionDebugger] Components found:");
            Debug.Log($"  - ScrollView: {scrollView != null}");
            Debug.Log($"  - HeaderDisplay: {headerDisplay != null}");
            Debug.Log($"  - Selector: {selector != null}");

            if (scrollView != null)
            {
                scrollView.OnMonsterSelected += OnMonsterSelectedDebug;
            }

            if (InventoryManager.Instance != null)
            {
                var monsters = InventoryManager.Instance.GetAllMonsters();
                Debug.Log($"[MonsterSelectionDebugger] Total monsters in inventory: {monsters?.Count ?? 0}");
            }
            else
            {
                Debug.LogWarning("[MonsterSelectionDebugger] InventoryManager.Instance is null!");
            }
        }

        private void OnMonsterSelectedDebug(MonsterInstance monster)
        {
            if (!enableDebugLogs) return;

            if (monster != null)
            {
                Debug.Log($"[MonsterSelectionDebugger] Monster selected: {monster.MonsterData.MonsterName} (Lv.{monster.CurrentLevel}, {monster.CurrentStars}*)");
            }
            else
            {
                Debug.LogWarning("[MonsterSelectionDebugger] Monster selected but instance is null!");
            }
        }

        private void OnDestroy()
        {
            MonsterSelectionScrollView scrollView = GetComponentInChildren<MonsterSelectionScrollView>();
            if (scrollView != null)
            {
                scrollView.OnMonsterSelected -= OnMonsterSelectedDebug;
            }
        }
    }
}
