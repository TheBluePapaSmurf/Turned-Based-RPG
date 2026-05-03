using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    public class MaterialRow : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image materialIcon;
        [SerializeField] private TextMeshProUGUI materialNameText;
        [SerializeField] private TextMeshProUGUI materialCountText;
        [SerializeField] private GameObject fulfilledCheckmark;

        [Header("Colors")]
        [SerializeField] private Color enoughColor = new Color(0.45f, 0.85f, 0.2f, 1f);
        [SerializeField] private Color insufficientColor = new Color(0.95f, 0.18f, 0.08f, 1f);
        [SerializeField] private Color requiredAmountColor = new Color(0.88f, 0.82f, 0.68f, 1f);

        private void Awake()
        {
            AutoWireMissingReferences();
        }

        public void Setup(Sprite icon, string materialName, int currentAmount, int requiredAmount)
        {
            AutoWireMissingReferences();

            bool hasEnough = currentAmount >= requiredAmount;

            if (materialIcon != null)
            {
                materialIcon.sprite = icon;
                materialIcon.enabled = icon != null;
            }

            if (materialNameText != null)
                materialNameText.text = materialName;

            if (materialCountText != null)
            {
                materialCountText.richText = true;
                string currentColor = ColorUtility.ToHtmlStringRGB(hasEnough ? enoughColor : insufficientColor);
                string requiredColor = ColorUtility.ToHtmlStringRGB(requiredAmountColor);
                materialCountText.text =
                    $"<color=#{currentColor}>{FormatNumber(currentAmount)}</color> / <color=#{requiredColor}>{FormatNumber(requiredAmount)}</color>";
            }

            if (fulfilledCheckmark != null)
                fulfilledCheckmark.SetActive(hasEnough);
        }

        private void AutoWireMissingReferences()
        {
            if (materialIcon == null)
                materialIcon = FindImage("MaterialIcon", "Icon", "MonsterIcon");

            if (materialNameText == null)
                materialNameText = FindText("MaterialName", "NameText", "Name");

            if (materialCountText == null)
                materialCountText = FindText("MaterialCount", "CountText", "AmountText", "QuantityText");

            if (fulfilledCheckmark == null)
                fulfilledCheckmark = FindChildGameObject("Checkmark", "Checkbox", "FulfilledCheckmark");
        }

        private Image FindImage(params string[] names)
        {
            foreach (string childName in names)
            {
                Transform child = transform.Find(childName);
                if (child != null && child.TryGetComponent(out Image image))
                    return image;
            }

            return GetComponentInChildren<Image>(true);
        }

        private TextMeshProUGUI FindText(params string[] names)
        {
            foreach (string childName in names)
            {
                Transform child = transform.Find(childName);
                if (child != null && child.TryGetComponent(out TextMeshProUGUI text))
                    return text;
            }

            return GetComponentInChildren<TextMeshProUGUI>(true);
        }

        private GameObject FindChildGameObject(params string[] names)
        {
            foreach (string childName in names)
            {
                Transform child = transform.Find(childName);
                if (child != null)
                    return child.gameObject;
            }

            return null;
        }

        private string FormatNumber(int value)
        {
            return value.ToString("N0", CultureInfo.InvariantCulture);
        }
    }
}
