using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.Inventory.UI
{
    public class SoulStoneDisplay : MonoBehaviour
    {
        [Header("Soul Stone")]
        [SerializeField] private SoulStoneData soulStone;

        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI countText;
        [SerializeField] private Image iconImage;

        private void OnEnable()
        {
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

        private void UpdateDisplay()
        {
            if (soulStone == null || InventoryManager.Instance == null)
                return;

            int amount = InventoryManager.Instance.GetSoulStone(soulStone);

            if (countText != null)
                countText.text = amount.ToString();

            if (iconImage != null && soulStone.Icon != null)
                iconImage.sprite = soulStone.Icon;
        }
    }
}
