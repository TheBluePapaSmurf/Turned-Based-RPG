using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.Inventory.UI
{
    public class SummonButton : MonoBehaviour
    {
        [Header("Soul Stone")]
        [SerializeField] private SoulStoneData soulStone;

        [Header("UI References")]
        [SerializeField] private Button summonButton;
        [SerializeField] private TextMeshProUGUI stoneNameText;
        [SerializeField] private TextMeshProUGUI stoneCountText;
        [SerializeField] private TextMeshProUGUI starRangeText;
        [SerializeField] private TextMeshProUGUI costText;
        [SerializeField] private Image stoneIcon;
        [SerializeField] private Image buttonBackground;

        private void OnEnable()
        {
            if (summonButton != null)
            {
                summonButton.onClick.RemoveAllListeners();
                summonButton.onClick.AddListener(OnSummonButtonClicked);
                Debug.Log($"[SummonButton] OnEnable: Button listener added for {soulStone?.StoneName ?? "Unknown"}");
            }
            else
            {
                Debug.LogWarning($"[SummonButton] OnEnable: summonButton is null on {gameObject.name}");
            }

            InventoryManager.OnSoulStoneChanged += HandleSoulStoneChanged;
            UpdateDisplay();
        }

        private void OnDisable()
        {
            InventoryManager.OnSoulStoneChanged -= HandleSoulStoneChanged;
        }

        private void HandleSoulStoneChanged(SoulStoneData changedStone, int newAmount)
        {
            if (changedStone == soulStone)
            {
                UpdateDisplay();
            }
        }

        public void UpdateDisplay()
        {
            if (soulStone == null)
            {
                Debug.LogWarning($"[SummonButton] Soul Stone not assigned on {gameObject.name}");
                return;
            }

            if (SummonSystem.Instance == null)
            {
                Debug.LogWarning($"[SummonButton] SummonSystem.Instance is null for {soulStone.StoneName}");
                return;
            }

            if (InventoryManager.Instance == null)
            {
                Debug.LogWarning($"[SummonButton] InventoryManager.Instance is null for {soulStone.StoneName}");
                return;
            }

            if (stoneNameText != null)
                stoneNameText.text = soulStone.StoneName;

            int stoneAmount = InventoryManager.Instance.GetSoulStone(soulStone);
            int soulCoinCost = soulStone.SummonCost;
            int currentSoulCoins = InventoryManager.Instance.GetCurrency(CurrencyType.SoulCoins);

            if (stoneCountText != null)
                stoneCountText.text = $"Owned: {stoneAmount}";

            if (costText != null)
                costText.text = $"Cost: {soulCoinCost} Coins ({currentSoulCoins} owned)";

            var (minStars, maxStars) = soulStone.GetStarRange();
            if (starRangeText != null)
                starRangeText.text = $"{minStars}-{maxStars} ★";

            if (stoneIcon != null && soulStone.Icon != null)
                stoneIcon.sprite = soulStone.Icon;

            bool canSummon = SummonSystem.Instance.CanSummon(soulStone);

            Debug.Log($"[SummonButton] UpdateDisplay for {soulStone.StoneName}: Stones={stoneAmount}, Coins={currentSoulCoins}/{soulCoinCost}, CanSummon={canSummon}");

            if (summonButton != null)
                summonButton.interactable = canSummon;
        }

        private void OnSummonButtonClicked()
        {
            Debug.Log($"[SummonButton] Button clicked for {soulStone?.StoneName ?? "Unknown"}");

            if (SummonSystem.Instance == null)
            {
                Debug.LogError("[SummonButton] SummonSystem.Instance is null!");
                return;
            }

            if (soulStone == null)
            {
                Debug.LogError("[SummonButton] soulStone is null!");
                return;
            }

            Debug.Log($"[SummonButton] Calling SummonMonster for {soulStone.StoneName}");
            SummonSystem.Instance.SummonMonster(soulStone);
        }
    }
}
