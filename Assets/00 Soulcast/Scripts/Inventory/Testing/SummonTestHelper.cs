using UnityEngine;
using System.Collections.Generic;

namespace Soulcast.Inventory.Testing
{
    public class SummonTestHelper : MonoBehaviour
    {
        [Header("Test Soul Stones")]
        [SerializeField] private List<SoulStoneTestEntry> testEntries = new List<SoulStoneTestEntry>();

        [ContextMenu("Add All Soul Stones")]
        private void AddAllSoulStones()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager not found!");
                return;
            }

            foreach (var entry in testEntries)
            {
                if (entry.soulStone != null)
                {
                    InventoryManager.Instance.AddSoulStone(entry.soulStone, entry.amountToAdd);
                    Debug.Log($"Added {entry.amountToAdd}x {entry.soulStone.StoneName}");
                }
            }
        }

        [ContextMenu("Clear All Soul Stones")]
        private void ClearAllSoulStones()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("InventoryManager not found!");
                return;
            }

            var allStones = InventoryManager.Instance.GetAllSoulStones();
            foreach (var (stone, count) in allStones)
            {
                if (count > 0)
                {
                    InventoryManager.Instance.SpendSoulStone(stone, count);
                    Debug.Log($"Cleared {count}x {stone.StoneName}");
                }
            }
        }

        [ContextMenu("Test First Summon")]
        private void TestFirstSummon()
        {
            if (testEntries.Count == 0 || testEntries[0].soulStone == null)
            {
                Debug.LogWarning("No soul stones configured for testing!");
                return;
            }

            TestSummon(testEntries[0].soulStone);
        }

        private void TestSummon(SoulStoneData soulStone)
        {
            if (SummonSystem.Instance == null)
            {
                Debug.LogError("SummonSystem not found!");
                return;
            }

            var reward = SummonSystem.Instance.SummonMonster(soulStone);
            if (reward != null)
            {
                if (reward.RewardType == SummonRewardType.Monster)
                {
                    Debug.Log($"✨ Test Summon Success! Got Monster: {reward.Monster.MonsterName} ({reward.Monster.CurrentStars}★)");
                }
                else
                {
                    Debug.Log($"✨ Test Summon Success! Got Fragments: {reward.FragmentMonsterData.MonsterName} x{reward.FragmentAmount} ({reward.FragmentStars}★)");
                }
            }
            else
            {
                Debug.LogWarning("Test summon failed!");
            }
        }
    }

    [System.Serializable]
    public class SoulStoneTestEntry
    {
        public SoulStoneData soulStone;
        public int amountToAdd = 10;
    }
}
