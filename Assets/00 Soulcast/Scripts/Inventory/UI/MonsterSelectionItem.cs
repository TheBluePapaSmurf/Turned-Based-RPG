using UnityEngine;
using UnityEngine.UI;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(Button))]
    public class MonsterSelectionItem : MonoBehaviour
    {
        [Header("Selection Visual")]
        [SerializeField] private GameObject selectionIndicator;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Color normalColor = new Color(0.2f, 0.2f, 0.25f, 1f);
        [SerializeField] private Color selectedColor = new Color(0.4f, 0.6f, 1f, 1f);

        public MonsterInstance MonsterInstance { get; private set; }
        
        private Button button;
        private MonsterSelectionScrollView scrollView;

        public void Initialize(MonsterInstance monster, MonsterSelectionScrollView scrollView)
        {
            MonsterInstance = monster;
            this.scrollView = scrollView;

            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnButtonClicked);
            }

            SetSelected(false);
        }

        private void OnButtonClicked()
        {
            if (scrollView != null && MonsterInstance != null)
            {
                scrollView.SelectMonster(MonsterInstance);
            }
        }

        public void SetSelected(bool isSelected)
        {
            if (selectionIndicator != null)
            {
                selectionIndicator.SetActive(isSelected);
            }

            if (backgroundImage != null)
            {
                backgroundImage.color = isSelected ? selectedColor : normalColor;
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnButtonClicked);
            }
        }
    }
}
