using UnityEngine;
using UnityEngine.UI;
using Soulcast.Combat.Core;

namespace Soulcast.Combat.UI
{
    public class AutoPlayController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CombatManager combatManager;
        [SerializeField] private Button autoPlayButton;
        
        [Header("Visual Icons")]
        [SerializeField] private Image playIcon;
        [SerializeField] private Image pauseIcon;

        private bool isAutoPlay = false;

        public bool IsAutoPlay => isAutoPlay;

        private void Start()
        {
            if (combatManager == null)
            {
                combatManager = FindFirstObjectByType<CombatManager>();
            }

            if (autoPlayButton == null)
            {
                autoPlayButton = GetComponent<Button>();
            }

            if (autoPlayButton != null)
            {
                autoPlayButton.onClick.AddListener(ToggleAutoPlay);
            }

            UpdateButtonVisuals();
        }

        private void OnDestroy()
        {
            if (autoPlayButton != null)
            {
                autoPlayButton.onClick.RemoveListener(ToggleAutoPlay);
            }
        }

        public void ToggleAutoPlay()
        {
            isAutoPlay = !isAutoPlay;
            
            UpdateButtonVisuals();
            
            if (combatManager != null)
            {
                combatManager.SetAutoPlay(isAutoPlay);
            }

            Debug.Log($"Auto Play: {(isAutoPlay ? "AAN" : "UIT")}");
        }

        public void SetAutoPlay(bool enabled)
        {
            if (isAutoPlay != enabled)
            {
                ToggleAutoPlay();
            }
        }

        private void UpdateButtonVisuals()
        {
            if (isAutoPlay)
            {
                if (pauseIcon != null)
                {
                    playIcon.gameObject.SetActive(false);
                    pauseIcon.gameObject.SetActive(true);
                }
            }
            else
            {
                if (playIcon != null)
                {
                    pauseIcon.gameObject.SetActive(false);
                    playIcon.gameObject.SetActive(true);
                }
            }

        }
    }
}
