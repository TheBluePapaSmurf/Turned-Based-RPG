using System;
using System.Collections.Generic;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Soulcast.Combat.UI
{
    public class TargetSelector : MonoBehaviour
    {
        [Header("Selection Settings")]
        [SerializeField] private LayerMask monsterLayerMask = -1;

        [Header("Target Indicator UI")]
        [SerializeField] private Canvas targetCanvas;
        [SerializeField] private GameObject targetIndicatorUIPrefab;
        [SerializeField] private Image defaultIndicatorSprite;
        [SerializeField] private Vector3 worldOffset = new Vector3(0, 2f, 0);
        [SerializeField] private Color selectedColor = Color.yellow;
        [SerializeField] private Vector2 indicatorSize = new Vector2(100f, 100f);

        private CombatManager combatManager;
        private UnityEngine.Camera mainCamera;
        private bool isSelectingTarget;
        private SkillData currentSkill;
        private CombatantController currentCaster;
        private List<CombatantController> validTargets = new List<CombatantController>();
        private int currentTargetIndex = 0;
        private GameObject targetIndicatorUI;
        private Image targetIndicatorImage;
        private WorldSpaceUIFollower uiFollower;

        public event Action<List<CombatantController>> OnTargetsConfirmed;
        public event Action OnSelectionCancelled;

        public bool IsSelectingTarget => isSelectingTarget;
        public SkillData CurrentSkill => currentSkill;
        public CombatantController CurrentTarget => validTargets.Count > 0 && currentTargetIndex >= 0 && currentTargetIndex < validTargets.Count 
            ? validTargets[currentTargetIndex] 
            : null;

        private void Awake()
        {
            mainCamera = UnityEngine.Camera.main;
            
            if (targetCanvas == null)
            {
                targetCanvas = FindFirstObjectByType<Canvas>();
            }
            
            CreateUIIndicator();
        }

        private void CreateUIIndicator()
        {
            if (targetIndicatorUIPrefab != null)
            {
                targetIndicatorUI = Instantiate(targetIndicatorUIPrefab, targetCanvas.transform);
            }
            else
            {
                targetIndicatorUI = new GameObject("Target Indicator UI");
                targetIndicatorUI.transform.SetParent(targetCanvas.transform, false);
                
                RectTransform rectTransform = targetIndicatorUI.AddComponent<RectTransform>();
                rectTransform.sizeDelta = indicatorSize;
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.zero;
                rectTransform.pivot = new Vector2(0.5f, 0.5f);
                
                targetIndicatorImage = targetIndicatorUI.AddComponent<Image>();
                
                if (defaultIndicatorSprite != null)
                {
                    targetIndicatorImage = defaultIndicatorSprite;
                }
                
                targetIndicatorImage.color = selectedColor;
                targetIndicatorImage.raycastTarget = false;
                
                CanvasGroup canvasGroup = targetIndicatorUI.AddComponent<CanvasGroup>();
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
            }
            
            uiFollower = targetIndicatorUI.AddComponent<WorldSpaceUIFollower>();
            uiFollower.SetCanvas(targetCanvas);
            
            targetIndicatorUI.SetActive(false);
        }

        public void Initialize(CombatManager manager)
        {
            combatManager = manager;
        }

        public void StartTargetSelection(CombatantController caster, SkillData skill)
        {
            if (combatManager == null)
            {
                Debug.LogError("CombatManager niet geïnitialiseerd!");
                return;
            }

            currentCaster = caster;
            currentSkill = skill;
            isSelectingTarget = true;

            if (IsAutoTargetSkill(skill))
            {
                AutoSelectTargets();
                return;
            }

            BuildValidTargetsList();

            if (validTargets.Count == 0)
            {
                Debug.LogWarning($"Geen geldige targets voor {skill.SkillName}!");
                CancelSelection();
                return;
            }

            currentTargetIndex = 0;
            UpdateTargetIndicator();

            Debug.Log($"Target selectie: {skill.SkillName} - Gebruik A/D of Pijltjes om te wisselen, Enter om te bevestigen ({validTargets.Count} targets beschikbaar)");
        }

        private void Update()
        {
            if (!isSelectingTarget) return;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
                {
                    CycleToPreviousTarget();
                }

                if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
                {
                    CycleToNextTarget();
                }

                if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
                {
                    ConfirmSelection();
                }

                if (Keyboard.current.escapeKey.wasPressedThisFrame)
                {
                    CancelSelection();
                }
            }
        }

        private void LateUpdate()
        {
            if (isSelectingTarget && targetIndicatorUI != null && targetIndicatorUI.activeSelf)
            {
                RotateIndicator();
            }
        }

        private void RotateIndicator()
        {
            if (targetIndicatorUI != null)
            {
                targetIndicatorUI.transform.Rotate(Vector3.forward, 100f * Time.deltaTime);
            }
        }

        private void BuildValidTargetsList()
        {
            validTargets.Clear();
            
            var potentialTargets = combatManager.GetPotentialTargets(currentCaster, currentSkill.TargetType);
            
            foreach (var target in potentialTargets)
            {
                if (target != null && target.IsAlive)
                {
                    validTargets.Add(target);
                }
            }
            
            validTargets.Sort((a, b) =>
            {
                if (a.VisualRepresentation == null) return 1;
                if (b.VisualRepresentation == null) return -1;
                return a.VisualRepresentation.transform.position.x.CompareTo(b.VisualRepresentation.transform.position.x);
            });
        }

        private void CycleToNextTarget()
        {
            if (validTargets.Count == 0) return;

            currentTargetIndex = (currentTargetIndex + 1) % validTargets.Count;
            UpdateTargetIndicator();
            
            Debug.Log($"Target: {CurrentTarget?.Name} ({currentTargetIndex + 1}/{validTargets.Count})");
        }

        private void CycleToPreviousTarget()
        {
            if (validTargets.Count == 0) return;

            currentTargetIndex--;
            if (currentTargetIndex < 0)
            {
                currentTargetIndex = validTargets.Count - 1;
            }
            UpdateTargetIndicator();
            
            Debug.Log($"Target: {CurrentTarget?.Name} ({currentTargetIndex + 1}/{validTargets.Count})");
        }

        private void UpdateTargetIndicator()
        {
            if (targetIndicatorUI == null)
            {
                CreateUIIndicator();
            }

            var target = CurrentTarget;
            if (target != null && target.VisualRepresentation != null)
            {
                targetIndicatorUI.SetActive(true);
                uiFollower.SetTarget(target.VisualRepresentation.transform, worldOffset);
            }
            else
            {
                targetIndicatorUI.SetActive(false);
            }
        }

        private void HideTargetIndicator()
        {
            if (targetIndicatorUI != null)
            {
                targetIndicatorUI.SetActive(false);
            }
        }

        private bool IsAutoTargetSkill(SkillData skill)
        {
            return skill.TargetType == TargetType.Self || 
                   skill.TargetType == TargetType.AllEnemies || 
                   skill.TargetType == TargetType.AllAllies || 
                   skill.TargetType == TargetType.Everyone;
        }

        private void AutoSelectTargets()
        {
            var potentialTargets = combatManager.GetPotentialTargets(currentCaster, currentSkill.TargetType);
            
            if (potentialTargets.Count == 0)
            {
                Debug.LogWarning($"Geen targets gevonden voor auto-skill {currentSkill.SkillName}");
                CancelSelection();
                return;
            }

            OnTargetsConfirmed?.Invoke(new List<CombatantController>(potentialTargets));
            
            isSelectingTarget = false;
            currentSkill = null;
            currentCaster = null;
        }

        private void ConfirmSelection()
        {
            if (CurrentTarget == null)
            {
                Debug.LogWarning("Geen geldig target geselecteerd!");
                return;
            }

            isSelectingTarget = false;
            HideTargetIndicator();

            var targetsToSend = new List<CombatantController> { CurrentTarget };
            
            Debug.Log($"Target bevestigd: {CurrentTarget.Name}");
            
            OnTargetsConfirmed?.Invoke(targetsToSend);
            
            validTargets.Clear();
            currentTargetIndex = 0;
            currentSkill = null;
            currentCaster = null;
        }

        public void CancelSelection()
        {
            isSelectingTarget = false;
            validTargets.Clear();
            currentTargetIndex = 0;
            currentSkill = null;
            currentCaster = null;

            HideTargetIndicator();

            OnSelectionCancelled?.Invoke();
            
            Debug.Log("Target selectie geannuleerd");
        }

        private void OnDestroy()
        {
            if (targetIndicatorUI != null)
            {
                Destroy(targetIndicatorUI);
            }
        }
    }
}
