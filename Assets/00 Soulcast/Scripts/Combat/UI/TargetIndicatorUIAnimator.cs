using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    public class TargetIndicatorUIAnimator : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float rotationSpeed = 100f;
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseMinScale = 0.9f;
        [SerializeField] private float pulseMaxScale = 1.1f;
        [SerializeField] private bool enableFade = true;
        [SerializeField] private float fadeSpeed = 2f;
        [SerializeField] private float fadeMinAlpha = 0.6f;
        [SerializeField] private float fadeMaxAlpha = 1f;

        private RectTransform rectTransform;
        private Image image;
        private Vector3 baseScale;
        private Color baseColor;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            image = GetComponent<Image>();
            
            if (rectTransform != null)
            {
                baseScale = rectTransform.localScale;
            }
            
            if (image != null)
            {
                baseColor = image.color;
            }
        }

        private void Update()
        {
            if (rectTransform != null)
            {
                rectTransform.Rotate(Vector3.forward, rotationSpeed * Time.deltaTime);
                
                float pulse = Mathf.Lerp(pulseMinScale, pulseMaxScale, 
                    (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f);
                rectTransform.localScale = baseScale * pulse;
            }

            if (enableFade && image != null)
            {
                float alpha = Mathf.Lerp(fadeMinAlpha, fadeMaxAlpha,
                    (Mathf.Sin(Time.time * fadeSpeed) + 1f) * 0.5f);
                
                Color newColor = baseColor;
                newColor.a = alpha;
                image.color = newColor;
            }
        }

        public void SetBaseColor(Color color)
        {
            baseColor = color;
            if (image != null)
            {
                image.color = color;
            }
        }
    }
}
