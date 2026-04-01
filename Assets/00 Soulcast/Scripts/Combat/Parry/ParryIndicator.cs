using System.Collections;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Parry;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    /// <summary>
    /// Standalone world-space UI prefab spawned above a monster by <see cref="MonsterSpawner"/>.
    /// Shows the parry indicator icon when a parryable enemy skill is incoming for that combatant.
    /// Follows the monster transform every LateUpdate, identically to FloatingHealthBar.
    /// 
    /// IMPORTANT: The root GameObject must remain active at all times so LateUpdate and
    /// coroutines keep running. Visibility is controlled by toggling the canvas child instead.
    /// </summary>
    public class ParryIndicator : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Child GameObject that holds all visible UI. This is toggled — NOT the root.")]
        [SerializeField] private GameObject visuals;
        [SerializeField] private Image iconImage;
        [SerializeField] private TextMeshProUGUI labelText;

        [Header("Perfect Window Highlight")]
        [Tooltip("Overlay image that flashes when the perfect window opens.")]
        [SerializeField] private Image perfectWindowFlash;
        [SerializeField] private Color perfectWindowColor = new Color(1f, 0.9f, 0f, 0.8f);
        [SerializeField] private float flashDuration = 0.08f;

        [Header("Animation")]
        [SerializeField] private float pulsePeriod = 0.12f;
        [SerializeField] private float pulseScale = 1.25f;

        [Header("World Position")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.5f, 0f);
        [SerializeField] private bool rotateToCamera = true;

        private CombatantController owner;
        private Transform targetTransform;
        private UnityEngine.Camera mainCamera;
        private Canvas canvas;
        private Coroutine indicatorRoutine;

        private void Awake()
        {
            mainCamera = UnityEngine.Camera.main;
            canvas = GetComponent<Canvas>();
            // Hide only the visuals child — keep root active so coroutines and LateUpdate work.
            SetVisualsActive(false);
        }

        // ── Initialisation ────────────────────────────────────────────────────

        /// <summary>
        /// Binds this indicator to a combatant and makes it follow <paramref name="monsterTransform"/>.
        /// </summary>
        public void Initialize(CombatantController combatant, Transform monsterTransform)
        {
            owner           = combatant;
            targetTransform = monsterTransform;
            SetVisualsActive(false);
        }

        // ── Direct API ────────────────────────────────────────────────────────

        /// <summary>
        /// Explicitly shows the parry window for this specific indicator.
        /// </summary>
        public void OpenWindow()
        {
            if (indicatorRoutine != null)
                StopCoroutine(indicatorRoutine);

            indicatorRoutine = StartCoroutine(ShowWindowRoutine());
        }

        /// <summary>
        /// Explicitly closes the parry window.
        /// </summary>
        public void CloseWindow()
        {
            if (indicatorRoutine != null)
            {
                StopCoroutine(indicatorRoutine);
                indicatorRoutine = null;
            }

            SetVisualsActive(false);
        }

        // ── World-space tracking ──────────────────────────────────────────────

        private void LateUpdate()
        {
            if (targetTransform == null) return;

            transform.position = targetTransform.position + offset;

            if (rotateToCamera && mainCamera != null && canvas != null)
            {
                canvas.transform.LookAt(
                    canvas.transform.position + mainCamera.transform.rotation * Vector3.forward,
                    mainCamera.transform.rotation * Vector3.up);
            }
        }

        // ── Private Event handlers ────────────────────────────────────────────

        private void HandleParryWindowOpened(CombatantController attacker, CombatantController target, SkillData skill)
        {
            // Verwijderd ten gunste van directe aanroep via ParryManager
        }

        private void HandleParryResolved(CombatantController target, SkillData skill, ParryResult result)
        {
            // Verwijderd ten gunste van directe aanroep via ParryManager
        }

        // ── Routines ──────────────────────────────────────────────────────────

        private IEnumerator ShowWindowRoutine()
        {
            SetVisualsActive(true);

            if (perfectWindowFlash != null) perfectWindowFlash.gameObject.SetActive(false);
            if (labelText != null) labelText.text = "!";

            float goodWindow    = ParryManager.Instance != null ? ParryManager.Instance.GoodWindowDuration    : 0.2f;
            float perfectWindow = ParryManager.Instance != null ? ParryManager.Instance.PerfectWindowDuration : 0.1f;
            float perfectStart  = (goodWindow - perfectWindow) * 0.5f;
            float elapsed       = 0f;
            bool  perfectFlashed = false;

            if (iconImage != null)
                iconImage.transform.localScale = Vector3.one;

            while (elapsed < goodWindow)
            {
                elapsed += Time.unscaledDeltaTime;

                float t     = elapsed % pulsePeriod / pulsePeriod;
                float scale = Mathf.Lerp(1f, pulseScale, Mathf.Sin(t * Mathf.PI));
                if (iconImage != null)
                    iconImage.transform.localScale = Vector3.one * scale;

                if (!perfectFlashed && elapsed >= perfectStart)
                {
                    perfectFlashed = true;
                    StartCoroutine(FlashPerfectWindow());
                }

                yield return null;
            }

            SetVisualsActive(false);
        }

        private IEnumerator FlashPerfectWindow()
        {
            if (perfectWindowFlash == null) yield break;

            perfectWindowFlash.gameObject.SetActive(true);
            perfectWindowFlash.color = perfectWindowColor;

            float elapsed = 0f;
            while (elapsed < flashDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                float a = Mathf.Lerp(perfectWindowColor.a, 0f, elapsed / flashDuration);
                perfectWindowFlash.color = new Color(
                    perfectWindowColor.r, perfectWindowColor.g, perfectWindowColor.b, a);
                yield return null;
            }

            perfectWindowFlash.gameObject.SetActive(false);
        }

        private void SetVisualsActive(bool active)
        {
            if (visuals != null)
                visuals.SetActive(active);
            if (iconImage != null)
                iconImage.transform.localScale = Vector3.one;
        }
    }
}

