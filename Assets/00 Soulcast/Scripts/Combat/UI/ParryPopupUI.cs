using System.Collections;
using Soulcast.Combat.Core;
using Soulcast.Combat.Data;
using Soulcast.Combat.Parry;
using UnityEngine;
using UnityEngine.UI;

namespace Soulcast.Combat.UI
{
    /// <summary>
    /// A single, global UI element that appears above the target of a parryable attack.
    /// Managed directly by ParryManager for maximum reliability.
    /// </summary>
    public class ParryPopupUI : MonoBehaviour
    {
        public static ParryPopupUI Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject visuals;
        [SerializeField] private Image iconImage;

        [Header("Positioning")]
        [SerializeField] private Vector3 worldOffset = new Vector3(0, 3f, 0);

        private CombatantController currentTarget;
        private UnityEngine.Camera mainCamera;
        private Coroutine activeRoutine;

        private void Awake()
        {
            Instance = this;
            mainCamera = UnityEngine.Camera.main;
            if (visuals != null) visuals.SetActive(false);
        }

        private void Update()
        {
            if (currentTarget == null || visuals == null || !visuals.activeSelf) return;

            if (currentTarget.VisualRepresentation != null)
            {
                Vector3 worldPos = currentTarget.VisualRepresentation.transform.position + worldOffset;
                transform.position = mainCamera.WorldToScreenPoint(worldPos);
            }
        }

        public void Show(CombatantController target)
        {
            Debug.Log($"[ParryPopupUI] Show() CALLED — target: {target.Name}, caller: {new System.Diagnostics.StackTrace(1, false).GetFrame(0)?.GetMethod()?.DeclaringType?.Name ?? "unknown"}, already visible: {visuals != null && visuals.activeSelf}");

            currentTarget = target;
            if (visuals != null) visuals.SetActive(true);

            if (activeRoutine != null) StopCoroutine(activeRoutine);
            activeRoutine = StartCoroutine(PulseRoutine());
        }

        public void Hide()
        {
            Debug.Log($"[ParryPopupUI] Hide() CALLED — caller: {new System.Diagnostics.StackTrace(1, false).GetFrame(0)?.GetMethod()?.DeclaringType?.Name ?? "unknown"}");

            if (visuals != null) visuals.SetActive(false);
            currentTarget = null;
        }

        private IEnumerator PulseRoutine()
        {
            float pulsePeriod = 0.15f;
            float pulseScale = 1.25f;

            while (true)
            {
                float t = (Time.unscaledTime % pulsePeriod) / pulsePeriod;
                float s = Mathf.Lerp(1f, pulseScale, Mathf.Sin(t * Mathf.PI));
                if (iconImage != null) iconImage.transform.localScale = Vector3.one * s;
                yield return null;
            }
        }
    }
}
