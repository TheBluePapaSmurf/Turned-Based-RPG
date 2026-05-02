using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(Button))]
    public class MonsterItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image iconImage;
        [SerializeField] private Image elementIcon;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI fragmentAmountText;

        [Header("Element Backgrounds")]
        [SerializeField] private Sprite fireBackground;
        [SerializeField] private Sprite waterBackground;
        [SerializeField] private Sprite earthBackground;
        [SerializeField] private Sprite lightBackground;
        [Tooltip("Used for the Dark element type, shown as Void in the UI.")]
        [SerializeField] private Sprite voidBackground;

        [Header("Selection")]
        [SerializeField] private GameObject selectionHighlight;
        [SerializeField] private Image selectionHighlightImage;
        [SerializeField] private Color selectedHighlightColor = new Color(0.4f, 0.6f, 1f, 0.35f);
        
        [Header("Star Display")]
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;

        private MonsterInstance monsterInstance;
        private MonsterData fragmentMonsterData;
        private int fragmentAmount;
        private bool isFragmentDisplay;
        private Button button;
        private Sprite defaultBackgroundSprite;
        private Color defaultBackgroundColor;
        private bool hasCachedDefaultBackground;
        private bool isSelected;

        private void Awake()
        {
            CacheDefaultBackground();
            UpdateSelectionVisual();

            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OnClick);
            }
        }

        public void Setup(MonsterInstance monster)
        {
            monsterInstance = monster;
            isFragmentDisplay = false;
            UpdateDisplay();
        }

        public void SetupFragment(MonsterData monsterData, int amount, int stars)
        {
            fragmentMonsterData = monsterData;
            fragmentAmount = amount;
            isFragmentDisplay = true;
            UpdateFragmentDisplay(stars);
        }

        private void UpdateDisplay()
        {
            if (monsterInstance == null || monsterInstance.MonsterData == null)
            {
                Debug.LogWarning("[MonsterItem] Monster instance or data is null!");
                return;
            }

            MonsterData data = monsterInstance.MonsterData;

            Debug.Log($"[MonsterItem] Updating display for {data.MonsterName}. Icon: {monsterInstance.Icon}, IconImage assigned: {iconImage != null}");

            if (iconImage != null)
            {
                iconImage.sprite = monsterInstance.Icon;
                Debug.Log($"[MonsterItem] Set icon sprite to: {iconImage.sprite}. Enabled: {iconImage.enabled}");
            }
            else
            {
                Debug.LogWarning("[MonsterItem] iconImage is not assigned in the prefab!");
            }

            if (levelText != null)
            {
                levelText.text = $"{monsterInstance.CurrentLevel}";
            }

            if (fragmentAmountText != null)
            {
                fragmentAmountText.gameObject.SetActive(false);
            }

            UpdateStarDisplay(monsterInstance.CurrentStars);
            UpdateElementIcon(data.Element);
            UpdateElementBackground(data.Element);
        }

        private void UpdateFragmentDisplay(int stars)
        {
            if (fragmentMonsterData == null)
            {
                Debug.LogWarning("[MonsterItem] Fragment monster data is null!");
                return;
            }

            Debug.Log($"[MonsterItem] Updating fragment display for {fragmentMonsterData.MonsterName} x{fragmentAmount}");

            if (iconImage != null)
            {
                iconImage.sprite = fragmentMonsterData.Portrait;
            }

            if (levelText != null)
            {
                levelText.gameObject.SetActive(false);
            }

            if (fragmentAmountText != null)
            {
                fragmentAmountText.gameObject.SetActive(true);
                fragmentAmountText.text = $"x{fragmentAmount}";
            }

            UpdateStarDisplay(stars);
            UpdateElementIcon(fragmentMonsterData.Element);
            UpdateElementBackground(fragmentMonsterData.Element);
        }

        private void UpdateStarDisplay(int starCount)
        {
            if (starsContainer == null)
            {
                Debug.LogWarning("[MonsterItem] Stars container is not assigned!");
                return;
            }

            foreach (Transform child in starsContainer)
            {
                Destroy(child.gameObject);
            }

            if (starPrefab == null)
            {
                Debug.LogWarning("[MonsterItem] Star prefab is not assigned!");
                return;
            }

            for (int i = 0; i < starCount; i++)
            {
                Instantiate(starPrefab, starsContainer);
            }
        }

        private void UpdateElementIcon(ElementData elementData)
        {
            if (elementIcon == null)
            {
                return;
            }

            if (elementData != null && elementData.Icon != null)
            {
                elementIcon.sprite = elementData.Icon;
                elementIcon.enabled = true;
            }
            else
            {
                elementIcon.enabled = false;
            }
        }

        private void UpdateElementBackground(ElementData elementData)
        {
            CacheDefaultBackground();

            if (backgroundImage == null)
            {
                return;
            }

            Sprite backgroundSprite = GetBackgroundForElement(elementData);
            if (backgroundSprite != null)
            {
                backgroundImage.sprite = backgroundSprite;
                backgroundImage.color = Color.white;
                backgroundImage.enabled = true;
                return;
            }

            backgroundImage.sprite = defaultBackgroundSprite;
            backgroundImage.color = hasCachedDefaultBackground ? defaultBackgroundColor : Color.white;
        }

        private Sprite GetBackgroundForElement(ElementData elementData)
        {
            if (elementData == null)
            {
                return null;
            }

            return elementData.ElementType switch
            {
                ElementType.Fire => fireBackground,
                ElementType.Water => waterBackground,
                ElementType.Earth => earthBackground,
                ElementType.Light => lightBackground,
                ElementType.Dark => voidBackground,
                _ => null
            };
        }

        private void CacheDefaultBackground()
        {
            if (hasCachedDefaultBackground)
            {
                return;
            }

            if (backgroundImage == null)
            {
                backgroundImage = GetComponent<Image>();
            }

            if (backgroundImage == null)
            {
                return;
            }

            defaultBackgroundSprite = backgroundImage.sprite;
            defaultBackgroundColor = backgroundImage.color;
            hasCachedDefaultBackground = true;
        }

        public void OnClick()
        {
            MonsterSelectionItem selectionItem = GetComponent<MonsterSelectionItem>();
            
            if (selectionItem != null)
            {
                return;
            }
            
            if (monsterInstance != null)
            {
                if (MonsterInventoryUI.Instance != null)
                {
                    MonsterInventoryUI.Instance.ShowMonsterDetails(monsterInstance);
                }
                else if (InventoryUI.Instance != null)
                {
                    InventoryUI.Instance.ShowMonsterDetails(monsterInstance);
                }
                else
                {
                    Debug.LogWarning("[MonsterItem] No inventory UI instance found!");
                }
            }
        }

        public MonsterInstance GetMonsterInstance()
        {
            return monsterInstance;
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;
            UpdateSelectionVisual();
        }

        private void UpdateSelectionVisual()
        {
            if (selectionHighlight != null)
            {
                selectionHighlight.SetActive(isSelected);
            }

            if (selectionHighlightImage != null)
            {
                selectionHighlightImage.enabled = isSelected;
                selectionHighlightImage.color = selectedHighlightColor;
            }
        }
    }
}
