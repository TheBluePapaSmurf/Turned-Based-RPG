using UnityEngine;

namespace Soulcast.Combat.UI
{
    public class WorldSpaceUIFollower : MonoBehaviour
    {
        [Header("Follow Settings")]
        [SerializeField] private Transform targetTransform;
        [SerializeField] private Vector3 worldOffset = Vector3.zero;
        [SerializeField] private Canvas canvas;
        
        private RectTransform rectTransform;
        private UnityEngine.Camera mainCamera;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            mainCamera = UnityEngine.Camera.main;
        }

        public void SetTarget(Transform target, Vector3 offset)
        {
            targetTransform = target;
            worldOffset = offset;
        }

        public void SetCanvas(Canvas targetCanvas)
        {
            canvas = targetCanvas;
        }

        private void LateUpdate()
        {
            if (targetTransform == null || mainCamera == null || canvas == null)
                return;

            Vector3 worldPosition = targetTransform.position + worldOffset;
            
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);
            
            if (screenPosition.z < 0)
            {
                gameObject.SetActive(false);
                return;
            }
            
            gameObject.SetActive(true);
            
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                rectTransform.position = screenPosition;
            }
            else if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                Vector2 canvasPosition;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvas.transform as RectTransform,
                    screenPosition,
                    canvas.worldCamera,
                    out canvasPosition
                );
                rectTransform.localPosition = canvasPosition;
            }
        }
    }
}
