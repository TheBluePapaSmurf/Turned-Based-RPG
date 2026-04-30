using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat;

namespace Soulcast.Combat.UI
{
    public class SkillPanel : MonoBehaviour
    {
        [Header("Skill Buttons")]
        [SerializeField] private SkillButton passiveButton;
        [SerializeField] private SkillButton skillButton1;
        [SerializeField] private SkillButton skillButton2;
        [SerializeField] private SkillButton skillButton3;

        [Header("Settings")]
        [SerializeField] private GameObject panelRoot;

        [Header("Intro Animation")]
        [Tooltip("Hoe ver elke button horizontaal begint (negatief = links van eindpositie)")]
        [SerializeField] private float slideOffsetX = -80f;
        [Tooltip("Initiële vertraging voordat de hele intro begint")]
        [SerializeField] private float introDelay = 0.5f;
        [Tooltip("Duur van de slide+fade animatie per button")]
        [SerializeField] private float buttonAnimDuration = 0.25f;
        [Tooltip("Vertraging tussen elke opeenvolgende button")]
        [SerializeField] private float buttonStaggerDelay = 0.06f;
        [Tooltip("Easing van de slide animatie")]
        [SerializeField] private Ease slideEase = Ease.OutCubic;
        [Tooltip("Aantal volledige rotaties (360°) tijdens de intro spin")]
        [SerializeField] private int introSpinCount = 1;

        [Header("World Space Positioning")]
        [Tooltip("Offset ten opzichte van het monster in world space")]
        [SerializeField] private Vector3 worldOffset = new Vector3(-2f, 1.5f, 0f);
        [Tooltip("Schaal van de world space canvas (kleiner = verder weg gevoel)")]
        [SerializeField] private float canvasScale = 0.01f;
        [Tooltip("Of het panel altijd naar de camera kijkt (billboard)")]
        [SerializeField] private bool billboardToCamera = true;
        [Tooltip("Extra rotatie offset bovenop de billboard rotatie (Euler graden)")]
        [SerializeField] private Vector3 rotationOffset = Vector3.zero;
        [Tooltip("Gebruik camera-relatieve offset zodat het panel altijd aan dezelfde kant hangt")]
        [SerializeField] private bool useCameraRelativeOffset = true;

        private CombatantController currentCombatant;
        private List<SkillButton> skillButtons;
        private PlayerActionController actionController;
        private Transform canvasTransform;
        private UnityEngine.Camera mainCamera;

        private void Awake()
        {
            skillButtons = new List<SkillButton> { skillButton1, skillButton2, skillButton3 };

            // Cache the parent World Space Canvas transform and apply the world scale
            canvasTransform = transform.parent != null ? transform.parent : transform;
            canvasTransform.localScale = Vector3.one * canvasScale;

            mainCamera = UnityEngine.Camera.main;

            Hide();
        }

        private void LateUpdate()
        {
            if (panelRoot == null || !panelRoot.activeSelf) return;
            if (currentCombatant?.VisualRepresentation == null) return;

            UpdateCanvasTransform();
        }

        /// <summary>Positions and orients the canvas next to the monster, facing the camera.</summary>
        private void UpdateCanvasTransform()
        {
            Vector3 monsterPosition = currentCombatant.VisualRepresentation.transform.position;

            Vector3 offset;
            if (useCameraRelativeOffset && mainCamera != null)
            {
                // Build offset in camera space so the panel stays on the same visual side
                // regardless of where the camera is.
                Vector3 camRight   = mainCamera.transform.right;
                Vector3 camUp      = Vector3.up;
                Vector3 camForward = Vector3.Cross(camRight, camUp).normalized;

                offset = camRight   * worldOffset.x
                       + camUp      * worldOffset.y
                       + camForward * worldOffset.z;
            }
            else
            {
                offset = worldOffset;
            }

            canvasTransform.position = monsterPosition + offset;

            if (billboardToCamera && mainCamera != null)
            {
                Quaternion lookRotation = Quaternion.LookRotation(
                    canvasTransform.position - mainCamera.transform.position
                );
                canvasTransform.rotation = lookRotation * Quaternion.Euler(rotationOffset);
            }
        }

        public void SetActionController(PlayerActionController controller)
        {
            actionController = controller;
        }

        public void ShowSkillsForCombatant(CombatantController combatant)
        {
            currentCombatant = combatant;

            if (combatant == null || combatant.Team != CombatTeam.Player)
            {
                Hide();
                return;
            }

            var monsterData = combatant.Monster.MonsterData;
            int evolutionStage = combatant.Monster.CurrentEvolutionStage;

            List<SkillData> skills = GetActiveSkills(combatant);

            Debug.Log($"SkillPanel: Showing skills for {combatant.Name} - Found {skills.Count} skills");

            if (passiveButton != null)
            {
                bool passiveUnlocked = monsterData.PassiveSkill != null &&
                                       monsterData.IsSkillUnlockedAtStage(SkillType.Passive, evolutionStage);

                passiveButton.gameObject.SetActive(passiveUnlocked);

                if (passiveUnlocked)
                {
                    passiveButton.Initialize(monsterData.PassiveSkill, combatant);
                    passiveButton.SetAsPassive(true);
                    passiveButton.UpdateButton();
                }
            }

            for (int i = 0; i < skillButtons.Count; i++)
            {
                if (i < skills.Count && skills[i] != null)
                {
                    skillButtons[i].gameObject.SetActive(true);
                    skillButtons[i].Initialize(skills[i], combatant);
                    skillButtons[i].SetAsPassive(false);

                    if (actionController != null)
                        skillButtons[i].OnSkillSelected = actionController.OnSkillButtonClicked;
                    else
                        Debug.LogWarning($"SkillPanel: ActionController is NULL! Cannot link button {i}");

                    skillButtons[i].UpdateButton();
                }
                else
                {
                    skillButtons[i].gameObject.SetActive(false);
                }
            }

            Show();
        }

