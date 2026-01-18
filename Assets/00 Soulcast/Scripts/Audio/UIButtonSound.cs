using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Soulcast.Audio
{
    [RequireComponent(typeof(Button))]
    public class UIButtonSound : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        [Header("Sound Clips")]
        [SerializeField] private AudioClip hoverSound;
        [SerializeField] private AudioClip clickSound;

        [Header("Settings")]
        [SerializeField] private float hoverVolume = 1f;
        [SerializeField] private float clickVolume = 1f;
        [SerializeField] private bool playOnlyWhenInteractable = true;

        private Button button;

        private void Awake()
        {
            button = GetComponent<Button>();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (playOnlyWhenInteractable && !button.interactable)
                return;

            if (hoverSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayUI(hoverSound, hoverVolume);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (playOnlyWhenInteractable && !button.interactable)
                return;

            if (clickSound != null && AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayUI(clickSound, clickVolume);
            }
        }

        public void SetHoverSound(AudioClip clip)
        {
            hoverSound = clip;
        }

        public void SetClickSound(AudioClip clip)
        {
            clickSound = clip;
        }
    }
}
