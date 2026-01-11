using System.Collections.Generic;
using Soulcast.Combat.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    public class TurnOrderDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Transform iconsContainer;

        [Header("Prefabs")]
        [SerializeField] private GameObject turnIconPrefab;

        [Header("Settings")]
        [SerializeField] private int maxDisplayedTurns = 8;
        [SerializeField] private Color currentTurnColor = Color.yellow;
        [SerializeField] private Color upcomingTurnColor = Color.white;

        private CombatManager combatManager;
        private List<TurnIcon> turnIcons = new List<TurnIcon>();

        public void Initialize(CombatManager manager)
        {
            combatManager = manager;
            UpdateTurnOrder();
        }

        public void UpdateTurnOrder()
        {
            if (combatManager == null)
                return;

            ClearIcons();

            var turnQueue = combatManager.GetTurnQueue();
            int displayCount = Mathf.Min(turnQueue.Count, maxDisplayedTurns);

            for (int i = 0; i < displayCount; i++)
            {
                var combatant = turnQueue[i];
                CreateTurnIcon(combatant, i == 0);
            }
        }

        private void CreateTurnIcon(CombatantController combatant, bool isCurrentTurn)
        {
            if (turnIconPrefab == null || iconsContainer == null)
                return;

            var iconObj = Instantiate(turnIconPrefab, iconsContainer);
            var turnIcon = iconObj.GetComponent<TurnIcon>();

            if (turnIcon != null)
            {
                turnIcon.Setup(combatant, isCurrentTurn, currentTurnColor, upcomingTurnColor);
                turnIcons.Add(turnIcon);
            }
        }

        private void ClearIcons()
        {
            foreach (var icon in turnIcons)
            {
                if (icon != null)
                {
                    Destroy(icon.gameObject);
                }
            }

            turnIcons.Clear();
        }
    }

    public class TurnIcon : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image backgroundImage;

        public void Setup(
            CombatantController combatant,
            bool isCurrentTurn,
            Color currentColor,
            Color upcomingColor)
        {
            if (nameText != null)
            {
                nameText.text = combatant.Monster.MonsterName;
            }

            if (backgroundImage != null)
            {
                backgroundImage.color = isCurrentTurn ? currentColor : upcomingColor;
            }
        }
    }
}
