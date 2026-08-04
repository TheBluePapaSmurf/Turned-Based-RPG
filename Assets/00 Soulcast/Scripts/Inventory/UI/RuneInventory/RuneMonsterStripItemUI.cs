using System;
using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Inventory.UI
{
    [RequireComponent(typeof(Button))]
    public class RuneMonsterStripItemUI : MonoBehaviour
    {
        private const string LevelFormat = "{0}";

        public event Action<RuneMonsterStripItemUI> OnClicked;

        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image background;
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image elementIconImage;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Transform starsContainer;
        [SerializeField] private GameObject starPrefab;
        [SerializeField] private GameObject selectedRoot;

        [Header("Colors")]
        [SerializeField] private Color normalColor = new Color(0.08f, 0.17f, 0.22f, 0.96f);
        [SerializeField] private Color selectedColor = new Color(0.25f, 0.54f, 0.8f, 0.98f);

        private MonsterInstance _monster;

        public MonsterInstance Monster => _monster;

        private void Awake()
        {
            ResolveLocalReferences();

            if (button != null)
            {
                button.onClick.AddListener(HandleClick);
            }
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(HandleClick);
            }
        }

        public void Setup(MonsterInstance monster, bool selected)
        {
            _monster = monster;
            UpdateDisplay();
            SetSelected(selected);
        }

        public void SetSelected(bool selected)
        {
            if (background != null)
            {
                background.color = selected ? selectedColor : normalColor;
            }

            if (selectedRoot != null)
            {
                selectedRoot.SetActive(selected);
            }
        }

        private void UpdateDisplay()
        {
            if (_monster == null)
            {
                return;
            }

            if (portraitImage != null)
            {
                portraitImage.sprite = _monster.Icon;
                portraitImage.enabled = _monster.Icon != null;
                portraitImage.preserveAspect = true;
            }

            if (elementIconImage != null)
            {
                Sprite elementIcon = _monster.MonsterData.Element != null ? _monster.MonsterData.Element.Icon : null;
                elementIconImage.sprite = elementIcon;
                elementIconImage.enabled = elementIcon != null;
                elementIconImage.preserveAspect = true;
            }

            if (levelText != null)
            {
                levelText.text = string.Format(LevelFormat, _monster.CurrentLevel);
            }

            UpdateStars();
        }

        private void UpdateStars()
        {
            if (starsContainer == null)
            {
                return;
            }

            for (int i = starsContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(starsContainer.GetChild(i).gameObject);
            }

            if (starPrefab == null || _monster == null)
            {
                return;
            }

            int starCount = Mathf.Clamp(_monster.CurrentStars, 0, GameConstants.Stars.MaxStars);
            for (int i = 0; i < starCount; i++)
            {
                GameObject starObject = Instantiate(starPrefab, starsContainer);
                starObject.SetActive(true);
            }
        }

        private void HandleClick()
        {
            OnClicked?.Invoke(this);
        }

        private void ResolveLocalReferences()
        {
            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (background == null)
            {
                background = GetComponent<Image>();
            }
        }
    }
}
