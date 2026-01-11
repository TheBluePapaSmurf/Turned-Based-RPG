using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    [RequireComponent(typeof(Image))]
    public class EffectIconPrefab : MonoBehaviour
    {
        private Image iconImage;
        private RectTransform rectTransform;

        private void Awake()
        {
            iconImage = GetComponent<Image>();
            rectTransform = GetComponent<RectTransform>();
        }

        public void SetIcon(Sprite sprite)
        {
            if (iconImage != null && sprite != null)
            {
                iconImage.sprite = sprite;
            }
        }

        public void SetSize(Vector2 size)
        {
            if (rectTransform != null)
            {
                rectTransform.sizeDelta = size;
            }
        }
    }
}
