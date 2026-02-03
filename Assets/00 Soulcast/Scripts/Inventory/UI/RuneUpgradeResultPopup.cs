using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Soulcast.Combat.Data;
using Soulcast.Inventory.Systems;

namespace Soulcast.Inventory.UI
{
    public class RuneUpgradeResultPopup : MonoBehaviour
    {
        public static RuneUpgradeResultPopup Instance { get; private set; }

        [Header("Panel References")]
        [SerializeField] private GameObject popupPanel;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button backgroundButton;

        [Header("Display Elements")]
        [SerializeField] private TextMeshProUGUI resultTitleText;
        [SerializeField] private TextMeshProUGUI resultMessageText;
        [SerializeField] private Image resultIcon;
        [SerializeField] private GameObject successParticles;
        [SerializeField] private GameObject failureParticles;

        [Header("Success/Failure Sprites")]
        [SerializeField] private Sprite successSprite;
        [SerializeField] private Sprite failureSprite;

        [Header("Colors")]
        [SerializeField] private Color successColor = Color.green;
        [SerializeField] private Color failureColor = Color.red;

        [Header("Animation")]
        [SerializeField] private float autoCloseDuration = 3f;

        private System.Action onCloseCallback;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            InitializeButtons();
            Hide();
        }

        private void InitializeButtons()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClicked);
            }

            if (backgroundButton != null)
            {
                backgroundButton.onClick.AddListener(OnContinueClicked);
            }
        }

        public void ShowUpgradeResult(UpgradeResult result, RuneData rune, System.Action onClose = null)
        {
            if (rune == null)
            {
                Debug.LogWarning("[RuneUpgradeResultPopup] Rune is null!");
                return;
            }

            onCloseCallback = onClose;

            UpdateDisplay(result, rune);
            Show();

            StartCoroutine(AutoCloseAfterDelay());
        }

        private void UpdateDisplay(UpgradeResult result, RuneData rune)
        {
            if (resultTitleText != null)
            {
                resultTitleText.text = result.success ? "✓ UPGRADE GESLAAGD!" : "✗ UPGRADE MISLUKT";
                resultTitleText.color = result.success ? successColor : failureColor;
            }

            if (resultMessageText != null)
            {
                if (result.success)
                {
                    resultMessageText.text = $"{rune.RuneName}\n\n{result.message}";
                }
                else
                {
                    resultMessageText.text = $"{rune.RuneName}\n\n{result.message}";
                }
            }

            if (resultIcon != null)
            {
                resultIcon.sprite = result.success ? successSprite : failureSprite;
                resultIcon.color = result.success ? successColor : failureColor;
            }

            if (successParticles != null)
            {
                successParticles.SetActive(result.success);
            }

            if (failureParticles != null)
            {
                failureParticles.SetActive(!result.success);
            }
        }

        private IEnumerator AutoCloseAfterDelay()
        {
            yield return new WaitForSeconds(autoCloseDuration);
            OnContinueClicked();
        }

        private void OnContinueClicked()
        {
            StopAllCoroutines();
            onCloseCallback?.Invoke();
            Hide();
        }

        private void Show()
        {
            if (popupPanel != null)
            {
                popupPanel.SetActive(true);
            }
        }

        public void Hide()
        {
            if (popupPanel != null)
            {
                popupPanel.SetActive(false);
            }

            onCloseCallback = null;

            if (successParticles != null)
            {
                successParticles.SetActive(false);
            }

            if (failureParticles != null)
            {
                failureParticles.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }

            if (continueButton != null)
            {
                continueButton.onClick.RemoveListener(OnContinueClicked);
            }

            if (backgroundButton != null)
            {
                backgroundButton.onClick.RemoveListener(OnContinueClicked);
            }
        }
    }
}
