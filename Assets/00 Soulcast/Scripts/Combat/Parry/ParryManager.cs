using System;
using System.Collections;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.Combat.Parry
{
    /// <summary>
    /// Singleton that manages the parry window for an incoming enemy attack.
    /// Call <see cref="OpenParryWindow"/> when an enemy skill is about to hit.
    /// The result is exposed via <see cref="LastResult"/> and broadcast through
    /// <see cref="CombatEvents.OnParryResolved"/>.
    /// </summary>
    public class ParryManager : MonoBehaviour
    {
        public static ParryManager Instance { get; private set; }

        [Header("Timing (seconds)")]
        [Tooltip("Total duration of the parry window (outer boundary for a Good parry)")]
        [SerializeField] private float goodWindowDuration = 0.2f;

        [Tooltip("Duration of the perfect window, centred inside the good window")]
        [SerializeField] private float perfectWindowDuration = 0.1f;

        [Header("Audio")]
        [SerializeField] private AudioClip windowOpenSfx;
        [SerializeField] private AudioClip goodParrySfx;
        [SerializeField] private AudioClip perfectParrySfx;

        [Header("Slow Motion")]
        [Tooltip("Time scale during the parry window (e.g., 0.2f for 5x slow motion)")]
        [SerializeField] private float parrySlowMoScale = 0.2f;

        // ── State ─────────────────────────────────────────────────────────────

        private bool windowActive;
        private float windowStartTime;
        private CombatantController pendingTarget;
        private SkillData pendingSkill;

        /// <summary>Result of the most recently closed parry window.</summary>
        public ParryResult LastResult { get; private set; } = ParryResult.Miss;

        /// <summary>True while the parry window is open and waiting for input.</summary>
        public bool IsWindowActive => windowActive;

        /// <summary>Exposed so <see cref="Soulcast.Combat.UI.ParryIndicator"/> can read the configured timing.</summary>
        public float GoodWindowDuration    => goodWindowDuration;
        public float PerfectWindowDuration => perfectWindowDuration;

        // ── Unity lifecycle ───────────────────────────────────────────────────

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // ── Public API ────────────────────────────────────────────────────────

        /// <summary>
        /// Opens a parry window for the given skill aimed at <paramref name="target"/>.
        /// Broadcasts <see cref="CombatEvents.OnParryWindowOpened"/> and starts the timer.
        /// If the skill is not parryable the window is skipped and Miss is returned immediately.
        /// </summary>
        public void OpenParryWindow(CombatantController attacker, CombatantController target, SkillData skill)
        {
            Debug.Log($"[ParryManager] OpenParryWindow CALLED — skill: '{skill.SkillName}', target: {target.Name}, caller: {new System.Diagnostics.StackTrace(1, false).GetFrame(0)?.GetMethod()?.DeclaringType?.Name ?? "unknown"}");

            if (!skill.IsParryable)
            {
                Debug.Log($"[ParryManager] Skill '{skill.SkillName}' is NOT parryable — skipping window.");
                LastResult = ParryResult.Miss;
                CombatEvents.RaiseParryResolved(target, skill, ParryResult.Miss);
                return;
            }

            if (windowActive)
            {
                Debug.LogWarning($"[ParryManager] DUPLICATE CALL IGNORED — window already active for '{pendingSkill?.SkillName}'. Skipping.");
                return;
            }

            Debug.Log($"[ParryManager] Opening parry window for '{skill.SkillName}' against {target.Name}");

            pendingTarget = target;
            pendingSkill  = skill;
            windowActive  = true;
            windowStartTime = Time.unscaledTime;
            LastResult = ParryResult.Miss;

            PlaySfx(windowOpenSfx);
            
            // Start slow motion
            Time.timeScale = parrySlowMoScale;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;

            // Toon de centrale popup boven de target
            if (Soulcast.Combat.UI.ParryPopupUI.Instance != null)
            {
                Debug.Log($"[ParryManager] Showing ParryPopupUI above {target.Name}");
                Soulcast.Combat.UI.ParryPopupUI.Instance.Show(target);
            }

            CombatEvents.RaiseParryWindowOpened(attacker, target, skill);

            StartCoroutine(ParryWindowRoutine());
        }

        /// <summary>
        /// Called by the input system when the player taps during a parry window.
        /// Has no effect if no window is currently active.
        /// </summary>
        public void OnParryInput()
        {
            if (!windowActive) return;

            float elapsed = Time.unscaledTime - windowStartTime;

            float perfectStart = (goodWindowDuration - perfectWindowDuration) * 0.5f;
            float perfectEnd   = perfectStart + perfectWindowDuration;

            ParryResult result;
            if (elapsed >= perfectStart && elapsed <= perfectEnd)
                result = ParryResult.Perfect;
            else if (elapsed <= goodWindowDuration)
                result = ParryResult.Good;
            else
                result = ParryResult.Miss;

            CloseWindow(result);
        }

        // ── Private helpers ───────────────────────────────────────────────────

        private IEnumerator ParryWindowRoutine()
        {
            yield return new WaitForSecondsRealtime(goodWindowDuration);

            if (windowActive)
            {
                // Window expired — player did not tap in time.
                CloseWindow(ParryResult.Miss);
            }
        }

        private void CloseWindow(ParryResult result)
        {
            if (!windowActive) return;

            Debug.Log($"[ParryManager] CloseWindow — result: {result}, skill: '{pendingSkill?.SkillName}', caller: {new System.Diagnostics.StackTrace(1, false).GetFrame(0)?.GetMethod()?.DeclaringType?.Name ?? "unknown"}");

            windowActive = false;
            LastResult   = result;

            // Restore normal time scale
            Time.timeScale = 1f;
            Time.fixedDeltaTime = 0.02f;

            if (Soulcast.Combat.UI.ParryPopupUI.Instance != null)
            {
                Debug.Log($"[ParryManager] Hiding ParryPopupUI");
                Soulcast.Combat.UI.ParryPopupUI.Instance.Hide();
            }

            AudioClip sfx = result switch
            {
                ParryResult.Perfect => perfectParrySfx,
                ParryResult.Good    => goodParrySfx,
                _                   => null
            };
            PlaySfx(sfx);

            Debug.Log($"[ParryManager] Parry resolved: {result} (damage multiplier: {result.GetDamageMultiplier():F2}x)");
            CombatEvents.RaiseParryResolved(pendingTarget, pendingSkill, result);

            pendingTarget = null;
            pendingSkill  = null;
        }

        private void PlaySfx(AudioClip clip)
        {
            if (clip == null) return;
            var cam = UnityEngine.Camera.main;
            AudioSource.PlayClipAtPoint(clip, cam != null ? cam.transform.position : Vector3.zero);
        }
    }
}
