using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Data;

namespace Soulcast.Inventory.UI
{
    public class MaterialItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI quantityText;
        [SerializeField] private TextMeshProUGUI rarityText;

        private MaterialData materialData;
        private int quantity;

        public void Setup(MaterialData material, int amount)
        {
            materialData = material;
            quantity = amount;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (materialData == null)
            {
                Debug.LogWarning("[MaterialItem] MaterialData is null!");
                return;
            }

            if (iconImage != null)
            {
                iconImage.sprite = materialData.Icon;
            }

            if (nameText != null)
            {
                nameText.text = materialData.MaterialName;
            }

            if (quantityText != null)
            {
                quantityText.text = $"x{quantity}";
            }

            if (rarityText != null)
            {
                rarityText.text = materialData.Rarity.ToString();
            }
        }

        public void OnClick()
        {
            Debug.Log($"[MaterialItem] Clicked material: {materialData.MaterialName} (x{quantity})");
        }
    }
}
