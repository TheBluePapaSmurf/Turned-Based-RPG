using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Soulcast.Arena.UI.Data;

namespace Soulcast.Arena.UI
{
    [RequireComponent(typeof(Button))]
    public class ArenaMonsterSelectionCardView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image portraitImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI elementText;
        [SerializeField] private TextMeshProUGUI rarityText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private GameObject selectedIndicator;

        [Header("Style")]
        [SerializeField] private Color normalColor = new Color(0.118f, 0.075f, 0.263f, 1f);
        [SerializeField] private Color selectedColor = new Color(0.541f, 0.309f, 1f, 1f);
        [SerializeField] private Color textColor = new Color(0.878f, 0.878f, 0.984f, 1f);
        [SerializeField] private Color accentColor = new Color(1f, 0.843f, 0f, 1f);

        private Action<ArenaMonsterUiData, ArenaMonsterSelectionCardView> onClicked;
        private bool isSelected;

        public ArenaMonsterUiData MonsterData { get; private set; }

        private void Awake()
        {
            ResolveReferences();

            if (button != null)
                button.onClick.AddListener(HandleClicked);
        }

        private void OnDestroy()
        {
            if (button != null)
                button.onClick.RemoveListener(HandleClicked);
        }

        public void Bind(ArenaMonsterUiData monsterData, bool selected, Action<ArenaMonsterUiData, ArenaMonsterSelectionCardView> clickedCallback)
        {
            MonsterData = monsterData;
            onClicked = clickedCallback;

            if (nameText != null)
            {
                nameText.text = monsterData != null ? monsterData.DisplayName : "Unknown";
                nameText.color = textColor;
            }

            if (elementText != null)
            {
                elementText.text = monsterData != null ? monsterData.Element : string.Empty;
                elementText.color = textColor;
            }

            if (rarityText != null)
            {
                rarityText.text = monsterData != null ? $"{monsterData.RarityStars} Stars" : string.Empty;
                rarityText.color = accentColor;
            }

            if (levelText != null)
            {
                levelText.text = monsterData != null ? $"Lv.{monsterData.Level} | Evo {monsterData.EvolutionStage}" : string.Empty;
                levelText.color = textColor;
            }

            if (portraitImage != null)
            {
                portraitImage.sprite = monsterData != null ? monsterData.Portrait : null;
                portraitImage.enabled = monsterData != null && monsterData.Portrait != null;
                portraitImage.color = Color.white;
            }

            SetSelected(selected);
        }

        public void SetSelected(bool selected)
        {
            isSelected = selected;

            if (selectedIndicator != null)
                selectedIndicator.SetActive(selected);

            if (backgroundImage != null)
                backgroundImage.color = selected ? selectedColor : normalColor;
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
                button.interactable = interactable;
        }

        private void HandleClicked()
        {
            onClicked?.Invoke(MonsterData, this);
        }

        private void ResolveReferences()
        {
            if (button == null)
                button = GetComponent<Button>();

            if (backgroundImage == null)
                backgroundImage = GetComponent<Image>();
        }

        private void OnValidate()
        {
            ResolveReferences();
            SetSelected(isSelected);
        }
    }
}
