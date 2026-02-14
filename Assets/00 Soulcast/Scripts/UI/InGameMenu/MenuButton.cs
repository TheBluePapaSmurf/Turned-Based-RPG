using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace Soulcast.UI.InGameMenu
{
    public class MenuButton : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI shortcutText;
        [SerializeField] private GameObject shortcutIndicator;

        private MenuPanelData panelData;
        private Action onClickCallback;

        private void Awake()
        {
            if (button == null)
                button = GetComponent<Button>();

            if (button != null)
                button.onClick.AddListener(OnButtonClicked);
        }

        private void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(OnButtonClicked);
        }

        public void Initialize(MenuPanelData data, Action onClick)
        {
            panelData = data;
            onClickCallback = onClick;

            if (nameText != null)
                nameText.text = data.displayName;

            if (iconImage != null && data.icon != null)
            {
                iconImage.sprite = data.icon;
                iconImage.enabled = true;
            }
            else if (iconImage != null)
            {
                iconImage.enabled = false;
            }

            if (shortcutIndicator != null)
            {
                shortcutIndicator.SetActive(data.hasShortcut);
            }

            if (shortcutText != null && data.hasShortcut)
            {
                shortcutText.text = data.shortcutDisplayText;
            }
        }

        private void OnButtonClicked()
        {
            onClickCallback?.Invoke();
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
                button.interactable = interactable;
        }
    }
}
