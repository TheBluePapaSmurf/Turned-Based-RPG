using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

namespace Soulcast.Combat.QTE
{
    public class ShoutingQTEController : BaseQTEController
    {
        [Header("UI References")]
        public TextMeshProUGUI instructionText;
        public Slider volumeBar;
        public Slider progressBar;
        public TextMeshProUGUI feedbackText;

        [Header("Settings")]
        [SerializeField] private float volumeThreshold = 0.5f;
        [SerializeField] private float requiredDuration = 1f;
        [SerializeField] private bool useMicrophone = false;

        [Header("Fallback (Keyboard)")]
        [SerializeField] private KeyCode shoutKey = KeyCode.Space;

        private float currentVolume;
        private float shoutTimer;
        private bool isShouting;
        private AudioClip microphoneClip;
        private string selectedDevice;
        private InputAction shoutAction;

        protected override void OnQTEStart()
        {
            if (useMicrophone && Microphone.devices.Length > 0)
            {
                SetupMicrophone();
            }
            else
            {
                SetupKeyboardInput();
            }

            UpdateUI();
        }

        private void SetupMicrophone()
        {
            selectedDevice = Microphone.devices[0];
            microphoneClip = Microphone.Start(selectedDevice, true, 1, 44100);

            if (instructionText != null)
            {
                instructionText.text = "SHOUT!";
            }
        }

        private void SetupKeyboardInput()
        {
            shoutAction = new InputAction(binding: $"<Keyboard>/{shoutKey.ToString().ToLower()}");
            shoutAction.Enable();

            if (instructionText != null)
            {
                instructionText.text = $"Hold {shoutKey}!";
            }
        }

        private void Update()
        {
            if (!isActive) return;

            if (useMicrophone && microphoneClip != null)
            {
                UpdateMicrophoneVolume();
            }
            else if (shoutAction != null)
            {
                UpdateKeyboardInput();
            }

            UpdateShoutProgress();
            UpdateProgressBar();
        }

        private void UpdateMicrophoneVolume()
        {
            float[] samples = new float[128];
            int startPosition = Microphone.GetPosition(selectedDevice) - 128;
            if (startPosition < 0) return;

            microphoneClip.GetData(samples, startPosition);

            float sum = 0f;
            foreach (float sample in samples)
            {
                sum += Mathf.Abs(sample);
            }
            currentVolume = sum / samples.Length;

            if (volumeBar != null)
            {
                volumeBar.value = currentVolume;
            }

            isShouting = currentVolume >= volumeThreshold;
        }

        private void UpdateKeyboardInput()
        {
            isShouting = shoutAction.IsPressed();
            currentVolume = isShouting ? 1f : 0f;

            if (volumeBar != null)
            {
                volumeBar.value = currentVolume;
            }
        }

        private void UpdateShoutProgress()
        {
            if (isShouting)
            {
                shoutTimer += Time.deltaTime;

                if (shoutTimer >= requiredDuration)
                {
                    float performanceScore = CalculatePerformance();
                    OnSuccess(performanceScore);
                }
            }
            else
            {
                shoutTimer = 0f;
            }

            if (feedbackText != null)
            {
                float progress = Mathf.Clamp01(shoutTimer / requiredDuration);
                feedbackText.text = $"{Mathf.RoundToInt(progress * 100)}%";
            }
        }

        private void UpdateProgressBar()
        {
            if (progressBar != null)
            {
                progressBar.value = 1f - GetTimeProgress();
            }
        }

        private void UpdateUI()
        {
            if (volumeBar != null)
            {
                volumeBar.value = 0f;
            }

            if (feedbackText != null)
            {
                feedbackText.text = "0%";
            }
        }

        private float CalculatePerformance()
        {
            float timeUsed = GetElapsedTime();
            float timeScore = 1f - (timeUsed / timeLimit);
            float volumeScore = useMicrophone ? Mathf.Clamp01(currentVolume / volumeThreshold) : 1f;
            return Mathf.Clamp01((timeScore + volumeScore) * 0.5f);
        }

        public override float GetCurrentScore()
        {
            if (!useMicrophone) return 0f;
            return Mathf.Clamp01(currentVolume / volumeThreshold);
        }

        protected override void OnQTEEnd()
        {
            if (useMicrophone && Microphone.IsRecording(selectedDevice))
            {
                Microphone.End(selectedDevice);
            }

            if (shoutAction != null)
            {
                shoutAction.Disable();
                shoutAction.Dispose();
                shoutAction = null;
            }

            if (microphoneClip != null)
            {
                Destroy(microphoneClip);
                microphoneClip = null;
            }
        }

        private void OnDestroy()
        {
            if (useMicrophone && selectedDevice != null && Microphone.IsRecording(selectedDevice))
            {
                Microphone.End(selectedDevice);
            }

            if (shoutAction != null)
            {
                shoutAction.Disable();
                shoutAction.Dispose();
            }

            if (microphoneClip != null)
            {
                Destroy(microphoneClip);
            }
        }
    }
}
