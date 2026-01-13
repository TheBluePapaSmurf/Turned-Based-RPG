using UnityEngine;

namespace Soulcast.UI
{
    public class MonsterItemResponsiveScaler : MonoBehaviour
    {
        [Header("Item Sizes per Device")]
        [Tooltip("Cell size for grid op mobiel (bv. 50x50)")]
        [SerializeField] private Vector2 mobileCellSize = new Vector2(50f, 50f);
        
        [Tooltip("Cell size for grid op tablet (bv. 75x75)")]
        [SerializeField] private Vector2 tabletCellSize = new Vector2(75f, 75f);
        
        [Tooltip("Cell size for grid op desktop (bv. 100x100)")]
        [SerializeField] private Vector2 desktopCellSize = new Vector2(100f, 100f);

        [Header("Base Size")]
        [Tooltip("De oorspronkelijke size van het item (normaal 200x200)")]
        [SerializeField] private Vector2 baseItemSize = new Vector2(200f, 200f);

        [Header("Auto Update")]
        [SerializeField] private bool updateChildrenScale = true;

        private ResponsiveUIScaler responsiveScaler;
        private RectTransform rectTransform;
        private DeviceType currentDeviceType;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            FindResponsiveScaler();
        }

        private void Start()
        {
            ApplyResponsiveScaling();
        }

        private void Update()
        {
            CheckForDeviceTypeChange();
        }

        private void FindResponsiveScaler()
        {
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            
            if (parentCanvas != null)
            {
                responsiveScaler = parentCanvas.GetComponent<ResponsiveUIScaler>();
            }
        }

        private void CheckForDeviceTypeChange()
        {
            if (responsiveScaler == null) return;

            DeviceType detectedDeviceType = responsiveScaler.GetCurrentDeviceType();

            if (detectedDeviceType != currentDeviceType)
            {
                currentDeviceType = detectedDeviceType;
                ApplyResponsiveScaling();
            }
        }

        private void ApplyResponsiveScaling()
        {
            if (responsiveScaler == null) return;

            DeviceType deviceType = responsiveScaler.GetCurrentDeviceType();
            Vector2 targetCellSize = GetCellSizeForDevice(deviceType);
            
            Vector2 scaleRatio = new Vector2(
                targetCellSize.x / baseItemSize.x,
                targetCellSize.y / baseItemSize.y
            );

            Vector3 newScale = new Vector3(scaleRatio.x, scaleRatio.y, 1f);
            transform.localScale = newScale;

            if (updateChildrenScale)
            {
                NormalizeChildrenScale();
            }
        }

        private Vector2 GetCellSizeForDevice(DeviceType deviceType)
        {
            return deviceType switch
            {
                DeviceType.Mobile => mobileCellSize,
                DeviceType.Tablet => tabletCellSize,
                DeviceType.Desktop => desktopCellSize,
                _ => tabletCellSize
            };
        }

        private void NormalizeChildrenScale()
        {
            foreach (Transform child in transform)
            {
                child.localScale = Vector3.one;
            }
        }

        public Vector2 GetCurrentCellSize()
        {
            if (responsiveScaler == null) return tabletCellSize;
            
            DeviceType deviceType = responsiveScaler.GetCurrentDeviceType();
            return GetCellSizeForDevice(deviceType);
        }
    }
}
