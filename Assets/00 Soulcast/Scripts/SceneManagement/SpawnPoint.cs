using UnityEngine;

namespace Soulcast.SceneManagement
{
    public class SpawnPoint : MonoBehaviour
    {
        [Header("Spawn Point Configuration")]
        [SerializeField] private SpawnPointLabel spawnLabel = SpawnPointLabel.A;

        [TextArea(2, 3)]
        [SerializeField] private string description;

        public SpawnPointLabel Label => spawnLabel;
        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;

        private void OnDrawGizmos()
        {
            Gizmos.color = GetLabelColor(spawnLabel);
            Gizmos.DrawWireSphere(transform.position, 0.5f);
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 1.5f);
        }

        private void OnDrawGizmosSelected()
        {
            Color labelColor = GetLabelColor(spawnLabel);
            labelColor.a = 1f;
            Gizmos.color = labelColor;
            Gizmos.DrawSphere(transform.position, 0.5f);

            Vector3 arrowStart = transform.position;
            Vector3 arrowEnd = transform.position + transform.forward * 2f;
            Gizmos.DrawLine(arrowStart, arrowEnd);

            Vector3 arrowRight = Quaternion.Euler(0, 30, 0) * -transform.forward * 0.5f;
            Vector3 arrowLeft = Quaternion.Euler(0, -30, 0) * -transform.forward * 0.5f;
            Gizmos.DrawLine(arrowEnd, arrowEnd + arrowRight);
            Gizmos.DrawLine(arrowEnd, arrowEnd + arrowLeft);

            Gizmos.color = new Color(labelColor.r, labelColor.g, labelColor.b, 0.2f);
            Gizmos.DrawSphere(transform.position, 1.5f);
        }

        private Color GetLabelColor(SpawnPointLabel label)
        {
            switch (label)
            {
                case SpawnPointLabel.A: return new Color(1f, 0f, 0f, 0.7f);
                case SpawnPointLabel.B: return new Color(0f, 1f, 0f, 0.7f);
                case SpawnPointLabel.C: return new Color(0f, 0.5f, 1f, 0.7f);
                case SpawnPointLabel.D: return new Color(1f, 1f, 0f, 0.7f);
                case SpawnPointLabel.E: return new Color(1f, 0f, 1f, 0.7f);
                case SpawnPointLabel.F: return new Color(0f, 1f, 1f, 0.7f);
                case SpawnPointLabel.G: return new Color(1f, 0.5f, 0f, 0.7f);
                case SpawnPointLabel.H: return new Color(0.5f, 0f, 1f, 0.7f);
                default: return Color.white;
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            gameObject.name = $"SpawnPoint_{spawnLabel}";
        }
#endif
    }
}
