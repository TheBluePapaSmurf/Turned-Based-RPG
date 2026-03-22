using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Soulcast.UI.InGameMenu.Panels
{
    /// <summary>
    /// Displays a single quest objective line in the quest detail popup.
    /// Shows a checkmark or bullet point and the objective description.
    /// </summary>
    public class QuestObjectiveRowUI : MonoBehaviour
    {
        [Header("Objective Elements")]
        [SerializeField] private TextMeshProUGUI objectiveText;
        [SerializeField] private Image checkmarkIcon;
        [SerializeField] private Image bulletIcon;

        [Header("Colors")]
        [SerializeField] private Color incompleteTextColor = new Color(0.8f, 0.8f, 0.8f);
        [SerializeField] private Color completeTextColor = new Color(0.4f, 0.8f, 0.4f);
        [SerializeField] private Color completedStrikethroughColor = new Color(0.5f, 0.5f, 0.5f);

        /// <summary>
        /// Sets up the objective row with text and completion state.
        /// </summary>
        public void Initialize(string text, bool isComplete)
        {
            if (objectiveText != null)
            {
                objectiveText.text = isComplete
                    ? $"<s>{text}</s>"
                    : text;

                objectiveText.color = isComplete ? completeTextColor : incompleteTextColor;
            }

            if (checkmarkIcon != null)
            {
                checkmarkIcon.gameObject.SetActive(isComplete);
            }

            if (bulletIcon != null)
            {
                bulletIcon.gameObject.SetActive(!isComplete);
            }
        }
    }
}
