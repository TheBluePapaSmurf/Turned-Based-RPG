using System;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.Systems
{
    public class RuneUpgradeSystem : MonoBehaviour
    {
        private static RuneUpgradeSystem instance;
        public static RuneUpgradeSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<RuneUpgradeSystem>();
                    if (instance == null)
                    {
                        GameObject systemObject = new GameObject("RuneUpgradeSystem");
                        instance = systemObject.AddComponent<RuneUpgradeSystem>();
                    }
                }
                return instance;
            }
        }

        [Header("Upgrade Costs")]
        [SerializeField] private int baseCost = 100;
        [SerializeField] private float costMultiplierPerLevel = 1.2f;

        [Header("Success Rate Settings")]
        [Tooltip("Base success rate percentage before level/rarity modifiers")]
        [SerializeField] [Range(0f, 100f)] private float baseSuccessRate = 100f;
        
        [Tooltip("Success rate reduction per level (percentage points)")]
        [SerializeField] [Range(0f, 10f)] private float successRateReductionPerLevel = 3f;
        
        [Tooltip("Success rate reduction per rarity tier (percentage points)")]
        [SerializeField] [Range(0f, 20f)] private float successRateReductionPerRarity = 5f;

        [Header("Failure Settings")]
        [SerializeField] private bool canDowngradeOnFailure = true;
        [SerializeField] [Range(0f, 100f)] private float downgradeChanceOnFailure = 30f;

        public static event Action<RuneData, bool, int> OnRuneUpgradeAttempted;
        public static event Action<RuneData, int> OnRuneUpgradeSuccess;
        public static event Action<RuneData, bool> OnRuneUpgradeFailed;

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

        public int CalculateUpgradeCost(RuneData rune)
        {
            if (rune == null) return 0;

            int levelMultiplier = Mathf.RoundToInt(Mathf.Pow(costMultiplierPerLevel, rune.Level));
            int rarityMultiplier = (int)rune.Rarity + 1;

            return baseCost * levelMultiplier * rarityMultiplier;
        }

        public float CalculateSuccessRate(RuneData rune)
        {
            if (rune == null) return 0f;

            float successRate = baseSuccessRate;
            successRate -= rune.Level * successRateReductionPerLevel;
            successRate -= (int)rune.Rarity * successRateReductionPerRarity;

            return Mathf.Clamp(successRate, 5f, 100f);
        }

        public bool CanUpgradeRune(RuneData rune, out string reason)
        {
            reason = string.Empty;

            if (rune == null)
            {
                reason = "Rune is niet geselecteerd";
                return false;
            }

            if (!rune.CanUpgrade())
            {
                reason = $"Rune heeft maximale level bereikt ({rune.MaxLevel})";
                return false;
            }

            int cost = CalculateUpgradeCost(rune);
            if (!InventoryManager.Instance.HasCurrency(CurrencyType.SoulCoins, cost))
            {
                int currentCoins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
                reason = $"Niet genoeg Soul Coins\nJe hebt: {currentCoins}\nNodig: {cost}";
                return false;
            }

            return true;
        }

        public UpgradeResult AttemptUpgrade(RuneData rune)
        {
            if (rune == null)
            {
                return new UpgradeResult
                {
                    success = false,
                    message = "Rune is null"
                };
            }

            if (!CanUpgradeRune(rune, out string reason))
            {
                return new UpgradeResult
                {
                    success = false,
                    message = reason
                };
            }

            int cost = CalculateUpgradeCost(rune);
            if (!InventoryManager.Instance.SpendCurrency(CurrencyType.SoulCoins, cost))
            {
                return new UpgradeResult
                {
                    success = false,
                    message = "Fout bij betalen van upgrade kosten"
                };
            }

            float successRate = CalculateSuccessRate(rune);
            float roll = UnityEngine.Random.Range(0f, 100f);
            bool upgradeSuccess = roll <= successRate;

            int previousLevel = rune.Level;

            if (upgradeSuccess)
            {
                rune.UpgradeLevel();
                
                OnRuneUpgradeAttempted?.Invoke(rune, true, previousLevel);
                OnRuneUpgradeSuccess?.Invoke(rune, rune.Level);

                Debug.Log($"[RuneUpgradeSystem] ✓ SUCCESS! {rune.RuneName} upgraded van +{previousLevel} naar +{rune.Level} (Roll: {roll:F1}/{successRate:F1}%)");

                return new UpgradeResult
                {
                    success = true,
                    message = $"Upgrade geslaagd!\n+{previousLevel} → +{rune.Level}",
                    newLevel = rune.Level,
                    levelChanged = true
                };
            }
            else
            {
                bool didDowngrade = false;

                if (canDowngradeOnFailure && rune.Level > 0)
                {
                    float downgradeRoll = UnityEngine.Random.Range(0f, 100f);
                    if (downgradeRoll <= downgradeChanceOnFailure)
                    {
                        didDowngrade = true;
                        Debug.Log($"[RuneUpgradeSystem] ✗ FAILED with DOWNGRADE! {rune.RuneName} van +{previousLevel} naar +{rune.Level - 1}");
                    }
                }

                OnRuneUpgradeAttempted?.Invoke(rune, false, previousLevel);
                OnRuneUpgradeFailed?.Invoke(rune, didDowngrade);

                Debug.Log($"[RuneUpgradeSystem] ✗ FAILED! {rune.RuneName} blijft op +{rune.Level} (Roll: {roll:F1}/{successRate:F1}%)");

                string failMessage = didDowngrade 
                    ? $"Upgrade mislukt!\nRune gedegradeerd naar +{rune.Level - 1}" 
                    : "Upgrade mislukt!\nRune level blijft hetzelfde";

                return new UpgradeResult
                {
                    success = false,
                    message = failMessage,
                    newLevel = rune.Level,
                    levelChanged = didDowngrade
                };
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }
    }

    [Serializable]
    public struct UpgradeResult
    {
        public bool success;
        public string message;
        public int newLevel;
        public bool levelChanged;
    }
}
