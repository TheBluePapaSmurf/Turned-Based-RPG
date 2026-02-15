using UnityEngine;
using TMPro;

namespace Soulcast.Inventory.UI
{
    public class CurrencyPanel : MonoBehaviour
    {
        [Header("Soul Coins Display")]
        [SerializeField] private TextMeshProUGUI soulCoinsText;

        [Header("Crystals Display")]
        [SerializeField] private TextMeshProUGUI crystalsText;

        private void OnEnable()
        {
            InventoryManager.OnCurrencyChanged += HandleCurrencyChanged;
            
            UpdateAllCurrencyDisplays();
        }

        private void OnDisable()
        {
            InventoryManager.OnCurrencyChanged -= HandleCurrencyChanged;
        }

        private void HandleCurrencyChanged(CurrencyType currencyType, int newAmount)
        {
            UpdateCurrencyDisplay(currencyType, newAmount);
        }

        private void UpdateAllCurrencyDisplays()
        {
            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning("[CurrencyPanel] InventoryManager instance not found!");
                return;
            }

            int soulCoins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);
            int crystals = InventoryManager.Instance.GetCurrency(CurrencyType.Crystals);

            UpdateCurrencyDisplay(CurrencyType.SoulCoins, soulCoins);
            UpdateCurrencyDisplay(CurrencyType.Crystals, crystals);
        }

        private void UpdateCurrencyDisplay(CurrencyType currencyType, int amount)
        {
            switch (currencyType)
            {
                case CurrencyType.SoulCoins:
                    if (soulCoinsText != null)
                    {
                        soulCoinsText.text = FormatCurrency(amount);
                    }
                    break;

                case CurrencyType.Crystals:
                    if (crystalsText != null)
                    {
                        crystalsText.text = FormatCurrency(amount);
                    }
                    break;
            }
        }

        private string FormatCurrency(int amount)
        {
            if (amount >= 1000000)
            {
                return $"{amount / 1000000f:0.#}M";
            }
            else if (amount >= 1000)
            {
                return $"{amount / 1000f:0.#}K";
            }
            else
            {
                return amount.ToString();
            }
        }
    }
}
