using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.Monsters;

namespace Soulcast.Combat.UI
{
    public class FloatingHealthBar : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Slider momentumSlider;
        [SerializeField] private Image hpFillImage;
        [SerializeField] private Image momentumFillImage;
        [SerializeField] private Image levelBackgroundImage;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI momentumText;
        [SerializeField] private Canvas canvas;
        [SerializeField] private StatusEffectIconManager effectIconManager;

        [Header("Parry Indicator")]
        [Tooltip("Niet meer gebruikt — de ParryIndicator is een aparte spawned prefab.")]
        [SerializeField] private ParryIndicator parryIndicator;

        [Header("Momentum Fill Colors")]
        [SerializeField] private Color momentumLowColor = new Color(0.2f, 0.5f, 1f, 1f);
        [SerializeField] private Color momentumHighColor = new Color(1f, 0.65f, 0f, 1f);
        [SerializeField] private Color momentumFullColor = new Color(1f, 0.2f, 0.2f, 1f);

        [Header("Settings")]
        [SerializeField] private Vector3 offset = new Vector3(0, 2.5f, 0);
        [SerializeField] private bool rotateToCamera = true;
        [SerializeField] private bool smoothTransition = true;
        [SerializeField] private float transitionSpeed = 5f;

        private const float MomentumMax = 100f;

        private CombatantController combatant;
        private Transform targetTransform;
        private UnityEngine.Camera mainCamera;

        private void Awake()
        {
            mainCamera = UnityEngine.Camera.main;

            if (canvas == null)
            {
                canvas = GetComponentInChildren<Canvas>();
            }
        }

        public void Initialize(CombatantController combatant, Transform monsterTransform)
        {
            this.combatant = combatant;
            this.targetTransform = monsterTransform;

            if (combatant != null && combatant.Monster != null)
            {
                InitializeSliders();
                UpdateElementColor();
                SubscribeToEvents();
                UpdateDisplay();
                UpdateEffectIcons();

                if (parryIndicator != null)
                    parryIndicator.Initialize(combatant, monsterTransform);
            }
        }

        private void InitializeSliders()
        {
            if (hpSlider != null && combatant != null)
            {
                hpSlider.minValue = 0;
                hpSlider.maxValue = combatant.Monster.Stats.MaxHealth;
                hpSlider.value = combatant.Monster.Stats.CurrentHealth;
                hpSlider.interactable = false;

                if (hpFillImage == null && hpSlider.fillRect != null)
                {
                    hpFillImage = hpSlider.fillRect.GetComponent<Image>();
                }
            }

            if (momentumSlider != null)
            {
                momentumSlider.minValue = 0;
                momentumSlider.maxValue = MomentumMax;
                momentumSlider.value = 0;
                momentumSlider.interactable = false;

                if (momentumFillImage == null && momentumSlider.fillRect != null)
                {
                    momentumFillImage = momentumSlider.fillRect.GetComponent<Image>();
                }
            }
        }

        private void UpdateElementColor()
        {
            if (levelBackgroundImage != null && combatant != null && combatant.Monster != null)
            {
                ElementType elementType = combatant.Monster.Element;
                Color elementColor = elementType.GetElementColor();
                levelBackgroundImage.color = elementColor;
            }
        }

        private void SubscribeToEvents()
        {
            combatant.Monster.StatusEffects.OnEffectAdded += (effect) => UpdateDisplay();
            combatant.Monster.StatusEffects.OnEffectRemoved += (effect) => UpdateDisplay();
            combatant.Monster.StatusEffects.OnEffectsChanged += UpdateEffectIcons;
        }

        private float targetMomentum;

        private void LateUpdate()
        {
            if (targetTransform != null)
            {
                transform.position = targetTransform.position + offset;

                if (rotateToCamera && mainCamera != null && canvas != null)
                {
                    canvas.transform.LookAt(
                        canvas.transform.position + mainCamera.transform.rotation * Vector3.forward,
                        mainCamera.transform.rotation * Vector3.up);
                }
            }

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (combatant == null || combatant.Monster == null) return;

            UpdateHP();
            UpdateMomentumVisuals();
            UpdateTexts();
        }

        private void UpdateHP()
        {
            if (hpSlider == null) return;

            MonsterStats stats = combatant.Monster.Stats;
            int currentHP = stats.CurrentHealth;
            float hpPercent = stats.GetHealthPercentage();

            if (smoothTransition)
                hpSlider.value = Mathf.Lerp(hpSlider.value, currentHP, Time.deltaTime * transitionSpeed);
            else
                hpSlider.value = currentHP;

            if (hpFillImage != null)
            {
                if (hpPercent > 0.5f)
                    hpFillImage.color = Color.green;
                else if (hpPercent > 0.25f)
                    hpFillImage.color = Color.yellow;
                else
                    hpFillImage.color = Color.red;
            }
        }

        private void UpdateMomentumVisuals()
        {
            if (momentumSlider == null) return;

            if (smoothTransition)
                momentumSlider.value = Mathf.Lerp(momentumSlider.value, targetMomentum, Time.deltaTime * transitionSpeed);
            else
                momentumSlider.value = targetMomentum;

            if (momentumFillImage != null)
            {
                float t = momentumSlider.value / MomentumMax;
                if (t >= 1f)
                    momentumFillImage.color = momentumFullColor;
                else if (t >= 0.5f)
                    momentumFillImage.color = Color.Lerp(momentumLowColor, momentumHighColor, (t - 0.5f) * 2f);
                else
                    momentumFillImage.color = Color.Lerp(Color.clear, momentumLowColor, t * 2f);
            }
        }

        /// <summary>
        /// Sets the momentum value directly (0–100). Call this from the momentum system later.
        /// </summary>
        public void SetMomentum(float value)
        {
            targetMomentum = Mathf.Clamp(value, 0f, MomentumMax);
            
            // If not smooth, apply instantly so UpdateMomentumVisuals uses it next frame
            if (!smoothTransition && momentumSlider != null)
            {
                momentumSlider.value = targetMomentum;
            }
        }

        private void UpdateTexts()
        {
            if (levelText != null)
                levelText.text = combatant.Monster.CurrentLevel.ToString();

            if (hpText != null)
            {
                MonsterStats stats = combatant.Monster.Stats;
                hpText.text = $"{stats.CurrentHealth}/{stats.MaxHealth}";
            }

            if (momentumText != null)
                momentumText.text = "";
        }

        private void UpdateEffectIcons()
        {
            if (effectIconManager != null && combatant != null && combatant.Monster != null)
            {
                effectIconManager.UpdateIcons(combatant.Monster.StatusEffects.ActiveEffects);
            }
        }

        private void OnDestroy()
        {
            if (combatant != null && combatant.Monster != null)
            {
                combatant.Monster.StatusEffects.OnEffectAdded -= (effect) => UpdateDisplay();
                combatant.Monster.StatusEffects.OnEffectRemoved -= (effect) => UpdateDisplay();
                combatant.Monster.StatusEffects.OnEffectsChanged -= UpdateEffectIcons;
            }
        }

        public void Hide()
        {
            if (canvas != null)
                canvas.gameObject.SetActive(false);
            else
                gameObject.SetActive(false);
        }

        public void Show()
        {
            if (canvas != null)
                canvas.gameObject.SetActive(true);
            else
                gameObject.SetActive(true);
        }
    }
}
