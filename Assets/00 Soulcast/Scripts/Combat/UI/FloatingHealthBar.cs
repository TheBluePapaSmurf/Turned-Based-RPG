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
        [SerializeField] private Slider energySlider;
        [SerializeField] private Image hpFillImage;
        [SerializeField] private Image energyFillImage;
        [SerializeField] private Image levelBackgroundImage;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private TextMeshProUGUI energyText;
        [SerializeField] private Canvas canvas;
        [SerializeField] private StatusEffectIconManager effectIconManager;

        [Header("Settings")]
        [SerializeField] private Vector3 offset = new Vector3(0, 2.5f, 0);
        [SerializeField] private bool rotateToCamera = true;
        [SerializeField] private bool smoothTransition = true;
        [SerializeField] private float transitionSpeed = 5f;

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

            if (energySlider != null && combatant != null)
            {
                energySlider.minValue = 0;
                energySlider.maxValue = combatant.MaxEnergy;
                energySlider.value = combatant.CurrentEnergy;
                energySlider.interactable = false;

                if (energyFillImage == null && energySlider.fillRect != null)
                {
                    energyFillImage = energySlider.fillRect.GetComponent<Image>();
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
                
                Debug.Log($"[FloatingHealthBar] Set element color for {combatant.Monster.MonsterName}: {elementType} = {elementColor}");
            }
        }

        private void SubscribeToEvents()
        {
            combatant.Monster.StatusEffects.OnEffectAdded += (effect) => UpdateDisplay();
            combatant.Monster.StatusEffects.OnEffectRemoved += (effect) => UpdateDisplay();
            combatant.Monster.StatusEffects.OnEffectsChanged += UpdateEffectIcons;
        }

        private void LateUpdate()
        {
            if (targetTransform != null)
            {
                transform.position = targetTransform.position + offset;

                if (rotateToCamera && mainCamera != null && canvas != null)
                {
                    canvas.transform.LookAt(canvas.transform.position + mainCamera.transform.rotation * Vector3.forward,
                        mainCamera.transform.rotation * Vector3.up);
                }
            }

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (combatant == null || combatant.Monster == null) return;

            MonsterStats stats = combatant.Monster.Stats;
            int currentHP = stats.CurrentHealth;
            int maxHP = stats.MaxHealth;
            float hpPercent = stats.GetHealthPercentage();

            if (hpSlider != null)
            {
                if (smoothTransition)
                {
                    hpSlider.value = Mathf.Lerp(hpSlider.value, currentHP, Time.deltaTime * transitionSpeed);
                }
                else
                {
                    hpSlider.value = currentHP;
                }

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

            if (energySlider != null)
            {
                float targetEnergy = combatant.CurrentEnergy;
                
                if (smoothTransition)
                {
                    energySlider.value = Mathf.Lerp(energySlider.value, targetEnergy, Time.deltaTime * transitionSpeed);
                }
                else
                {
                    energySlider.value = targetEnergy;
                }
                
                if (Time.frameCount % 60 == 0)
                {
                    Debug.Log($"FloatingHealthBar [{combatant.Name}]: Energy slider - Current: {combatant.CurrentEnergy}, Max: {combatant.MaxEnergy}, SliderValue: {energySlider.value}, SliderMax: {energySlider.maxValue}");
                }
            }

            if (levelText != null)
            {
                levelText.text = combatant.Monster.CurrentLevel.ToString();
            }

            if (hpText != null)
            {
                hpText.text = $"{currentHP}/{maxHP}";
            }

            if (energyText != null)
            {
                energyText.text = $"{combatant.CurrentEnergy}/{combatant.MaxEnergy}";
            }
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
            {
                canvas.gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }

        public void Show()
        {
            if (canvas != null)
            {
                canvas.gameObject.SetActive(true);
            }
            else
            {
                gameObject.SetActive(true);
            }
        }
    }
}
