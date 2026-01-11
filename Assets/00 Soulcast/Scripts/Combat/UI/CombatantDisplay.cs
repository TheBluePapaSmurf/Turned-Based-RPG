using System.Collections.Generic;
using Soulcast.Combat.Core;
using Soulcast.Combat.Systems;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    public class CombatantDisplay : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private Image hpFillImage;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private Image energyFillImage;
        [SerializeField] private TextMeshProUGUI energyText;
        [SerializeField] private Transform statusEffectsContainer;
        [SerializeField] private GameObject skillButtonsPanel;

        [Header("Prefabs")]
        [SerializeField] private GameObject statusEffectIconPrefab;
        [SerializeField] private GameObject skillButtonPrefab;

        [Header("Settings")]
        [SerializeField] private Color hpColor = Color.green;
        [SerializeField] private Color hpLowColor = Color.red;
        [SerializeField] private float hpLowThreshold = 0.3f;
        [SerializeField] private Color energyColor = Color.cyan;
        [SerializeField] private float barUpdateSpeed = 5f;

        private CombatantController combatant;
        private bool isPlayerTeam;
        private Dictionary<StatusEffectType, StatusEffectIcon> statusIcons = 
            new Dictionary<StatusEffectType, StatusEffectIcon>();
        private List<SkillButton> skillButtons = new List<SkillButton>();

        private float targetHpFill = 1f;
        private float targetEnergyFill = 1f;

        public void Initialize(CombatantController combatant, bool isPlayerTeam)
        {
            this.combatant = combatant;
            this.isPlayerTeam = isPlayerTeam;

            if (nameText != null)
            {
                nameText.text = combatant.Monster.MonsterName;
            }

            CreateSkillButtons();
            SubscribeToEvents();
            UpdateDisplay();
        }

        private void OnDestroy()
        {
            UnsubscribeFromEvents();
        }

        private void Update()
        {
            SmoothUpdateBars();
        }

        private void SubscribeToEvents()
        {
            if (combatant != null && combatant.Monster != null)
            {
                combatant.Monster.StatusEffects.OnEffectAdded += HandleEffectAdded;
                combatant.Monster.StatusEffects.OnEffectRemoved += HandleEffectRemoved;
                combatant.Monster.StatusEffects.OnEffectsChanged += UpdateStatusEffects;
            }
        }

        private void UnsubscribeFromEvents()
        {
            if (combatant != null && combatant.Monster != null && combatant.Monster.StatusEffects != null)
            {
                combatant.Monster.StatusEffects.OnEffectAdded -= HandleEffectAdded;
                combatant.Monster.StatusEffects.OnEffectRemoved -= HandleEffectRemoved;
                combatant.Monster.StatusEffects.OnEffectsChanged -= UpdateStatusEffects;
            }
        }

        public void UpdateDisplay()
        {
            if (combatant == null || combatant.Monster == null)
                return;

            UpdateHealthBar();
            UpdateEnergyBar();
            UpdateStatusEffects();
            UpdateSkillButtons();
        }

        private void UpdateHealthBar()
        {
            var stats = combatant.Monster.Stats;
            int currentHP = stats.CurrentHP;
            int maxHP = stats.MaxHealth;

            targetHpFill = maxHP > 0 ? (float)currentHP / maxHP : 0f;

            if (hpText != null)
            {
                hpText.text = $"{currentHP}/{maxHP}";
            }

            Color fillColor = targetHpFill <= hpLowThreshold ? hpLowColor : hpColor;
            if (hpFillImage != null)
            {
                hpFillImage.color = fillColor;
            }
        }

        private void UpdateEnergyBar()
        {
            int currentEnergy = combatant.CurrentEnergy;
            int maxEnergy = combatant.MaxEnergy;

            targetEnergyFill = maxEnergy > 0 ? (float)currentEnergy / maxEnergy : 0f;

            if (energyText != null)
            {
                energyText.text = $"{currentEnergy}/{maxEnergy}";
            }
        }

        private void SmoothUpdateBars()
        {
            if (hpFillImage != null)
            {
                hpFillImage.fillAmount = Mathf.Lerp(
                    hpFillImage.fillAmount,
                    targetHpFill,
                    Time.deltaTime * barUpdateSpeed
                );
            }

            if (energyFillImage != null)
            {
                energyFillImage.fillAmount = Mathf.Lerp(
                    energyFillImage.fillAmount,
                    targetEnergyFill,
                    Time.deltaTime * barUpdateSpeed
                );
            }
        }

        private void HandleEffectAdded(StatusEffect effect)
        {
            CreateStatusIcon(effect);
        }

        private void HandleEffectRemoved(StatusEffect effect)
        {
            RemoveStatusIcon(effect.Type);
        }

        private void UpdateStatusEffects()
        {
            ClearStatusIcons();

            if (combatant != null && combatant.Monster != null)
            {
                foreach (var effect in combatant.Monster.ActiveStatusEffects)
                {
                    CreateStatusIcon(effect);
                }
            }
        }

        private void CreateStatusIcon(StatusEffect effect)
        {
            if (statusEffectsContainer == null || statusEffectIconPrefab == null)
                return;

            if (statusIcons.ContainsKey(effect.Type))
            {
                statusIcons[effect.Type].UpdateEffect(effect);
                return;
            }

            var iconGO = Instantiate(statusEffectIconPrefab, statusEffectsContainer);
            var icon = iconGO.GetComponent<StatusEffectIcon>();

            if (icon != null)
            {
                icon.Initialize(effect);
                statusIcons[effect.Type] = icon;
            }
        }

        private void RemoveStatusIcon(StatusEffectType effectType)
        {
            if (statusIcons.ContainsKey(effectType))
            {
                var icon = statusIcons[effectType];
                statusIcons.Remove(effectType);

                if (icon != null)
                {
                    Destroy(icon.gameObject);
                }
            }
        }

        private void ClearStatusIcons()
        {
            foreach (var icon in statusIcons.Values)
            {
                if (icon != null)
                {
                    Destroy(icon.gameObject);
                }
            }

            statusIcons.Clear();
        }

        private void CreateSkillButtons()
        {
            if (!isPlayerTeam || skillButtonsPanel == null || skillButtonPrefab == null)
            {
                if (skillButtonsPanel != null)
                {
                    skillButtonsPanel.SetActive(false);
                }
                return;
            }

            var skills = combatant.Monster.MonsterData.Skills;

            foreach (var skill in skills)
            {
                if (skill.SkillType == Data.SkillType.Passive)
                    continue;

                var buttonGO = Instantiate(skillButtonPrefab, skillButtonsPanel.transform);
                var button = buttonGO.GetComponent<SkillButton>();

                if (button != null)
                {
                    button.Initialize(skill, combatant);
                    skillButtons.Add(button);
                }
            }

            skillButtonsPanel.SetActive(false);
        }

        private void UpdateSkillButtons()
        {
            foreach (var button in skillButtons)
            {
                if (button != null)
                {
                    button.UpdateButton();
                }
            }
        }

        public void ShowSkillButtons()
        {
            if (skillButtonsPanel != null)
            {
                skillButtonsPanel.SetActive(true);
                UpdateSkillButtons();
            }
        }

        public void HideSkillButtons()
        {
            if (skillButtonsPanel != null)
            {
                skillButtonsPanel.SetActive(false);
            }
        }
    }
}
