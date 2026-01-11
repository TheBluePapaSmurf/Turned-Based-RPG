using UnityEngine;

namespace Soulcast.Combat.UI
{
    public class TooltipFollowMouse : MonoBehaviour
    {
        [SerializeField] private RectTransform tooltipRect;
        [SerializeField] private Vector2 offset = new Vector2(10, -10);
        [SerializeField] private Canvas canvas;

        private void Awake()
        {
            if (tooltipRect == null)
            {
                tooltipRect = GetComponent<RectTransform>();
            }

            if (canvas == null)
            {
                canvas = GetComponentInParent<Canvas>();
            }
        }

        private void Update()
        {
            if (tooltipRect != null && canvas != null && gameObject.activeSelf)
            {
                Vector2 mousePosition;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvas.transform as RectTransform,
                    Input.mousePosition,
                    canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
                    out mousePosition
                );

                tooltipRect.anchoredPosition = mousePosition + offset;
            }
        }
    }
}
