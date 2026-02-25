using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace Soulcast.UI
{
    [RequireComponent(typeof(Button))]
    public class SkillLevelButton : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Image backgroundImage;
        
        private Button button;
        private int level;

        public event Action<int> OnLevelButtonClicked;

        private void Awake()
        {
            button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OnButtonClicked);
            }
        }

        public void Initialize(int skillLevel)
        {
            level = skillLevel;
            
            if (levelText != null)
            {
                levelText.text = level.ToString();
            }
        }

        public void SetColor(Color color)
        {
            if (backgroundImage != null)
            {
                backgroundImage.color = color;
            }
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
            {
                button.interactable = interactable;
            }
        }

        private void OnButtonClicked()
        {
            OnLevelButtonClicked?.Invoke(level);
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
