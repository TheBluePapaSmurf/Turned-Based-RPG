using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Monsters;

namespace Soulcast.Combat.UI
{
    /// <summary>
    /// UI panel dat de boss health bar bovenaan het scherm weergeeft,
    /// samen met boss skills (rechts) en minion skills (links).
    /// Gebaseerd op het Summoners War boss battle UI patroon.
    /// </summary>
    public class BossHealthBarUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [Tooltip("Het root panel dat getoond/verborgen wordt bij boss battles")]
        [SerializeField] private GameObject bossPanelRoot;

        [Header("Combat References")]
        [SerializeField] private CombatManager combatManager;

        [Header("Boss Health Bar")]
        [SerializeField] private Slider bossHealthSlider;
        [SerializeField] private Image bossHealthFillImage;
        [SerializeField] private TextMeshProUGUI bossNameText;
        [SerializeField] private TextMeshProUGUI bossHealthText;

        [Header("Boss Skills (Rechts)")]
        [Tooltip("Container met de SkillButton children voor de boss skills")]
        [SerializeField] private Transform bossSkillContainer;

        [Header("Minion Skills (Links)")]
        [Tooltip("Container waar minion skill icons worden geplaatst")]
        [SerializeField] private Transform minionSkillContainer;

        [Header("Prefab")]
        [Tooltip("Prefab voor een skill icon in de minion skill container")]
        [SerializeField] private GameObject bossSkillIconPrefab;

        [Header("Status Effects")]
        [Tooltip("De StatusEffectIconManager op het EffectsPanel — toont actieve buffs/debuffs van de boss")]
        [SerializeField] private StatusEffectIconManager bossEffectsIconManager;

        [Header("Health Bar Kleuren")]
        [SerializeField] private Color healthHighColor = new Color(0.9f, 0.85f, 0.1f);
        [SerializeField] private Color healthMidColor = new Color(0.9f, 0.5f, 0.1f);
        [SerializeField] private Color healthLowColor = Color.red;
        [SerializeField] private float midThreshold = 0.5f;
        [SerializeField] private float lowThreshold = 0.25f;

        [Header("Smooth Transition")]
        [SerializeField] private float barTransitionSpeed = 5f;

        private CombatantController bossController;
        private List<CombatantController> minionControllers = new List<CombatantController>();
        private List<GameObject> spawnedMinionSkillIcons = new List<GameObject>();
        private float targetHealthFill = 1f;
        private bool isInitialized = false;

        private void OnEnable()
        {
            CombatEvents.OnBossBattleStart += HandleBossBattleStart;
            CombatEvents.OnCombatEnd += HandleCombatEnd;
            CombatEvents.OnEffectApplied += HandleEffectApplied;
            CombatEvents.OnTurnStart += HandleTurnStart;
        }

        private void OnDisable()
        {
            CombatEvents.OnBossBattleStart -= HandleBossBattleStart;
            CombatEvents.OnCombatEnd -= HandleCombatEnd;
            CombatEvents.OnEffectApplied -= HandleEffectApplied;
            CombatEvents.OnTurnStart -= HandleTurnStart;
        }

        private void Awake()
        {
            if (bossPanelRoot == null)
            {
                bossPanelRoot = gameObject;
            }
            
            bossPanelRoot.transform.localScale = Vector3.one;
            bossPanelRoot.SetActive(false);
        }

        private void Start()
        {
            bossSkillContainer.gameObject.SetActive(true);
        }

        private void Update()
        {
            if (!isInitialized || bossController == null)
            {
                return;
            }

            UpdateBossHealthBar();
        }

