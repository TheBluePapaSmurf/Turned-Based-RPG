using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Monsters;

namespace Soulcast.Inventory.UI
{
    public class SummonUI : MonoBehaviour
    {
        [Header("Summon Buttons")]
        [SerializeField] private SummonButton[] summonButtons;

        [Header("Result Display")]
        [SerializeField] private GameObject summonResultPanel;
        [SerializeField] private Image resultMonsterIcon;
        [SerializeField] private TextMeshProUGUI resultMonsterName;
        [SerializeField] private TextMeshProUGUI resultMonsterStars;
        [SerializeField] private Button closeResultButton;

        [Header("Feedback")]
        [SerializeField] private TextMeshProUGUI feedbackText;
        [SerializeField] private float feedbackDisplayDuration = 3f;

        private float feedbackTimer;

        private void OnEnable()
        {
            SummonSystem.OnMonsterSummoned += HandleMonsterSummoned;
            SummonSystem.OnSummonFailed += HandleSummonFailed;
            InventoryManager.OnSoulStoneChanged += HandleSoulStoneChanged;

            if (closeResultButton != null)
                closeResultButton.onClick.AddListener(HideResultPanel);

            if (summonResultPanel != null)
                summonResultPanel.SetActive(false);

            UpdateAllButtons();
        }

        private void OnDisable()
        {
            SummonSystem.OnMonsterSummoned -= HandleMonsterSummoned;
            SummonSystem.OnSummonFailed -= HandleSummonFailed;
            InventoryManager.OnSoulStoneChanged -= HandleSoulStoneChanged;

            if (closeResultButton != null)
                closeResultButton.onClick.RemoveListener(HideResultPanel);
        }

        private void Update()
        {
            if (feedbackTimer > 0)
            {
                feedbackTimer -= Time.deltaTime;
                if (feedbackTimer <= 0 && feedbackText != null)
                {
                    feedbackText.gameObject.SetActive(false);
                }
            }
        }

        private void HandleMonsterSummoned(MonsterInstance monster, SoulStoneData soulStone)
        {
            ShowResultPanel(monster);
            UpdateAllButtons();
        }

        private void HandleSummonFailed(SoulStoneData soulStone, string errorMessage)
        {
            ShowFeedback(errorMessage, Color.red);
        }

        private void HandleSoulStoneChanged(SoulStoneData soulStone, int newAmount)
        {
            UpdateAllButtons();
        }

        private void UpdateAllButtons()
        {
            if (summonButtons == null)
                return;

            foreach (var button in summonButtons)
            {
                if (button != null)
                    button.UpdateDisplay();
            }
        }

        private void ShowResultPanel(MonsterInstance monster)
        {
            if (summonResultPanel == null)
                return;

            summonResultPanel.SetActive(true);

            if (resultMonsterIcon != null && monster.MonsterData.Portrait != null)
                resultMonsterIcon.sprite = monster.MonsterData.Portrait;

            if (resultMonsterName != null)
                resultMonsterName.text = monster.MonsterName;

            if (resultMonsterStars != null)
            {
                string stars = new string('★', monster.CurrentStars);
                resultMonsterStars.text = stars;
            }

            ShowFeedback($"Je hebt {monster.MonsterName} gesummoned!", Color.green);
        }

        private void HideResultPanel()
        {
            if (summonResultPanel != null)
                summonResultPanel.SetActive(false);
        }

        private void ShowFeedback(string message, Color color)
        {
            if (feedbackText == null)
                return;

            feedbackText.text = message;
            feedbackText.color = color;
            feedbackText.gameObject.SetActive(true);
            feedbackTimer = feedbackDisplayDuration;
        }
    }
}
