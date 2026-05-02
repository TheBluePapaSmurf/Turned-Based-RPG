using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Arena.UI
{
    [RequireComponent(typeof(Button))]
    public class ArenaTabButton : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI labelText;
        [SerializeField] private Image iconImage;

        [Header("Style")]
        [SerializeField] private Color activeBackgroundColor = new Color(0.541f, 0.309f, 1f, 1f);
        [SerializeField] private Color inactiveBackgroundColor = new Color(0.071f, 0.043f, 0.180f, 1f);
        [SerializeField] private Color activeTextColor = new Color(0.878f, 0.878f, 0.984f, 1f);
        [SerializeField] private Color inactiveTextColor = new Color(0.878f, 0.878f, 0.984f, 0.72f);
        [SerializeField] private Color activeIconColor = Color.white;
        [SerializeField] private Color inactiveIconColor = new Color(1f, 1f, 1f, 0.72f);

        private ArenaMenuTabType tabType;
        private Action<ArenaMenuTabType> onTabClicked;
        private bool isActive;

        private void Awake()
        {
            ResolveReferences();

            if (button != null)
                button.onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(HandleClick);
        }

        public void Initialize(ArenaMenuTabType tab, string displayName, Action<ArenaMenuTabType> clickCallback)
        {
            tabType = tab;
            onTabClicked = clickCallback;

            if (labelText != null && !string.IsNullOrWhiteSpace(displayName))
                labelText.text = displayName;

            SetActiveState(isActive);
        }

        public void SetActiveState(bool active)
        {
            isActive = active;

            if (backgroundImage != null)
                backgroundImage.color = active ? activeBackgroundColor : inactiveBackgroundColor;

            if (labelText != null)
                labelText.color = active ? activeTextColor : inactiveTextColor;

            if (iconImage != null)
                iconImage.color = active ? activeIconColor : inactiveIconColor;
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
                button.interactable = interactable;
        }

        private void HandleClick()
        {
            onTabClicked?.Invoke(tabType);
        }

        private void ResolveReferences()
        {
            if (button == null)
                button = GetComponent<Button>();

            if (backgroundImage == null)
                backgroundImage = GetComponent<Image>();
        }

        private void OnValidate()
        {
            ResolveReferences();
            SetActiveState(isActive);
        }
    }
}
