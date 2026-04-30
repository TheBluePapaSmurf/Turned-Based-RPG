using Soulcast.Combat.Core;
using Soulcast.Combat.Monsters;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    /// <summary>
    /// Screen-space combat info card for a player combatant.
    /// Shows portrait, level badge, HP bar + text, and momentum bar.
    /// Replaces FloatingHealthBar for the player team.
    /// </summary>
    public class PlayerCombatInfo : MonoBehaviour
    {
        [Header("Portrait")]
        [SerializeField] private Image portraitImage;
        [SerializeField] private Image cardBackgroundImage;

        [Header("Level")]
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Image levelBadgeImage;

        [Header("HP")]
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Image hpFillImage;
        [SerializeField] private TextMeshProUGUI hpText;

        [Header("Momentum")]
        [SerializeField] private Slider momentumSlider;
        [SerializeField] private Image momentumFillImage;

        [Header("Momentum Colors")]
        [SerializeField] private Color momentumLowColor  = new Color(0.2f, 0.5f, 1f,  1f);
        [SerializeField] private Color momentumHighColor = new Color(1f,   0.65f, 0f,  1f);
        [SerializeField] private Color momentumFullColor = new Color(1f,   0.2f,  0.2f, 1f);

        [Header("HP Colors")]
        [SerializeField] private Color hpHighColor   = new Color(0.15f, 0.8f,  0.25f, 1f);
        [SerializeField] private Color hpMediumColor = new Color(0.95f, 0.75f, 0.1f,  1f);
        [SerializeField] private Color hpLowColor    = new Color(0.9f,  0.15f, 0.15f, 1f);

        [Header("Transition")]
        [SerializeField] private bool  smoothTransition = true;
        [SerializeField] private float transitionSpeed  = 6f;

        private const float MomentumMax = 100f;

        private CombatantController combatant;
        private float targetMomentum;

        // ── Public API ────────────────────────────────────────────────────────────

        /// <summary>Binds this card to a combatant and populates all static UI fields.</summary>
        public void Initialize(CombatantController combatantController)
        {
            combatant = combatantController;
            if (combatant == null) return;

            PopulatePortrait();
            PopulateBackground();
            PopulateLevelBadge();
            InitializeSliders();
        }

        private void PopulateBackground()
        {
            if (cardBackgroundImage == null) return;
            Sprite bg = combatant.Monster.MonsterData.Element.ElementBackground;
            if (bg != null)
            {
                cardBackgroundImage.sprite = bg;
            }
        }

        /// <summary>Updates the momentum bar (0–100). Called by MomentumManager.</summary>
        public void SetMomentum(float value)
        {
            targetMomentum = Mathf.Clamp(value, 0f, MomentumMax);
            if (!smoothTransition && momentumSlider != null)
                momentumSlider.value = targetMomentum;
        }

        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);

        // ── Per-frame refresh ─────────────────────────────────────────────────────

        private void Update()
        {
            if (combatant == null) return;
            RefreshHP();
            RefreshMomentum();
            RefreshTexts();
        }

        // ── Initialization helpers ────────────────────────────────────────────────

        private void PopulatePortrait()
        {
            if (portraitImage == null) return;
            // GetCurrentCombatPortrait() resolves the correct combat-specific sprite for the active
            // evolution stage, falling back gracefully to the regular portrait if none is set.
            Sprite portrait = combatant.Monster.GetCurrentCombatPortrait();
            portraitImage.sprite  = portrait;
            portraitImage.enabled = portrait != null;
        }

        private void PopulateLevelBadge()
        {
            if (levelText != null)
                levelText.text = combatant.Monster.CurrentLevel.ToString();

            if (levelBadgeImage != null)
                levelBadgeImage.color = combatant.Monster.Element.GetElementColor();
        }

        private void InitializeSliders()
        {
            if (hpSlider != null)
            {
                hpSlider.minValue    = 0;
                hpSlider.maxValue    = combatant.Monster.Stats.MaxHealth;
                hpSlider.value       = combatant.Monster.Stats.CurrentHealth;
                hpSlider.interactable = false;

                if (hpFillImage == null && hpSlider.fillRect != null)
                    hpFillImage = hpSlider.fillRect.GetComponent<Image>();
            }

            if (momentumSlider != null)
            {
                momentumSlider.minValue    = 0;
                momentumSlider.maxValue    = MomentumMax;
                momentumSlider.value       = 0;
                momentumSlider.interactable = false;

                if (momentumFillImage == null && momentumSlider.fillRect != null)
                    momentumFillImage = momentumSlider.fillRect.GetComponent<Image>();
            }
        }

        // ── Per-frame helpers ─────────────────────────────────────────────────────

        private void RefreshHP()
        {
            if (hpSlider == null) return;

            MonsterStats stats   = combatant.Monster.Stats;
            float        percent = stats.GetHealthPercentage();
            int          current = stats.CurrentHealth;

            hpSlider.value = smoothTransition
                ? Mathf.Lerp(hpSlider.value, current, Time.deltaTime * transitionSpeed)
                : current;

            if (hpFillImage != null)
            {
                hpFillImage.color = percent > 0.5f  ? hpHighColor
                                  : percent > 0.25f ? hpMediumColor
                                  : hpLowColor;
            }
        }

        private void RefreshMomentum()
        {
            if (momentumSlider == null) return;

            momentumSlider.value = smoothTransition
                ? Mathf.Lerp(momentumSlider.value, targetMomentum, Time.deltaTime * transitionSpeed)
                : targetMomentum;

            if (momentumFillImage != null)
            {
                float t = momentumSlider.value / MomentumMax;
                momentumFillImage.color = t >= 1f   ? momentumFullColor
                                        : t >= 0.5f ? Color.Lerp(momentumLowColor, momentumHighColor, (t - 0.5f) * 2f)
                                        :             Color.Lerp(Color.clear, momentumLowColor, t * 2f);
            }
        }

        private void RefreshTexts()
        {
            if (levelText != null)
                levelText.text = combatant.Monster.CurrentLevel.ToString();

            if (hpText != null)
            {
                MonsterStats stats = combatant.Monster.Stats;
                hpText.text = $"{stats.CurrentHealth} / {stats.MaxHealth}";
            }
        }
    }
}
