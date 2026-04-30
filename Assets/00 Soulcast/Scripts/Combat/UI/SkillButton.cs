using DG.Tweening;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    public class SkillButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI References")]
        [SerializeField] private Button button;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI skillNameText;
        [SerializeField] private TextMeshProUGUI cooldownText;
        [SerializeField] private GameObject tooltipPanel;
        [SerializeField] private TextMeshProUGUI tooltipTitleText;
        [SerializeField] private TextMeshProUGUI tooltipDescriptionText;
        [SerializeField] private TextMeshProUGUI tooltipCooldownText;
        [SerializeField] private GameObject disabledOverlay;

        [Header("Colors")]
        [SerializeField] private Color availableColor = Color.white;
        [SerializeField] private Color unavailableColor = Color.gray;
        [SerializeField] private Color passiveColor = new Color(0.7f, 0.9f, 1f, 1f);

        [Header("Tooltip Animation")]
        [Tooltip("Duur van de tooltip slide-in en fade-in animatie")]
        [SerializeField] private float tooltipInDuration = 0.2f;
        [Tooltip("Horizontale afstand waarvan de tooltip inschuift (in pixels, positief = van links)")]
        [SerializeField] private float tooltipSlideOffsetX = -30f;
        [Tooltip("Easing van de tooltip slide-in animatie")]
        [SerializeField] private Ease tooltipEase = Ease.OutCubic;

        [Header("Hover Animation")]
        [Tooltip("Schaalfactor op hover (1.2 = 20% groter)")]
        [SerializeField] private float hoverScale = 1.2f;
        [Tooltip("Hoe ver de button omhoog beweegt in local space op hover")]
        [SerializeField] private float hoverLiftY = 20f;
        [Tooltip("Hoe ver de button naar de camera toe beweegt in local Z op hover")]
        [SerializeField] private float hoverLiftZ = -30f;
        [Tooltip("Duur van de hover in/out animatie")]
        [SerializeField] private float hoverDuration = 0.15f;
        [Tooltip("Easing van de hover animatie")]
        [SerializeField] private Ease hoverEase = Ease.OutBack;
        [Tooltip("Draai de button naar de camera op hover (annuleert de canvas rotationOffset)")]
        [SerializeField] private bool facesCameraOnHover = true;

        private SkillData skill;
        private CombatantController caster;
        private ElementType elementType = ElementType.Neutral;
        private bool isUsable = false;
        private bool isPassive = false;

        // Cached rest-state transform values, set when the slide-in animation completes
        private Vector3 restLocalPosition;
        private Vector3 restLocalScale;
        private Vector3 restLocalEuler;
        private bool restStateCached = false;

        // Tooltip animation state
        private CanvasGroup tooltipCanvasGroup;
        private RectTransform tooltipRectTransform;
        private Vector2 tooltipAnchoredPositionRest;

        public SkillData Skill => skill;
        public System.Action<SkillData> OnSkillSelected;

        private void Awake()
        {
            restLocalPosition = transform.localPosition;
            restLocalScale    = transform.localScale;
            restLocalEuler    = transform.localEulerAngles;
        }

        public void SetAsPassive(bool passive)
        {
            isPassive = passive;
        }

        public void Initialize(SkillData skillData, CombatantController combatant)
        {
            skill = skillData;
            caster = combatant;
            elementType = combatant != null && combatant.Monster != null ? combatant.Monster.Element : ElementType.Neutral;

            Debug.Log($"SkillButton.Initialize: GameObject={gameObject.name}, Skill={skill.GetSkillName(elementType)}, Element={elementType}");

            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (button != null)
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(OnButtonClicked);
            }

            if (skillNameText != null)
            {
                skillNameText.text = skill.GetSkillName(elementType);
            }

            if (iconImage != null)
            {
                Sprite icon = skill.GetIcon(elementType);
                if (icon != null)
                {
                    iconImage.sprite = icon;
                    iconImage.color = Color.white;
                    Debug.Log($"SkillButton: Set icon for {skill.GetSkillName(elementType)} - Icon: {icon.name}");
                }
                else
                {
                    iconImage.sprite = null;
                    iconImage.color = new Color(0.5f, 0.7f, 1f, 0.5f);
                    Debug.LogWarning($"SkillButton: {skill.GetSkillName(elementType)} has NO ICON!");
                }
            }
            else
            {
                Debug.LogError($"SkillButton: iconImage is NULL for {skill.GetSkillName(elementType)}!");
            }

            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
                InitializeTooltipComponents();
            }

            UpdateButton();
        }

        private void OnDestroy()
        {
            if (button != null)
            {
                button.onClick.RemoveListener(OnButtonClicked);
            }
        }

        public void UpdateButton()
        {
            if (caster == null || skill == null)
                return;

            if (isPassive)
            {
                isUsable = false;

                if (button != null)
                {
                    button.interactable = false;
                }

                if (iconImage != null)
                {
                    iconImage.color = passiveColor;
                }

                if (disabledOverlay != null)
                {
                    disabledOverlay.SetActive(false);
                }

                if (cooldownText != null)
                {
                    cooldownText.text = "";
                }
            }
            else
            {
                isUsable = caster.CanUseSkill(skill);

                if (button != null)
                {
                    button.interactable = isUsable;
                }

                if (iconImage != null)
                {
                    iconImage.color = isUsable ? availableColor : unavailableColor;
                }

                if (disabledOverlay != null)
                {
                    disabledOverlay.SetActive(!isUsable);
                }

                if (cooldownText != null)
                {
                    int remaining = caster.GetCooldown(skill);
                    cooldownText.text = remaining > 0 ? remaining.ToString() : "";
                }
            }

            UpdateTooltip();
        }

        private void UpdateTooltip()
        {
            if (skill == null)
                return;

            if (tooltipTitleText != null)
            {
                tooltipTitleText.text = skill.GetSkillName(elementType);
            }

            if (tooltipCooldownText != null)
            {
                if (isPassive || skill.CooldownTurns == 0)
                {
                    tooltipCooldownText.text = "";
                }
                else if (caster != null)
                {
                    int remaining = caster.GetCooldown(skill);
                    tooltipCooldownText.text = remaining > 0
                        ? $"Cooldown: {remaining} turn(s) remaining"
                        : $"Cooldown: {skill.CooldownTurns} turn(s)";
                }
            }

            if (tooltipDescriptionText != null)
            {
                string tooltip = $"<b>{skill.GetSkillName(elementType)}</b>\n\n";
                tooltip += $"{skill.GetDescription(elementType)}\n\n";
                
                if (isPassive)
                {
                    tooltip += "<color=#88DDFF>PASSIVE</color>\n";
                    tooltip += $"Trigger: {GetPassiveTriggerText(skill.PassiveTrigger)}\n";
                }
                else
                {
                    tooltip += $"Type: {skill.SkillType}\n";
                    tooltip += $"Target: {skill.TargetType}\n";

                    if (skill.CooldownTurns > 0)
                    {
                        tooltip += $"Cooldown: {skill.CooldownTurns} turn(s)\n";
                    }
                }

                if (skill.Effects != null && skill.Effects.Count > 0)
                {
                    tooltip += "\nEffects:\n";
                    foreach (var effect in skill.Effects)
                    {
                        tooltip += $"- {effect.GetEffectDescription()}\n";
                    }
                }

                if (!isPassive && !isUsable && caster != null)
                {
                    int remaining = caster.GetCooldown(skill);
                    if (remaining > 0)
                    {
                        tooltip += $"\n<color=red>On cooldown ({remaining} turn(s) remaining)</color>";
                    }
                    else if (!caster.Monster.CanUseSkill())
                    {
                        tooltip += "\n<color=red>Cannot use skills (Silenced/Stunned)</color>";
                    }
                }

                tooltipDescriptionText.text = tooltip;
            }
        }

        private void OnButtonClicked()
        {
            if (isUsable)
            {
                OnSkillSelected?.Invoke(skill);
            }
        }

        /// <summary>
        /// Immediately kills all active tweens and snaps scale and rotation back to rest state.
        /// Position is intentionally NOT reset — the VerticalLayoutGroup controls it.
        /// </summary>
        public void ForceExitHover()
        {
            RectTransform rect = GetComponent<RectTransform>();
            if (rect == null) return;

            rect.DOKill();

            // Only restore scale if the rest state was successfully cached after an intro animation.
            // If not yet cached, default to Vector3.one to avoid a zero-scale button.
            rect.localScale = restStateCached && restLocalScale.sqrMagnitude > 0.01f
                ? restLocalScale
                : Vector3.one;

            rect.localEulerAngles = restLocalEuler;
        }

        /// <summary>
        /// Caches the current local transform as the rest state for hover animations.
        /// Call this after the slide-in intro animation has finished.
        /// </summary>
        public void CacheRestState()
        {
            restLocalPosition = transform.localPosition;

            // Only cache scale if it is valid — prevents locking in a zero or near-zero scale
            // if the tween was killed mid-animation and the scale was in a bad state.
            if (transform.localScale.sqrMagnitude > 0.01f)
                restLocalScale = transform.localScale;

            restLocalEuler  = transform.localEulerAngles;
            restStateCached = true;
        }

        /// <summary>
        /// Plays the background image fade-in and spin animations for the panel intro.
        /// Called by SkillPanel after the initial slide delay so all effects are coordinated.
        /// </summary>
        /// <param name="delay">Total delay before this button's intro starts (slide stagger + intro delay).</param>
        /// <param name="duration">Duration of the fade and spin.</param>
        /// <param name="spinCount">Number of full 360-degree spins.</param>
        public void PlayIntroEffects(float delay, float duration, int spinCount)
        {
            // Fade in the background image from transparent
            if (backgroundImage != null)
            {
                Color startColor = backgroundImage.color;
                startColor.a = 0f;
                backgroundImage.color = startColor;

                backgroundImage.DOFade(1f, duration)
                    .SetDelay(delay)
                    .SetUpdate(true);
            }

            // Spin the button around the Z axis
            float totalSpinDegrees = 360f * spinCount;
            RectTransform rect = GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.localEulerAngles = Vector3.zero;
                rect.DOLocalRotate(new Vector3(0f, 0f, -totalSpinDegrees), duration, RotateMode.FastBeyond360)
                    .SetDelay(delay)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (tooltipPanel != null && skill != null)
            {
                UpdateTooltip();
                ShowTooltip();
            }

            PlayHoverEnter();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            HideTooltip();
            PlayHoverExit();
        }

        /// <summary>Animates the button toward the camera: scale up, lift, and optionally face the camera.</summary>
        private void PlayHoverEnter()
        {
            RectTransform rect = GetComponent<RectTransform>();
            if (rect == null) return;

            rect.DOKill();

            Vector3 hoverPosition = restLocalPosition + new Vector3(0f, hoverLiftY, hoverLiftZ);

            rect.DOLocalMove(hoverPosition, hoverDuration)
                .SetEase(hoverEase)
                .SetUpdate(true);

            rect.DOScale(restLocalScale * hoverScale, hoverDuration)
                .SetEase(hoverEase)
                .SetUpdate(true);

            if (facesCameraOnHover)
            {
                // Rotate to local zero so the button aligns perfectly with the screen,
                // nullifying any rotationOffset applied to the parent canvas.
                rect.DOLocalRotate(Vector3.zero, hoverDuration)
                    .SetEase(hoverEase)
                    .SetUpdate(true);
            }
        }

        /// <summary>Reverts all hover transforms back to the cached rest state.</summary>
        private void PlayHoverExit()
        {
            RectTransform rect = GetComponent<RectTransform>();
            if (rect == null) return;

            rect.DOKill();

            rect.DOLocalMove(restLocalPosition, hoverDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true);

            rect.DOScale(restLocalScale, hoverDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true);

            if (facesCameraOnHover)
            {
                rect.DOLocalRotate(restLocalEuler, hoverDuration)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true);
            }
        }

        /// <summary>Ensures the tooltip has a CanvasGroup and caches its RectTransform and rest position.</summary>
        private void InitializeTooltipComponents()
        {
            tooltipRectTransform = tooltipPanel.GetComponent<RectTransform>();

            tooltipCanvasGroup = tooltipPanel.GetComponent<CanvasGroup>();
            if (tooltipCanvasGroup == null)
                tooltipCanvasGroup = tooltipPanel.AddComponent<CanvasGroup>();

            // Cache the rest position once while the panel is still inactive (layout is already baked)
            if (tooltipRectTransform != null)
                tooltipAnchoredPositionRest = tooltipRectTransform.anchoredPosition;
        }

        /// <summary>Activates the tooltip panel and plays the slide-in + fade-in intro animation.</summary>
        private void ShowTooltip()
        {
            if (tooltipPanel == null) return;

            tooltipPanel.SetActive(true);

            if (tooltipCanvasGroup == null || tooltipRectTransform == null)
            {
                // Fallback: no animation components — just show it
                return;
            }

            // Kill any running tooltip tween before starting a new one
            tooltipCanvasGroup.DOKill();
            tooltipRectTransform.DOKill();

            // Start fully transparent and offset to the left
            tooltipCanvasGroup.alpha = 0f;
            tooltipRectTransform.anchoredPosition = tooltipAnchoredPositionRest + new Vector2(tooltipSlideOffsetX, 0f);

            // Fade in
            tooltipCanvasGroup.DOFade(1f, tooltipInDuration)
                .SetEase(tooltipEase)
                .SetUpdate(true);

            // Slide to rest position
            tooltipRectTransform.DOAnchorPos(tooltipAnchoredPositionRest, tooltipInDuration)
                .SetEase(tooltipEase)
                .SetUpdate(true);
        }

        /// <summary>Immediately hides the tooltip panel without animation.</summary>
        public void HideTooltip()
        {
            if (tooltipPanel == null) return;

            if (tooltipCanvasGroup != null)
                tooltipCanvasGroup.DOKill();

            if (tooltipRectTransform != null)
                tooltipRectTransform.DOKill();

            tooltipPanel.SetActive(false);
        }

        private string GetPassiveTriggerText(PassiveTriggerType trigger)
        {
            return trigger switch
            {
                PassiveTriggerType.AlwaysActive => "Always Active",
                PassiveTriggerType.OnBattleStart => "At Battle Start",
                PassiveTriggerType.OnTurnStart => "At Turn Start",
                PassiveTriggerType.OnTurnEnd => "At Turn End",
                PassiveTriggerType.WhenAttacked => "When Attacked",
                PassiveTriggerType.WhenAttacking => "When Attacking",
                PassiveTriggerType.OnKill => "On Kill",
                PassiveTriggerType.OnAllyDeath => "When Ally Dies",
                PassiveTriggerType.WhenHPHigh => "When HP High",
                PassiveTriggerType.WhenHPLow => "When HP Low",
                PassiveTriggerType.WhenFullHP => "When Full HP",
                PassiveTriggerType.WhenCriticalHP => "When Critical HP",
                _ => trigger.ToString()
            };
        }
    }
}
