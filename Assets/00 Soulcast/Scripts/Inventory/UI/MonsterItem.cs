using UnityEngine;
using UnityEngine.UI;
using TMPro;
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
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI fragmentAmountText;
        
        [Header("Star Display")]
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;

        private MonsterInstance monsterInstance;
        private MonsterData fragmentMonsterData;
        private int fragmentAmount;
        private bool isFragmentDisplay;
        private Button button;

        private void Awake()
        {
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
                levelText.text = $"Lv.{monsterInstance.CurrentLevel}";
            }

            if (fragmentAmountText != null)
            {
                fragmentAmountText.gameObject.SetActive(false);
            }

            UpdateStarDisplay(monsterInstance.CurrentStars);
            UpdateElementIcon(data.Element);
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
    }
}
