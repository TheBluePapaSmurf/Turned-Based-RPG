using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Loot
{
    /// <summary>
    /// Represents a single loot item row in the chest loot popup.
    /// Shows the item icon, name, and quantity.
    /// </summary>
    public class ChestLootPopupItem : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI itemNameText;
        [SerializeField] private TextMeshProUGUI quantityText;

        /// <summary>Populates this popup item with loot result data.</summary>
        public void Setup(LootResult result)
        {
            if (iconImage != null)
            {
                if (result.icon != null)
                {
                    iconImage.sprite = result.icon;
                    iconImage.enabled = true;
                }
                else
                {
                    iconImage.enabled = false;
                }
            }

            if (itemNameText != null)
            {
                itemNameText.text = result.displayName;
            }

            if (quantityText != null)
            {
                quantityText.text = $"x{result.quantity}";
            }
        }
    }
}
