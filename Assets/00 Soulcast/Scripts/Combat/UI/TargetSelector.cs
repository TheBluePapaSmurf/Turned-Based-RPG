using System;
using System.Collections.Generic;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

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

        [Header("Camera Settings")]
        [SerializeField] private CinemachineCamera targetSelectionCamera;
        [SerializeField] private List<Transform> enemyCameraPositions  = new List<Transform>();
        [SerializeField] private List<Transform> playerCameraPositions = new List<Transform>();
        [SerializeField] private List<Transform> bossCameraPositions   = new List<Transform>();
        [SerializeField] private float cameraTransitionDuration = 0.0f;

        private CombatManager combatManager;
        private UnityEngine.Camera mainCamera;
        private bool isSelectingTarget;
        private bool isBossBattle = false;
        private SkillData currentSkill;
        private CombatantController currentCaster;
        private List<CombatantController> validTargets = new List<CombatantController>();
        private int currentTargetIndex = 0;
        private GameObject targetIndicatorUI;
        private Image targetIndicatorImage;
        private WorldSpaceUIFollower uiFollower;
        private Coroutine cameraTransitionCoroutine;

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

                Button confirmButton = targetIndicatorUI.GetComponentInChildren<Button>(includeInactive: true);
                if (confirmButton != null)
                {
                    confirmButton.onClick.AddListener(ConfirmSelection);
                }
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
            isBossBattle  = manager != null && manager.IsBossBattle;

            Debug.Log($"[TargetSelector] Initialized — boss battle: {isBossBattle}");
        }

        public void StartTargetSelection(CombatantController caster, SkillData skill)
        {
            Debug.Log($">>> StartTargetSelection aangeroepen voor skill: {skill.SkillName}, TargetType: {skill.TargetType}");
            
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
                Debug.Log($"  -> Auto-target skill gedetecteerd, skip manual target selection");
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

            Debug.Log($"  -> {validTargets.Count} geldige targets gevonden, start manual selection");
            currentTargetIndex = 0;
            UpdateTargetIndicator();
            ActivateTargetSelectionCamera();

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
            UpdateTargetSelectionCameraPosition();
            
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
            UpdateTargetSelectionCameraPosition();
            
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
            
            if (cameraTransitionCoroutine != null)
            {
                StopCoroutine(cameraTransitionCoroutine);
                cameraTransitionCoroutine = null;
            }
            
            DeactivateTargetSelectionCamera();

            List<CombatantController> targetsToSend;

            if (currentSkill != null && currentSkill.TargetType == TargetType.Random)
            {
                targetsToSend = BuildRandomTargetList(CurrentTarget, currentSkill.NumberOfHits);
            }
            else
            {
                targetsToSend = new List<CombatantController> { CurrentTarget };
            }

            Debug.Log($"Target bevestigd: {CurrentTarget.Name} ({targetsToSend.Count} hits gepland)");
            
            OnTargetsConfirmed?.Invoke(targetsToSend);
            
            validTargets.Clear();
            currentTargetIndex = 0;
            currentSkill = null;
            currentCaster = null;
        }

        /// <summary>
        /// Bouwt de hit-lijst voor een Random skill: de eerste hit gaat altijd naar het gekozen target,
        /// de resterende hits worden willekeurig verdeeld over alle beschikbare vijanden (herhaling toegestaan).
        /// </summary>
        private List<CombatantController> BuildRandomTargetList(CombatantController guaranteedFirstTarget, int totalHits)
        {
            var result = new List<CombatantController> { guaranteedFirstTarget };

            int remainingHits = Mathf.Max(0, totalHits - 1);
            if (remainingHits == 0 || validTargets.Count == 0)
                return result;

            for (int i = 0; i < remainingHits; i++)
            {
                int randomIndex = UnityEngine.Random.Range(0, validTargets.Count);
                result.Add(validTargets[randomIndex]);
            }

            return result;
        }

        public void CancelSelection()
        {
            isSelectingTarget = false;
            validTargets.Clear();
            currentTargetIndex = 0;
            currentSkill = null;
            currentCaster = null;

            if (cameraTransitionCoroutine != null)
            {
                StopCoroutine(cameraTransitionCoroutine);
                cameraTransitionCoroutine = null;
            }

            HideTargetIndicator();
            DeactivateTargetSelectionCamera();

            OnSelectionCancelled?.Invoke();
            
            Debug.Log("Target selectie geannuleerd");
        }

        private void ActivateTargetSelectionCamera()
        {
            if (targetSelectionCamera == null)
            {
                Debug.LogWarning("Target Selection Camera niet toegewezen in TargetSelector!");
                return;
            }

            Debug.Log("Target Selection Camera activeren...");
            targetSelectionCamera.gameObject.SetActive(true);
            targetSelectionCamera.Priority.Value = 100;
            UpdateTargetSelectionCameraPosition();
        }

        private void DeactivateTargetSelectionCamera()
        {
            if (targetSelectionCamera != null)
            {
                targetSelectionCamera.Priority.Value = 0;
                targetSelectionCamera.gameObject.SetActive(false);
            }
        }

        private void UpdateTargetSelectionCameraPosition()
        {
            if (targetSelectionCamera == null || CurrentTarget == null)
            {
                Debug.LogWarning("Camera of current target is null!");
                return;
            }

            int spawnIndex = CurrentTarget.SpawnPositionIndex;
            Debug.Log($"Update camera positie voor target: {CurrentTarget.Name}, spawn index: {spawnIndex}");

            Transform targetCamPos = GetCameraPositionForSpawnIndex(spawnIndex);
            if (targetCamPos != null)
            {
                if (cameraTransitionCoroutine != null)
                {
                    StopCoroutine(cameraTransitionCoroutine);
                }
                cameraTransitionCoroutine = StartCoroutine(SmoothCameraTransition(targetCamPos));
            }
            else
            {
                Debug.LogWarning($"Kon camera positie niet vinden voor spawn index {spawnIndex}");
            }
        }

        private System.Collections.IEnumerator SmoothCameraTransition(Transform targetPosition)
        {
            Vector3 startPosition = targetSelectionCamera.transform.position;
            Quaternion startRotation = targetSelectionCamera.transform.rotation;
            Vector3 endPosition = targetPosition.position;
            Quaternion endRotation = targetPosition.rotation;

            float elapsed = 0f;

            while (elapsed < cameraTransitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / cameraTransitionDuration;
                t = Mathf.SmoothStep(0f, 1f, t);

                targetSelectionCamera.transform.position = Vector3.Lerp(startPosition, endPosition, t);
                targetSelectionCamera.transform.rotation = Quaternion.Slerp(startRotation, endRotation, t);

                yield return null;
            }

            targetSelectionCamera.transform.position = endPosition;
            targetSelectionCamera.transform.rotation = endRotation;

            Debug.Log($"✓ Camera gepositioneerd naar {targetPosition.name} at {targetPosition.position}");
        }

        private Transform GetCameraPositionForSpawnIndex(int spawnIndex)
        {
            bool usePlayerCameras = ShouldUsePlayerCameras();
            List<Transform> cameraPositions;
            string targetType;

            if (usePlayerCameras)
            {
                cameraPositions = playerCameraPositions;
                targetType      = "player";
            }
            else if (isBossBattle && bossCameraPositions.Count > 0)
            {
                cameraPositions = bossCameraPositions;
                targetType      = "boss";
            }
            else
            {
                cameraPositions = enemyCameraPositions;
                targetType      = "enemy";
            }

            if (cameraPositions == null || cameraPositions.Count == 0)
            {
                Debug.LogWarning($"Geen {targetType} camera posities geconfigureerd!");
                return null;
            }

            if (spawnIndex < 0 || spawnIndex >= cameraPositions.Count)
            {
                Debug.LogWarning($"Spawn index {spawnIndex} is buiten bereik van {targetType} camera posities (0-{cameraPositions.Count - 1})");
                return null;
            }

            Transform camPos = cameraPositions[spawnIndex];
            if (camPos == null)
            {
                Debug.LogWarning($"{targetType} camera positie voor spawn index {spawnIndex} is niet toegewezen!");
                return null;
            }

            Debug.Log($"[TargetSelector] {targetType} camera positie voor spawn index {spawnIndex}: {camPos.name}");
            return camPos;
        }
        
        private bool ShouldUsePlayerCameras()
        {
            if (currentSkill != null && currentSkill.TargetType == TargetType.Team)
            {
                return true;
            }
            
            return !IsEnemyTarget(CurrentTarget);
        }
        
        private bool IsEnemyTarget(CombatantController target)
        {
            if (target == null || currentCaster == null)
                return true;
            
            return target.Team != currentCaster.Team;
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
