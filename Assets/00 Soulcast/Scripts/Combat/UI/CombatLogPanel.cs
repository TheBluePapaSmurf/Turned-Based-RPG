using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    public class CombatLogPanel : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI logText;
        [SerializeField] private ScrollRect scrollRect;
        [SerializeField] private Button clearButton;
        [SerializeField] private Button toggleButton;
        [SerializeField] private GameObject contentPanel;

        [Header("Settings")]
        [SerializeField] private int maxEntries = 100;
        [SerializeField] private bool autoScroll = true;
        [SerializeField] private bool startExpanded = true;

        private Queue<string> logEntries = new Queue<string>();
        private bool isExpanded;

        private void Awake()
        {
            if (clearButton != null)
            {
                clearButton.onClick.AddListener(ClearLog);
            }

            if (toggleButton != null)
            {
                toggleButton.onClick.AddListener(TogglePanel);
            }

            isExpanded = startExpanded;
            UpdatePanelVisibility();
        }

        private void OnDestroy()
        {
            if (clearButton != null)
            {
                clearButton.onClick.RemoveListener(ClearLog);
            }

            if (toggleButton != null)
            {
                toggleButton.onClick.RemoveListener(TogglePanel);
            }
        }

        public void AddEntry(string message, Color color)
        {
            string coloredMessage = $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{message}</color>";
            logEntries.Enqueue(coloredMessage);

            while (logEntries.Count > maxEntries)
            {
                logEntries.Dequeue();
            }

            UpdateLogDisplay();
        }

        public void AddEntry(string message)
        {
            AddEntry(message, Color.white);
        }

        private void UpdateLogDisplay()
        {
            if (logText != null)
            {
                logText.text = string.Join("\n", logEntries);
            }

            if (autoScroll && scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                scrollRect.verticalNormalizedPosition = 0f;
            }
        }

        public void ClearLog()
        {
            logEntries.Clear();
            UpdateLogDisplay();
        }

        private void TogglePanel()
        {
            isExpanded = !isExpanded;
            UpdatePanelVisibility();
        }

        private void UpdatePanelVisibility()
        {
            if (contentPanel != null)
            {
                contentPanel.SetActive(isExpanded);
            }
        }
    }
}
