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

        [Header("Configuration")]
        [SerializeField] private SoulFragmentConfig fragmentConfig;

        public static event Action<MonsterInstance, SoulStoneData> OnMonsterSummoned;
        public static event Action<SoulStoneData, string> OnSummonFailed;
        public static event Action<SummonReward, SoulStoneData> OnSummonRewardReceived;

        /// <summary>
        /// When set, the next call to SummonMonster will always produce this specific monster,
        /// bypassing random selection AND duplicate detection. Cleared automatically after use.
        /// Used by the tutorial to guarantee the Fairy Queen on first summon.
        /// </summary>
        private MonsterData guaranteedNextSummon;

        /// <summary>
        /// When true, the next summon skips duplicate detection so the monster is always added
        /// to the collection even if the player already owns it. Cleared after one use.
        /// </summary>
        private bool skipDuplicateCheckOnNextSummon;

        /// <summary>Registers a guaranteed monster for the next summon. Skips duplicate detection as well.</summary>
        public void SetGuaranteedNextSummon(MonsterData monsterData)
        {
            guaranteedNextSummon = monsterData;
            skipDuplicateCheckOnNextSummon = true;
            Debug.Log($"[SummonSystem] Guaranteed next summon set to: {monsterData?.MonsterName} (duplicate check bypassed)");
        }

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

        public SummonReward SummonMonster(SoulStoneData soulStone)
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

            int targetStars = DetermineStarLevel(soulStone, out bool isFragmentReward);

            // Override: guarantee a specific monster for the tutorial, bypassing random selection.
            MonsterData selectedMonster;
            bool bypassDuplicateCheck = false;
            if (guaranteedNextSummon != null)
            {
                selectedMonster = guaranteedNextSummon;
                guaranteedNextSummon = null;
                isFragmentReward = false;
                bypassDuplicateCheck = skipDuplicateCheckOnNextSummon;
                skipDuplicateCheckOnNextSummon = false;
                targetStars = selectedMonster.BaseStars;
            }
            else
            {
                List<MonsterData> availableMonsters = InventoryManager.Instance.MonsterDatabase
                    .GetMonstersByStars(targetStars);

                if (availableMonsters == null || availableMonsters.Count == 0)
                {
                    string errorMessage = $"Geen monsters gevonden met {targetStars} sterren";
                    Debug.LogWarning($"[SummonSystem] {errorMessage}");
                    OnSummonFailed?.Invoke(soulStone, errorMessage);
                    return null;
                }

                selectedMonster = availableMonsters[UnityEngine.Random.Range(0, availableMonsters.Count)];
            }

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

            SummonReward reward;

            if (isFragmentReward)
            {
                FragmentDropRate fragmentConfig = soulStone.GetFragmentDropRateForStars(targetStars);
                
                // Veiligheid: Gebruik fallbacks als de config ontbreekt in de Soul Stone asset
                int minFrag = 5;
                int maxFrag = 10;

                if (fragmentConfig != null)
                {
                    minFrag = fragmentConfig.minFragments;
                    maxFrag = fragmentConfig.maxFragments;
                }
                else
                {
                    Debug.LogWarning($"[SummonSystem] Geen FragmentDropRate geconfigureerd voor {targetStars} sterren op {soulStone.StoneName}. Fallback naar 5-10 fragments.");
                }

                int fragmentAmount = UnityEngine.Random.Range(minFrag, maxFrag + 1);
                
                InventoryManager.Instance.AddSoulFragments(selectedMonster.MonsterId, fragmentAmount);
                
                reward = SummonReward.CreateFragmentReward(selectedMonster, fragmentAmount, targetStars);
                
                Debug.Log($"[SummonSystem] Received {fragmentAmount}x {selectedMonster.MonsterName} fragments ({targetStars} stars) using {soulStone.StoneName}!");
            }
            else
            {
                MonsterInstance summonedMonster = InventoryManager.Instance.AddMonster(
                    selectedMonster,
                    level: 1,
                    stars: targetStars
                );

                if (summonedMonster != null)
                {
                    // Skip duplicate check when the tutorial guarantees a specific monster.
                    bool isDuplicate = !bypassDuplicateCheck &&
                                       InventoryManager.Instance.HasMonsterOfType(selectedMonster.MonsterId, summonedMonster.InstanceId);

                    if (isDuplicate)
                    {
                        int fragmentAmount = GetFragmentValueForMonster(targetStars);
                        InventoryManager.Instance.AddSoulFragments(selectedMonster.MonsterId, fragmentAmount);
                        InventoryManager.Instance.RemoveMonster(summonedMonster.InstanceId);

                        reward = SummonReward.CreateFragmentReward(selectedMonster, fragmentAmount, targetStars);
                        
                        Debug.Log($"[SummonSystem] Duplicate monster converted to {fragmentAmount}x {selectedMonster.MonsterName} fragments ({targetStars} stars)!");
                    }
                    else
                    {
                        reward = SummonReward.CreateMonsterReward(summonedMonster);
                        
                        Debug.Log($"[SummonSystem] Summoned {summonedMonster.MonsterName} ({targetStars} stars) using {soulStone.StoneName}!");
                        OnMonsterSummoned?.Invoke(summonedMonster, soulStone);
                    }
                }
                else
                {
                    OnSummonFailed?.Invoke(soulStone, "Fout bij toevoegen monster");
                    return null;
                }
            }

            OnSummonRewardReceived?.Invoke(reward, soulStone);
            return reward;
        }

        private int DetermineStarLevel(SoulStoneData soulStone, out bool isFragmentReward)
        {
            float totalMonsterWeight = soulStone.GetTotalMonsterDropWeight();
            float totalFragmentWeight = soulStone.GetTotalFragmentDropWeight();
            float totalWeight = totalMonsterWeight + totalFragmentWeight;

            float randomValue = UnityEngine.Random.Range(0f, totalWeight);

            if (randomValue < totalMonsterWeight)
            {
                isFragmentReward = false;
                return soulStone.GetRandomStars();
            }
            else
            {
                isFragmentReward = true;
                
                float fragmentRandomValue = UnityEngine.Random.Range(0f, totalFragmentWeight);
                float currentWeight = 0f;

                FragmentDropRate fragmentConfig = soulStone.GetFragmentDropRateForStars(1);
                foreach (var fragmentRate in GetAllFragmentDropRates(soulStone))
                {
                    currentWeight += fragmentRate.weight;
                    if (fragmentRandomValue <= currentWeight)
                    {
                        return fragmentRate.stars;
                    }
                }
                
                return fragmentConfig?.stars ?? 1;
            }
        }

        private FragmentDropRate[] GetAllFragmentDropRates(SoulStoneData soulStone)
        {
            System.Collections.Generic.List<FragmentDropRate> rates = new System.Collections.Generic.List<FragmentDropRate>();
            
            for (int stars = 1; stars <= 5; stars++)
            {
                FragmentDropRate rate = soulStone.GetFragmentDropRateForStars(stars);
                if (rate != null)
                {
                    rates.Add(rate);
                }
            }
            
            return rates.ToArray();
        }

        private int GetFragmentValueForMonster(int stars)
        {
            if (fragmentConfig != null)
            {
                return fragmentConfig.GetFragmentValueForStars(stars);
            }
            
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

        public bool CanSummon(SoulStoneData soulStone)
        {
            return CanSummonMultiple(soulStone, 1);
        }

        /// <summary>
        /// Controleert of de speler genoeg soul stones én soul coins heeft om
        /// exact <paramref name="amount"/> summons uit te voeren.
        /// Beide condities moeten volledig voldaan zijn — geen gedeeltelijke summons.
        /// </summary>
        public bool CanSummonMultiple(SoulStoneData soulStone, int amount)
        {
            if (soulStone == null || InventoryManager.Instance == null || amount <= 0)
                return false;

            int totalStoneCost = SOUL_STONE_COST_PER_SUMMON * amount;
            int totalCoinCost  = soulStone.SummonCost * amount;

            bool hasStones = InventoryManager.Instance.HasSoulStone(soulStone, totalStoneCost);
            bool hasCoins  = InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, totalCoinCost);

            return hasStones && hasCoins;
        }

        private const int SOUL_STONE_COST_PER_SUMMON = 1;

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
