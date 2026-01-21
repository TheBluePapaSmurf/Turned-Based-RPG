using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

namespace Soulcast.Combat.QTE
{
    public class TappingQTEController : BaseQTEController
    {
        [Header("UI References")]
        public TextMeshProUGUI instructionText;
        public TextMeshProUGUI counterText;
        public Slider progressBar;
        public Image fillImage;

        [Header("Visual Feedback")]
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color successColor = Color.green;
        [SerializeField] private Color failColor = Color.red;

        [Header("Settings")]
        [SerializeField] private int baseTapsRequired = 5;
        [SerializeField] private float tapWindow = 0.2f;

        private int requiredTaps;
        private int currentTaps;
        private float lastTapTime;
        private InputAction tapAction;

        protected override void OnQTEStart()
        {
            requiredTaps = baseTapsRequired + (difficulty - 1) * 2;
            currentTaps = 0;
            lastTapTime = Time.time;

            SetupInput();
            UpdateUI();

            if (instructionText != null)
            {
                instructionText.text = "TAP!";
            }
        }

        private void SetupInput()
        {
            tapAction = new InputAction(binding: "<Keyboard>/space");
            tapAction.AddBinding("<Mouse>/leftButton");
            tapAction.Enable();
            tapAction.performed += OnTapPerformed;
        }

        private void OnTapPerformed(InputAction.CallbackContext context)
        {
            if (!isActive) return;

            float timeSinceLastTap = Time.unscaledTime - lastTapTime;
            
            if (timeSinceLastTap <= tapWindow)
            {
                currentTaps++;
                lastTapTime = Time.unscaledTime;
                UpdateUI();

                if (currentTaps >= requiredTaps)
                {
                    float performanceScore = CalculatePerformance();
                    OnSuccess(performanceScore);
                }
            }
            else
            {
                currentTaps = 1;
                lastTapTime = Time.unscaledTime;
                UpdateUI();
            }
        }

        private void Update()
        {
            if (!isActive) return;

            float timeSinceLastTap = Time.unscaledTime - lastTapTime;
            if (timeSinceLastTap > tapWindow && currentTaps > 0)
            {
                currentTaps = 0;
                UpdateUI();
            }

            UpdateProgressBar();
        }

        private void UpdateUI()
        {
            if (counterText != null)
            {
                counterText.text = $"{currentTaps} / {requiredTaps}";
            }

            if (fillImage != null)
            {
                float progress = (float)currentTaps / requiredTaps;
                fillImage.color = Color.Lerp(normalColor, successColor, progress);
            }
        }

        private void UpdateProgressBar()
        {
            if (progressBar != null)
            {
                progressBar.value = 1f - GetTimeProgress();
            }
        }

        private float CalculatePerformance()
        {
            float timeUsed = GetElapsedTime();
            float timeScore = 1f - (timeUsed / timeLimit);
            return Mathf.Clamp01(timeScore);
        }

        public override float GetCurrentScore()
        {
            if (requiredTaps == 0) return 0f;
            return Mathf.Clamp01((float)currentTaps / requiredTaps);
        }

        protected override void OnQTEEnd()
        {
            if (tapAction != null)
            {
                tapAction.performed -= OnTapPerformed;
                tapAction.Disable();
                tapAction.Dispose();
                tapAction = null;
            }
        }

        private void OnDestroy()
        {
            if (tapAction != null)
            {
                tapAction.performed -= OnTapPerformed;
                tapAction.Disable();
                tapAction.Dispose();
            }
        }
    }
}
