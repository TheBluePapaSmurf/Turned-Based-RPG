using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Arena.UI
{
    public class ArenaHistoryView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image backgroundPanel;
        [SerializeField] private TextMeshProUGUI placeholderText;

        [Header("Content")]
        [SerializeField] private string placeholderMessage = "Battle history coming soon.";

        [Header("Style")]
        [SerializeField] private Color backgroundColor = new Color(0.071f, 0.043f, 0.180f, 1f);
        [SerializeField] private Color textColor = new Color(0.878f, 0.878f, 0.984f, 1f);

        private void OnEnable()
        {
            Refresh();
        }

        public void Refresh()
        {
            // TODO: Connect this view to ArenaSaveService battle history when the final UI flow is ready.
            if (placeholderText != null)
            {
                placeholderText.text = placeholderMessage;
                placeholderText.color = textColor;
            }

            if (backgroundPanel != null)
                backgroundPanel.color = backgroundColor;
        }

        private void OnValidate()
        {
            Refresh();
        }
    }
}
