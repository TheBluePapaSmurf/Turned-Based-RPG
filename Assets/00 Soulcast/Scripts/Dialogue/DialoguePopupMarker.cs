using UnityEngine;

namespace Soulcast.DialogueSystem
{
    public class DialoguePopupMarker : MonoBehaviour
    {
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float bobHeight = 0.3f;
        [SerializeField] private float fadeInDuration = 0.3f;
        [SerializeField] private float autoDestroyAfter = 2f;

        private Vector3 startPosition;
        private float timeAlive = 0f;
        private SpriteRenderer spriteRenderer;
        private bool isFadingIn = true;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();

            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = 0f;
                spriteRenderer.color = color;
            }
        }
        private void Start()
        {
            startPosition = new Vector3(0, 2 , 0);
            transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }

        private void Update()
        {
            timeAlive += Time.deltaTime;

            HandleFadeIn();
            HandleBobbing();
            HandleAutoDestroy();
        }

        private void HandleFadeIn()
        {
            if (!isFadingIn || spriteRenderer == null) return;

            float fadeProgress = Mathf.Clamp01(timeAlive / fadeInDuration);

            Color color = spriteRenderer.color;
            color.a = fadeProgress;
            spriteRenderer.color = color;

            if (fadeProgress >= 1f)
            {
                isFadingIn = false;
            }
        }

        private void HandleBobbing()
        {
            float yOffset = Mathf.Abs(Mathf.Sin(timeAlive * bobSpeed)) * bobHeight;
            transform.localPosition = startPosition + Vector3.up * yOffset;
        }

        private void HandleAutoDestroy()
        {
            if (autoDestroyAfter > 0f && timeAlive >= autoDestroyAfter)
            {
                Destroy(gameObject);
            }
        }

        public void DestroyMarker()
        {
            Destroy(gameObject);
        }
    }
}
