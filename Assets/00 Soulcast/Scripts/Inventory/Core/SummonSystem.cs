using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory
{
    public class SummonSystem : MonoBehaviour
    {
        private static SummonSystem instance;
        public static SummonSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<SummonSystem>();
                    if (instance == null)
                    {
                        GameObject summonObject = new GameObject("SummonSystem");
                        instance = summonObject.AddComponent<SummonSystem>();
                    }
                }
                return instance;
            }
        }

        public static event Action<MonsterInstance, SoulStoneData> OnMonsterSummoned;
        public static event Action<SoulStoneData, string> OnSummonFailed;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public MonsterInstance SummonMonster(SoulStoneData soulStone)
        {
            if (soulStone == null)
            {
                Debug.LogError("[SummonSystem] Soul Stone is null!");
                OnSummonFailed?.Invoke(null, "Soul Stone niet geselecteerd");
                return null;
            }

            if (InventoryManager.Instance == null)
            {
                Debug.LogError("[SummonSystem] InventoryManager not found!");
                OnSummonFailed?.Invoke(soulStone, "InventoryManager niet gevonden");
                return null;
            }

            if (InventoryManager.Instance.MonsterDatabase == null)
            {
                Debug.LogError("[SummonSystem] MonsterDatabase not assigned in InventoryManager!");
                OnSummonFailed?.Invoke(soulStone, "MonsterDatabase niet ingesteld");
                return null;
            }

            int soulCoinCost = soulStone.SummonCost;

            if (!InventoryManager.Instance.HasSoulStone(soulStone, 1))
            {
                string errorMessage = $"Je hebt geen {soulStone.StoneName}";
                Debug.LogWarning($"[SummonSystem] {errorMessage}");
                OnSummonFailed?.Invoke(soulStone, errorMessage);
                return null;
            }

            if (!InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, soulCoinCost))
            {
                int currentCoins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
                string errorMessage = $"Niet genoeg Soul Coins. Je hebt: {currentCoins}, Nodig: {soulCoinCost}";
                Debug.LogWarning($"[SummonSystem] {errorMessage}");
                OnSummonFailed?.Invoke(soulStone, errorMessage);
                return null;
            }

            int targetStars = soulStone.GetRandomStars();

            List<MonsterData> availableMonsters = InventoryManager.Instance.MonsterDatabase
                .GetMonstersByStars(targetStars);

            if (availableMonsters == null || availableMonsters.Count == 0)
            {
                string errorMessage = $"Geen monsters gevonden met {targetStars} sterren";
                Debug.LogWarning($"[SummonSystem] {errorMessage}");
                OnSummonFailed?.Invoke(soulStone, errorMessage);
                return null;
            }

            MonsterData selectedMonster = availableMonsters[UnityEngine.Random.Range(0, availableMonsters.Count)];

            if (!InventoryManager.Instance.SpendSoulStone(soulStone, 1))
            {
                OnSummonFailed?.Invoke(soulStone, "Fout bij uitgeven van Soul Stone");
                return null;
            }

            if (!InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, soulCoinCost))
            {
                InventoryManager.Instance.AddSoulStone(soulStone, 1);
                OnSummonFailed?.Invoke(soulStone, "Fout bij uitgeven van Soul Coins");
                return null;
            }

            MonsterInstance summonedMonster = InventoryManager.Instance.AddMonster(
                selectedMonster,
                level: 1,
                stars: targetStars
            );

            if (summonedMonster != null)
            {
                Debug.Log($"[SummonSystem] Summoned {summonedMonster.MonsterName} ({targetStars} stars) using {soulStone.StoneName} + {soulCoinCost} Soul Coins!");
                OnMonsterSummoned?.Invoke(summonedMonster, soulStone);
            }

            return summonedMonster;
        }

        public bool CanSummon(SoulStoneData soulStone)
        {
            if (soulStone == null || InventoryManager.Instance == null)
                return false;

            int soulCoinCost = soulStone.SummonCost;
            bool hasStone = InventoryManager.Instance.HasSoulStone(soulStone, 1);
            bool hasCoins = InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, soulCoinCost);

            return hasStone && hasCoins;
        }

        public int GetSummonCost(SoulStoneData soulStone)
        {
            return soulStone?.SummonCost ?? 0;
        }

        public (int minStars, int maxStars) GetStarRange(SoulStoneData soulStone)
        {
            return soulStone?.GetStarRange() ?? (1, 1);
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }
}
