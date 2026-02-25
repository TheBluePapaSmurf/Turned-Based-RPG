using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.Combat.UI
{
    public class CombatSpeedController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button speedButton;
        [SerializeField] private TextMeshProUGUI speedText;

        [Header("Speed Settings")]
        [SerializeField] private float[] speedLevels = { 1f, 2f, 3f };

        private int currentSpeedIndex = 0;

        private void Awake()
        {
            if (speedButton == null)
            {
                speedButton = GetComponent<Button>();
            }

            if (speedButton != null)
            {
                speedButton.onClick.AddListener(CycleSpeed);
            }
        }

        private void Start()
        {
            UpdateSpeedDisplay();
        }

        private void CycleSpeed()
        {
            currentSpeedIndex = (currentSpeedIndex + 1) % speedLevels.Length;

            float newSpeed = speedLevels[currentSpeedIndex];
            Time.timeScale = newSpeed;

            UpdateSpeedDisplay();

            Debug.Log($"[CombatSpeedController] Combat speed changed to x{newSpeed}");
        }

        private void UpdateSpeedDisplay()
        {
            if (speedText != null)
            {
                float currentSpeed = speedLevels[currentSpeedIndex];
                speedText.text = $"x{currentSpeed:F0}";
            }
        }

        private void OnDestroy()
        {
            if (speedButton != null)
            {
                speedButton.onClick.RemoveListener(CycleSpeed);
            }

            Time.timeScale = 1f;
        }

        private void OnDisable()
        {
            Time.timeScale = 1f;
        }
    }
}
