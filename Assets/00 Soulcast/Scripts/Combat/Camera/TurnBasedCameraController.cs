using UnityEngine;
using Unity.Cinemachine;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;

namespace Soulcast.Combat.Camera
{
    public class TurnBasedCameraController : MonoBehaviour
    {
        [Header("Camera References")]
        [SerializeField] private CinemachineCamera overviewCamera;
        [SerializeField] private CinemachineCamera playerFocusCamera;
        [SerializeField] private CinemachineCamera bossOverviewCamera;

        [Header("Camera Settings")]
        [SerializeField] private int overviewPriority = 10;
        [SerializeField] private int focusPriority = 100;
        
        [Header("Player Focus Settings")]
        [SerializeField] private Vector3 focusOffset = new Vector3(0f, 1.5f, -3f);
        [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1f, 0f);
        [SerializeField] private float damping = 1f;

        private CombatManager combatManager;
        private CombatantController currentFocusedCombatant;
        private bool isBossBattle = false;

        private void Awake()
        {
            combatManager = FindFirstObjectByType<CombatManager>();
            if (combatManager == null)
            {
                Debug.LogError("[TurnBasedCameraController] CombatManager niet gevonden in scene!");
                return;
            }

            if (overviewCamera == null || playerFocusCamera == null)
            {
                Debug.LogError("[TurnBasedCameraController] Camera references niet ingesteld!");
                return;
            }

            SetupCameras();
        }

        private void OnEnable()
        {
            CombatEvents.OnTurnStart += HandleTurnStart;
            CombatEvents.OnCombatStart += HandleCombatStart;
            CombatEvents.OnCombatEnd += HandleCombatEnd;
            CombatEvents.OnAttackAnimationStart += HandleAttackAnimationStart;
            CombatEvents.OnBossBattleStart += HandleBossBattleStart;
        }

        private void OnDisable()
        {
            CombatEvents.OnTurnStart -= HandleTurnStart;
            CombatEvents.OnCombatStart -= HandleCombatStart;
            CombatEvents.OnCombatEnd -= HandleCombatEnd;
            CombatEvents.OnAttackAnimationStart -= HandleAttackAnimationStart;
            CombatEvents.OnBossBattleStart -= HandleBossBattleStart;
        }

        private void SetupCameras()
        {
            overviewCamera.Priority.Value = overviewPriority;
            playerFocusCamera.Priority.Value = 0;
            playerFocusCamera.gameObject.SetActive(false);
            
            if (bossOverviewCamera != null)
            {
                bossOverviewCamera.Priority.Value = 0;
                bossOverviewCamera.gameObject.SetActive(false);
            }
        }
        
        /// <summary>Wordt aangeroepen wanneer een boss battle start of niet</summary>
        private void HandleBossBattleStart(bool bossBattle, int bossIndex)
        {
            isBossBattle = bossBattle;
            
            if (isBossBattle)
            {
                Debug.Log("[TurnBasedCameraController] Boss battle gedetecteerd - schakel over naar boss overview camera");
                ActivateBossOverviewCamera();
            }
        }

        private void HandleCombatStart()
        {
            Debug.Log("[TurnBasedCameraController] Combat started - activating overview camera");
            ActivateOverviewCamera();
        }

        private void HandleCombatEnd(CombatTeam winner)
        {
            Debug.Log("[TurnBasedCameraController] Combat ended - keeping overview camera");
            
            if (isBossBattle)
            {
                ActivateBossOverviewCamera();
            }
            else
            {
                ActivateOverviewCamera();
            }
            
            currentFocusedCombatant = null;
        }

        private void HandleTurnStart(CombatantController combatant)
        {
            if (combatant == null)
            {
                Debug.LogWarning("[TurnBasedCameraController] TurnStart called with null combatant");
                return;
            }

            Debug.Log($"[TurnBasedCameraController] Turn started for {combatant.Name} (Team: {combatant.Team})");

            if (combatant.Team == CombatTeam.Player)
            {
                FocusOnPlayerCharacter(combatant);
            }
            else
            {
                if (isBossBattle)
                {
                    ActivateBossOverviewCamera();
                }
                else
                {
                    ActivateOverviewCamera();
                }
            }
        }

        private void HandleAttackAnimationStart(CombatantController caster, SkillData skill)
        {
            if (caster == null)
            {
                Debug.LogWarning("[TurnBasedCameraController] AttackAnimationStart called with null caster");
                return;
            }

            if (caster.Team == CombatTeam.Player && currentFocusedCombatant == caster)
            {
                Debug.Log($"[TurnBasedCameraController] Attack animation started for {caster.Name}, switching to overview camera");
                ActivateOverviewCamera();
            }
        }

        private void FocusOnPlayerCharacter(CombatantController combatant)
        {
            if (combatant.VisualRepresentation == null)
            {
                Debug.LogWarning($"[TurnBasedCameraController] {combatant.Name} heeft geen visual representation!");
                return;
            }

            currentFocusedCombatant = combatant;
            Transform targetTransform = combatant.VisualRepresentation.transform;

            playerFocusCamera.gameObject.SetActive(true);
            
            playerFocusCamera.Follow = targetTransform;
            playerFocusCamera.LookAt = targetTransform;

            playerFocusCamera.Priority.Value = focusPriority;
            overviewCamera.Priority.Value = overviewPriority;

            Debug.Log($"[TurnBasedCameraController] Focusing camera on {combatant.Name}");
        }

        private void ActivateOverviewCamera()
        {
            playerFocusCamera.Priority.Value = 0;
            overviewCamera.Priority.Value = focusPriority;
            
            playerFocusCamera.gameObject.SetActive(false);
            
            if (bossOverviewCamera != null)
            {
                bossOverviewCamera.Priority.Value = 0;
                bossOverviewCamera.gameObject.SetActive(false);
            }
            
            currentFocusedCombatant = null;

            Debug.Log("[TurnBasedCameraController] Switched to overview camera");
        }
        
        /// <summary>Activeer de boss overview camera voor een breder perspectief op de boss</summary>
        private void ActivateBossOverviewCamera()
        {
            if (bossOverviewCamera == null)
            {
                Debug.LogWarning("[TurnBasedCameraController] Boss overview camera niet ingesteld, valt terug op standaard overview");
                ActivateOverviewCamera();
                return;
            }
            
            playerFocusCamera.Priority.Value = 0;
            playerFocusCamera.gameObject.SetActive(false);
            
            overviewCamera.Priority.Value = 0;
            
            bossOverviewCamera.gameObject.SetActive(true);
            bossOverviewCamera.Priority.Value = focusPriority;
            
            currentFocusedCombatant = null;
            
            Debug.Log("[TurnBasedCameraController] Switched to boss overview camera");
        }

        public void SetFocusOffset(Vector3 offset)
        {
            focusOffset = offset;
        }

        public void SetLookAtOffset(Vector3 offset)
        {
            lookAtOffset = offset;
        }
    }
}
