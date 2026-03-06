using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using Soulcast.Combat.Managers;
using Soulcast.Combat.Monsters;
using Soulcast.Combat.Core;
using Soulcast.Enemy;

namespace Soulcast.Player
{
    [RequireComponent(typeof(Animator))]
    public class PlayerAttackController : MonoBehaviour
    {
        [Header("Attack Settings")]
        [SerializeField] private float attackCooldown = 0.5f;
        [SerializeField] private PlayerWeaponCollision weaponCollision;
        
        [Header("Animation Settings")]
        [SerializeField] private Animator animator;
        [SerializeField] private bool useAnimations = true;
        [SerializeField] private bool debugMode = true;
        
        private float lastAttackTime;
        private bool isAttacking;
        
        private static readonly int AttackTriggerHash = Animator.StringToHash("Attack");

        private void Awake()
        {
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }
            
            if (weaponCollision == null)
            {
                weaponCollision = GetComponentInChildren<PlayerWeaponCollision>();
            }
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            TryAttack();
        }

        private void TryAttack()
        {
            if (isAttacking)
            {
                if (debugMode)
                {
                    Debug.Log("[PlayerAttackController] Already attacking - ignoring input");
                }
                return;
            }

            if (Time.time - lastAttackTime < attackCooldown)
            {
                if (debugMode)
                {
                    Debug.Log($"[PlayerAttackController] Attack on cooldown - {attackCooldown - (Time.time - lastAttackTime):F2}s remaining");
                }
                return;
            }

            PerformAttack();
        }

        private void PerformAttack()
        {
            isAttacking = true;
            lastAttackTime = Time.time;

            if (useAnimations && animator != null)
            {
                animator.SetTrigger(AttackTriggerHash);
                
                if (debugMode)
                {
                    Debug.Log("[PlayerAttackController] Attack triggered!");
                }
            }
        }

        public void OnWeaponSwingStart()
        {
            if (weaponCollision != null)
            {
                weaponCollision.ActivateWeapon();
            }
            
            if (debugMode)
            {
                Debug.Log("[PlayerAttackController] Weapon swing started - collision detection active");
            }
        }

        public void OnAttackAnimationComplete()
        {
            isAttacking = false;
            
            if (weaponCollision != null)
            {
                weaponCollision.DeactivateWeapon();
            }
            
            if (debugMode)
            {
                Debug.Log("[PlayerAttackController] Attack animation complete - ready for next attack");
            }
        }

        public void OnWeaponHitTarget(GameObject target)
        {
            if (debugMode)
            {
                Debug.Log($"<color=green>[PLAYER COMBAT SEQUENCE]</color> Player hit target: {target.name} - Starting combat sequence!");
            }
            
            EnemyTeamManager enemyTeam = target.GetComponent<EnemyTeamManager>();
            
            if (enemyTeam == null)
            {
                enemyTeam = target.GetComponentInParent<EnemyTeamManager>();
            }
            
            if (enemyTeam != null)
            {
                StartCombatWithEnemy(enemyTeam);
            }
            else
            {
                Debug.LogWarning($"[PlayerAttackController] Target {target.name} heeft geen EnemyTeamManager!");
            }
        }
        
        private void StartCombatWithEnemy(EnemyTeamManager enemyTeam)
        {
            if (PlayerTeamManager.Instance == null)
            {
                Debug.LogError("[PlayerAttackController] PlayerTeamManager instance niet gevonden!");
                return;
            }
            
            List<MonsterInstance> playerTeam = PlayerTeamManager.Instance.GetActiveTeam();
            
            if (playerTeam == null || playerTeam.Count == 0)
            {
                Debug.LogError("[PlayerAttackController] Player heeft geen actief team!");
                return;
            }
            
            List<MonsterInstance> enemyMonsters = enemyTeam.GetTeam();
            
            if (enemyMonsters == null || enemyMonsters.Count == 0)
            {
                Debug.LogError("[PlayerAttackController] Enemy heeft geen team!");
                return;
            }
            
            string enemyId = enemyTeam.GetComponent<Soulcast.Core.UniqueIdentifier>()?.UniqueId;
            
            Debug.Log($"<color=green>[COMBAT START]</color> Player ({playerTeam.Count} monsters) vs Enemy ({enemyMonsters.Count} monsters)");
            
            CombatTransitionManager.Instance.InitiateCombat(
                playerTeam,
                enemyMonsters,
                enemyTeam.Rewards,
                enemyId,
                enemyTeam.IsBossBattle,
                enemyTeam.BossMonsterIndex
            );
        }
    }
}