        /// <summary>Verwerkt de boss battle start event</summary>
        private void HandleBossBattleStart(bool isBossBattle, int bossIndex)
        {
            if (!isBossBattle)
            {
                Hide();
                return;
            }

            if (combatManager == null)
            {
                Debug.LogWarning("[BossHealthBarUI] CombatManager reference is not assigned.");
                return;
            }

            IReadOnlyList<CombatantController> enemyTeam = combatManager.EnemyTeam;

            if (enemyTeam == null || enemyTeam.Count == 0)
            {
                Debug.LogWarning("[BossHealthBarUI] Enemy team is leeg!");
                return;
            }

            int clampedBossIndex = Mathf.Clamp(bossIndex, 0, enemyTeam.Count - 1);

            bossController = enemyTeam[clampedBossIndex];
            minionControllers.Clear();

            for (int i = 0; i < enemyTeam.Count; i++)
            {
                if (i != clampedBossIndex)
                {
                    minionControllers.Add(enemyTeam[i]);
                }
            }

            Debug.Log($"[BossHealthBarUI] Boss: {bossController.Name}, Minions: {minionControllers.Count}");

            SetupBossPanel();
        }

        /// <summary>Stel het boss panel in met health bar en skill icons</summary>
        private void SetupBossPanel()
        {
            if (bossController == null)
            {
                return;
            }

            if (bossNameText != null)
            {
                bossNameText.text = bossController.Name;
            }

            if (bossHealthSlider != null)
            {
                bossHealthSlider.minValue = 0;
                bossHealthSlider.maxValue = bossController.Monster.Stats.MaxHealth;
                bossHealthSlider.value = bossController.Monster.Stats.CurrentHealth;
                bossHealthSlider.interactable = false;
            }

            SetupBossSkillIcons();
            SetupMinionSkillIcons();

            isInitialized = true;
            Show();
        }

        /// <summary>Initialiseer de bestaande SkillButton children in BossSkillContainer met de boss skills (display-only, niet klikbaar)</summary>
        private void SetupBossSkillIcons()
        {
            if (bossSkillContainer == null || bossController == null)
            {
                return;
            }

            SkillButton[] skillButtons = bossSkillContainer.GetComponentsInChildren<SkillButton>(includeInactive: true);
            List<SkillData> bossSkills = GetMonsterActiveSkills(bossController);

            for (int i = 0; i < skillButtons.Length; i++)
            {
                if (i < bossSkills.Count && bossSkills[i] != null)
                {
                    skillButtons[i].gameObject.SetActive(true);
                    skillButtons[i].Initialize(bossSkills[i], bossController);
                    skillButtons[i].SetAsPassive(false);

                    // Boss skills zijn display-only: klikken mag niet
                    Button buttonComponent = skillButtons[i].GetComponent<Button>();
                    if (buttonComponent != null)
                    {
                        buttonComponent.interactable = false;
                        buttonComponent.onClick.RemoveAllListeners();
                    }
                }
                else
                {
                    skillButtons[i].gameObject.SetActive(false);
                }
            }

            Debug.Log($"[BossHealthBarUI] {Mathf.Min(skillButtons.Length, bossSkills.Count)} boss skill buttons ingesteld");
        }

        /// <summary>Maak skill icons aan voor de minions (links)</summary>
        private void SetupMinionSkillIcons()
        {
            ClearSkillIcons(spawnedMinionSkillIcons);

            if (minionSkillContainer == null || bossSkillIconPrefab == null)
            {
                return;
            }

            foreach (CombatantController minion in minionControllers)
            {
                List<SkillData> minionSkills = GetMonsterActiveSkills(minion);

                foreach (SkillData skill in minionSkills)
                {
                    GameObject iconObject = Instantiate(bossSkillIconPrefab, minionSkillContainer);
                    spawnedMinionSkillIcons.Add(iconObject);

                    Image iconImage = iconObject.GetComponentInChildren<Image>();
                    if (iconImage != null && skill.Icon != null)
                    {
                        iconImage.sprite = skill.Icon;
                    }
                }
            }

            Debug.Log($"[BossHealthBarUI] {spawnedMinionSkillIcons.Count} minion skill icons aangemaakt");
        }

