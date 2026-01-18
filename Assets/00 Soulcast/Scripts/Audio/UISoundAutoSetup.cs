using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Audio
{
    public class UISoundAutoSetup : MonoBehaviour
    {
        [Header("Default Sounds")]
        [SerializeField] private AudioClip defaultHoverSound;
        [SerializeField] private AudioClip defaultClickSound;

        [Header("Settings")]
        [SerializeField] private bool setupOnAwake = true;
        [SerializeField] private bool includeInactiveButtons = true;
        [SerializeField] private bool overrideExistingSounds = false;

        [Header("Volume Settings")]
        [SerializeField] [Range(0f, 1f)] private float hoverVolume = 0.5f;
        [SerializeField] [Range(0f, 1f)] private float clickVolume = 1f;

        private void Awake()
        {
            if (setupOnAwake)
            {
                SetupAllButtons();
            }
        }

        [ContextMenu("Setup All Buttons")]
        public void SetupAllButtons()
        {
            Button[] buttons = GetComponentsInChildren<Button>(includeInactiveButtons);
            int setupCount = 0;

            foreach (Button button in buttons)
            {
                if (SetupButton(button))
                {
                    setupCount++;
                }
            }

            Debug.Log($"[UISoundAutoSetup] {setupCount} buttons configured with UI sounds");
        }

        private bool SetupButton(Button button)
        {
            UIButtonSound buttonSound = button.GetComponent<UIButtonSound>();

            if (buttonSound == null)
            {
                buttonSound = button.gameObject.AddComponent<UIButtonSound>();
            }
            else if (!overrideExistingSounds)
            {
                return false;
            }

            if (defaultHoverSound != null)
            {
                buttonSound.SetHoverSound(defaultHoverSound);
            }

            if (defaultClickSound != null)
            {
                buttonSound.SetClickSound(defaultClickSound);
            }

            return true;
        }

        public void SetDefaultHoverSound(AudioClip clip)
        {
            defaultHoverSound = clip;
        }

        public void SetDefaultClickSound(AudioClip clip)
        {
            defaultClickSound = clip;
        }
    }
}
