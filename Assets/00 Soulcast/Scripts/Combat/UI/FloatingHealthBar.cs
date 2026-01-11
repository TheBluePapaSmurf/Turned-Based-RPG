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
        [SerializeField] private Image hpFillImage;
        [SerializeField] private Image energyFillImage;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Canvas canvas;

        [Header("Settings")]
        [SerializeField] private Vector3 offset = new Vector3(0, 2.5f, 0);
        [SerializeField] private bool rotateToCamera = true;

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
                SubscribeToEvents();
                UpdateDisplay();
            }
        }

        private void SubscribeToEvents()
        {
            combatant.Monster.StatusEffects.OnEffectAdded += (effect) => UpdateDisplay();
            combatant.Monster.StatusEffects.OnEffectRemoved += (effect) => UpdateDisplay();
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

            if (hpFillImage != null)
            {
                float hpPercent = stats.GetHealthPercentage();
                hpFillImage.fillAmount = hpPercent;

                if (hpPercent > 0.5f)
                    hpFillImage.color = Color.green;
                else if (hpPercent > 0.25f)
                    hpFillImage.color = Color.yellow;
                else
                    hpFillImage.color = Color.red;
            }

            if (energyFillImage != null)
            {
                float energyPercent = (float)combatant.CurrentEnergy / combatant.MaxEnergy;
                energyFillImage.fillAmount = energyPercent;
            }

            if (levelText != null)
            {
                levelText.text = combatant.Monster.CurrentLevel.ToString();
            }
        }

        private void OnDestroy()
        {
            if (combatant != null && combatant.Monster != null)
            {
                combatant.Monster.StatusEffects.OnEffectAdded -= (effect) => UpdateDisplay();
                combatant.Monster.StatusEffects.OnEffectRemoved -= (effect) => UpdateDisplay();
            }
        }
    }
}
