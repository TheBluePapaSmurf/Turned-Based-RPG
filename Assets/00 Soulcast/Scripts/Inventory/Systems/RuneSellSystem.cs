using System;
using UnityEngine;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.Systems
{
    public class RuneSellSystem : MonoBehaviour
    {
        private static RuneSellSystem instance;
        public static RuneSellSystem Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindFirstObjectByType<RuneSellSystem>();
                    if (instance == null)
                    {
                        GameObject systemObject = new GameObject("RuneSellSystem");
                        instance = systemObject.AddComponent<RuneSellSystem>();
                    }
                }
                return instance;
            }
        }

        [Header("Sell Value Settings")]
        [SerializeField] private int baseValue = 50;
        [SerializeField] private float valueMultiplierPerLevel = 1.15f;

        [Header("Rarity Value Multipliers")]
        [SerializeField] private float commonMultiplier = 1f;
        [SerializeField] private float rareMultiplier = 2f;
        [SerializeField] private float heroicMultiplier = 4f;
        [SerializeField] private float legendaryMultiplier = 8f;
        [SerializeField] private float ancientMultiplier = 16f;

        public static event Action<RuneData, int> OnRuneSold;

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

        public int CalculateSellValue(RuneData rune)
        {
            if (rune == null) return 0;

            float rarityMultiplier = GetRarityMultiplier(rune.Rarity);
            int levelMultiplier = Mathf.RoundToInt(Mathf.Pow(valueMultiplierPerLevel, rune.Level));

            int sellValue = Mathf.RoundToInt(baseValue * levelMultiplier * rarityMultiplier);

            return sellValue;
        }

        private float GetRarityMultiplier(RuneRarity rarity)
        {
            return rarity switch
            {
                RuneRarity.Common => commonMultiplier,
                RuneRarity.Rare => rareMultiplier,
                RuneRarity.Heroic => heroicMultiplier,
                RuneRarity.Legendary => legendaryMultiplier,
                RuneRarity.Ancient => ancientMultiplier,
                _ => commonMultiplier
            };
        }

        public bool SellRune(RuneData rune, string runeInstanceId)
        {
            if (rune == null || string.IsNullOrEmpty(runeInstanceId))
            {
                Debug.LogWarning("[RuneSellSystem] Cannot sell rune: rune or instance ID is null");
                return false;
            }

            if (InventoryManager.Instance == null)
            {
                Debug.LogError("[RuneSellSystem] InventoryManager not found!");
                return false;
            }

            int sellValue = CalculateSellValue(rune);

            bool removed = InventoryManager.Instance.RemoveRune(runeInstanceId);
            
            if (!removed)
            {
                Debug.LogError($"[RuneSellSystem] Failed to remove rune {runeInstanceId} from inventory!");
                return false;
            }

            InventoryManager.Instance.AddCurrency(CurrencyType.SoulCoins, sellValue);

            OnRuneSold?.Invoke(rune, sellValue);

            return true;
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