        private List<SkillData> GetActiveSkills(CombatantController combatant)
        {
            var monsterData = combatant.Monster.MonsterData;
            int evolutionStage = combatant.Monster.CurrentEvolutionStage;

            var unlockedSkills = monsterData.GetUnlockedSkillsAtStage(evolutionStage);
            var activeSkills = new List<SkillData>();

            foreach (var skill in unlockedSkills)
            {
                if (skill != null && skill.SkillType != SkillType.Passive)
                    activeSkills.Add(skill);
            }

            return activeSkills;
        }

        public void Hide()
        {
            if (panelRoot == null) return;

            // Force all buttons out of hover state before hiding,
            // so they don't retain an enlarged scale on the next turn.
            ForceExitHoverOnAllButtons();

            panelRoot.SetActive(false);
        }

        /// <summary>Resets every button to its rest state immediately, killing any active hover tweens.</summary>
        private void ForceExitHoverOnAllButtons()
        {
            if (passiveButton != null)
                passiveButton.ForceExitHover();

            foreach (var btn in skillButtons)
            {
                if (btn != null)
                    btn.ForceExitHover();
            }
        }

        public void Show()
        {
            if (panelRoot == null) return;

            panelRoot.SetActive(true);

            // Position the canvas at the monster immediately so there's no one-frame pop to world origin
            if (currentCombatant?.VisualRepresentation != null)
                UpdateCanvasTransform();

            // Force the layout group to calculate all child positions before we read them
            RectTransform panelRect = panelRoot.GetComponent<RectTransform>();
            if (panelRect != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);

            var activeButtons = new List<RectTransform>();
            if (passiveButton != null && passiveButton.gameObject.activeSelf)
                activeButtons.Add(passiveButton.GetComponent<RectTransform>());
            foreach (var btn in skillButtons)
            {
                if (btn != null && btn.gameObject.activeSelf)
                    activeButtons.Add(btn.GetComponent<RectTransform>());
            }

            for (int i = 0; i < activeButtons.Count; i++)
                AnimateButtonIn(activeButtons[i], i);
        }

        /// <summary>Slides a button in from the left and fades it in, with a staggered delay based on its index.</summary>
        private void AnimateButtonIn(RectTransform rectTransform, int index)
        {
            if (rectTransform == null) return;

            SkillButton skillButton = rectTransform.GetComponent<SkillButton>();

            // Read targetPosition from the layout FIRST — before ForceExitHover, which only
            // touches scale and rotation but calling it before reading can indirectly corrupt
            // anchoredPosition when localPosition is changed by other code paths.
            Vector2 targetPosition = rectTransform.anchoredPosition;

            // Reset hover scale/rotation from the previous turn AFTER reading the position
            skillButton?.ForceExitHover();

            rectTransform.DOKill();

            CanvasGroup canvasGroup = rectTransform.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = rectTransform.gameObject.AddComponent<CanvasGroup>();

            // introDelay applies to every button; stagger adds on top per button index
            float staggeredDelay = introDelay + (index * buttonStaggerDelay);

            Vector2 startPosition = targetPosition + new Vector2(slideOffsetX, 0f);

            rectTransform.anchoredPosition = startPosition;
            canvasGroup.alpha = 0f;

            // Slide in
            rectTransform.DOAnchorPos(targetPosition, buttonAnimDuration)
                .SetDelay(staggeredDelay)
                .SetEase(slideEase)
                .SetUpdate(true)
                .OnComplete(() => skillButton?.CacheRestState());

            // CanvasGroup fade (makes the whole button visible)
            canvasGroup.DOFade(1f, buttonAnimDuration)
                .SetDelay(staggeredDelay)
                .SetUpdate(true);

            // Background image fade + spin — played over the full animation duration
            skillButton?.PlayIntroEffects(staggeredDelay, buttonAnimDuration, introSpinCount);
        }

        public void UpdateButtons()
        {
            if (passiveButton != null && passiveButton.gameObject.activeSelf)
                passiveButton.UpdateButton();

            foreach (var button in skillButtons)
            {
                if (button.gameObject.activeSelf)
                    button.UpdateButton();
            }
        }

        public void HideAllTooltips()
        {
            if (passiveButton != null)
                passiveButton.HideTooltip();

            foreach (var button in skillButtons)
            {
                if (button != null)
                    button.HideTooltip();
            }
        }
    }
}
