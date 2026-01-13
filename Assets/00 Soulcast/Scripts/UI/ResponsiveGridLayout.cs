using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.UI
{
    [RequireComponent(typeof(GridLayoutGroup))]
    public class ResponsiveGridLayout : MonoBehaviour
    {
        [Header("Cell Size per Device")]
        [SerializeField] private Vector2 mobileCellSize = new Vector2(50f, 50f);
        [SerializeField] private Vector2 tabletCellSize = new Vector2(75f, 75f);
        [SerializeField] private Vector2 desktopCellSize = new Vector2(100f, 100f);

        [Header("Spacing per Device")]
        [SerializeField] private Vector2 mobileSpacing = new Vector2(5f, 5f);
        [SerializeField] private Vector2 tabletSpacing = new Vector2(10f, 10f);
        [SerializeField] private Vector2 desktopSpacing = new Vector2(15f, 15f);

        [Header("Padding per Device")]
        [SerializeField] private RectOffset mobilePadding;
        [SerializeField] private RectOffset tabletPadding;
        [SerializeField] private RectOffset desktopPadding;

        [Header("Constraint Settings")]
        [SerializeField] private bool adjustConstraintCount = false;
        [SerializeField] private int mobileConstraintCount = 4;
        [SerializeField] private int tabletConstraintCount = 6;
        [SerializeField] private int desktopConstraintCount = 8;

        private GridLayoutGroup gridLayout;
        private ResponsiveUIScaler responsiveScaler;
        private DeviceType currentDeviceType;

        private void Awake()
        {
            gridLayout = GetComponent<GridLayoutGroup>();
            FindResponsiveScaler();
        }

        private void Start()
        {
            ApplyResponsiveLayout();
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

            if (responsiveScaler == null)
            {
                Debug.LogWarning($"ResponsiveGridLayout on {gameObject.name} could not find ResponsiveUIScaler. " +
                                 "Add ResponsiveUIScaler to your Canvas for automatic device detection.");
            }
        }

        private void CheckForDeviceTypeChange()
        {
            if (responsiveScaler == null) return;

            DeviceType detectedDeviceType = responsiveScaler.GetCurrentDeviceType();

            if (detectedDeviceType != currentDeviceType)
            {
                currentDeviceType = detectedDeviceType;
                ApplyResponsiveLayout();
            }
        }

        private void ApplyResponsiveLayout()
        {
            if (responsiveScaler == null) return;

            DeviceType deviceType = responsiveScaler.GetCurrentDeviceType();

            ApplyCellSizeForDevice(deviceType);
            ApplySpacingForDevice(deviceType);
            ApplyPaddingForDevice(deviceType);

            if (adjustConstraintCount)
            {
                ApplyConstraintCountForDevice(deviceType);
            }
        }

        private void ApplyCellSizeForDevice(DeviceType deviceType)
        {
            Vector2 cellSize = deviceType switch
            {
                DeviceType.Mobile => mobileCellSize,
                DeviceType.Tablet => tabletCellSize,
                DeviceType.Desktop => desktopCellSize,
                _ => tabletCellSize
            };

            gridLayout.cellSize = cellSize;
        }

        private void ApplySpacingForDevice(DeviceType deviceType)
        {
            Vector2 spacing = deviceType switch
            {
                DeviceType.Mobile => mobileSpacing,
                DeviceType.Tablet => tabletSpacing,
                DeviceType.Desktop => desktopSpacing,
                _ => tabletSpacing
            };

            gridLayout.spacing = spacing;
        }

        private void ApplyPaddingForDevice(DeviceType deviceType)
        {
            RectOffset padding = deviceType switch
            {
                DeviceType.Mobile => mobilePadding ?? new RectOffset(5, 5, 5, 5),
                DeviceType.Tablet => tabletPadding ?? new RectOffset(10, 10, 10, 10),
                DeviceType.Desktop => desktopPadding ?? new RectOffset(15, 15, 15, 15),
                _ => tabletPadding ?? new RectOffset(10, 10, 10, 10)
            };

            gridLayout.padding = padding;
        }

        private void ApplyConstraintCountForDevice(DeviceType deviceType)
        {
            int constraintCount = deviceType switch
            {
                DeviceType.Mobile => mobileConstraintCount,
                DeviceType.Tablet => tabletConstraintCount,
                DeviceType.Desktop => desktopConstraintCount,
                _ => tabletConstraintCount
            };

            if (gridLayout.constraint == GridLayoutGroup.Constraint.FixedColumnCount ||
                gridLayout.constraint == GridLayoutGroup.Constraint.FixedRowCount)
            {
                gridLayout.constraintCount = constraintCount;
            }
        }

        public Vector2 GetCurrentCellSize()
        {
            if (responsiveScaler == null) return tabletCellSize;
            
            DeviceType deviceType = responsiveScaler.GetCurrentDeviceType();
            return deviceType switch
            {
                DeviceType.Mobile => mobileCellSize,
                DeviceType.Tablet => tabletCellSize,
                DeviceType.Desktop => desktopCellSize,
                _ => tabletCellSize
            };
        }
    }
}
