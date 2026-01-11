using UnityEngine;

namespace Soulcast.Combat.UI
{
    public class TargetIndicatorAnimator : MonoBehaviour
    {
        [Header("Animation Settings")]
        [SerializeField] private float rotationSpeed = 100f;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float bobHeight = 0.3f;
        [SerializeField] private float pulseSpeed = 2f;
        [SerializeField] private float pulseScale = 0.1f;

        private Vector3 baseScale;
        private float bobOffset;

        private void Start()
        {
            baseScale = transform.localScale;
            bobOffset = Random.Range(0f, Mathf.PI * 2f);
        }

        private void Update()
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);

            float bob = Mathf.Sin(Time.time * bobSpeed + bobOffset) * bobHeight;
            
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseScale;
            transform.localScale = baseScale * pulse;
        }
    }
}