        /// <summary>Haal de actieve (niet-passive) skills op van een combatant</summary>
        private List<SkillData> GetMonsterActiveSkills(CombatantController combatant)
        {
            List<SkillData> skills = new List<SkillData>();

            if (combatant?.Monster?.MonsterData == null)
            {
                return skills;
            }

            MonsterData data = combatant.Monster.MonsterData;

            if (data.BasicSkill != null)
            {
                skills.Add(data.BasicSkill);
            }

            if (data.NormalSkill != null)
            {
                skills.Add(data.NormalSkill);
            }

            if (data.SpecialSkill != null)
            {
                skills.Add(data.SpecialSkill);
            }

            return skills;
        }

        /// <summary>Update de boss health bar met smooth transitie</summary>
        private void UpdateBossHealthBar()
        {
            if (bossController == null || bossController.Monster == null)
            {
                return;
            }

            MonsterStats stats = bossController.Monster.Stats;
            int currentHealth = stats.CurrentHealth;
            int maxHealth = stats.MaxHealth;

            targetHealthFill = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;

            if (bossHealthSlider != null)
            {
                float currentSliderNormalized = bossHealthSlider.maxValue > 0
                    ? bossHealthSlider.value / bossHealthSlider.maxValue
                    : 0f;

                float smoothedValue = Mathf.Lerp(currentSliderNormalized, targetHealthFill, Time.deltaTime * barTransitionSpeed);
                bossHealthSlider.value = smoothedValue * bossHealthSlider.maxValue;
            }

            if (bossHealthFillImage != null)
            {
                if (targetHealthFill > midThreshold)
                {
                    bossHealthFillImage.color = healthHighColor;
                }
                else if (targetHealthFill > lowThreshold)
                {
                    bossHealthFillImage.color = healthMidColor;
                }
                else
                {
                    bossHealthFillImage.color = healthLowColor;
                }
            }

            if (bossHealthText != null)
            {
                bossHealthText.text = $"{currentHealth}/{maxHealth}";
            }
        }

        /// <summary>Verwerk het einde van het combat</summary>
        private void HandleCombatEnd(CombatTeam winner)
        {
            // Boss panel blijft zichtbaar tot terugkeer naar overworld
        }

        /// <summary>Refresh de boss effect icons zodra een effect wordt toegepast op de boss</summary>
        private void HandleEffectApplied(CombatantController target, StatusEffectType effectType, EffectType category)
        {
            if (!isInitialized || bossController == null || target != bossController)
            {
                return;
            }

            RefreshBossEffectIcons();
        }

        /// <summary>Refresh de boss effect icons aan het begin van elke beurt (voor verlopen effecten)</summary>
        private void HandleTurnStart(CombatantController combatant)
        {
            if (!isInitialized || bossController == null)
            {
                return;
            }

            RefreshBossEffectIcons();
        }

        /// <summary>Synchroniseer de StatusEffectIconManager met de huidige actieve effecten van de boss</summary>
        private void RefreshBossEffectIcons()
        {
            if (bossEffectsIconManager == null || bossController?.Monster == null)
            {
                return;
            }

            bossEffectsIconManager.UpdateIcons(bossController.Monster.ActiveStatusEffects);
        }

        /// <summary>Verwijder bestaande skill icons</summary>
        private void ClearSkillIcons(List<GameObject> iconList)
        {
            foreach (GameObject icon in iconList)
            {
                if (icon != null)
                {
                    Destroy(icon);
                }
            }

            iconList.Clear();
        }

        /// <summary>Toon het boss panel</summary>
        public void Show()
        {
            bossPanelRoot.transform.localScale = Vector3.one;
            bossPanelRoot.SetActive(true);
        }

        /// <summary>Verberg het boss panel</summary>
        public void Hide()
        {
            bossPanelRoot.SetActive(false);

            isInitialized = false;
            bossController = null;
            minionControllers.Clear();
            ClearSkillIcons(spawnedMinionSkillIcons);

            if (bossEffectsIconManager != null)
            {
                bossEffectsIconManager.ClearAllIcons();
            }
        }
    }
}
