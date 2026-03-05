using UnityEngine;
using Soulcast.Audio;

namespace Soulcast.Puzzles
{
    /// <summary>
    /// A track piece that rotates when a lever is pulled.
    /// Informs the OreCartController whether the track is currently aligned and safe to pass.
    /// </summary>
    public class RotatingTrackSegment : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [SerializeField] private float alignedAngle = 0f;
        [SerializeField] private float misalignedAngle = 90f;
        [SerializeField] private float rotationSpeed = 90f;
        [SerializeField] private LeverRotationAxis rotationAxis = LeverRotationAxis.Y;

        [Tooltip("Is this track segment aligned (passable) at the start of the scene?")]
        [SerializeField] private bool startAligned = true;

        [Header("Audio")]
        [SerializeField] private AudioClip startRotateSound;
        [SerializeField] private AudioClip finishRotateSound;

        private float targetAngle;
        private float currentAngle;
        private bool isMoving;

        /// <summary>True when the track is currently rotating.</summary>
        public bool IsMoving => isMoving;

        /// <summary>True when the track is at its alignedAngle and has finished rotating.</summary>
        public bool IsAligned => !isMoving && Mathf.Approximately(currentAngle, alignedAngle);

        /// <summary>Current rotation angle of this track segment.</summary>
        public float CurrentAngle => currentAngle;

        private void Awake()
        {
            // Derive initial angle from startAligned — do NOT override the existing transform rotation.
            currentAngle = startAligned ? alignedAngle : misalignedAngle;
            targetAngle = currentAngle;
        }

        private void Update()
        {
            if (!isMoving) return;

            currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
            ApplyRotation(currentAngle);

            if (Mathf.Approximately(currentAngle, targetAngle))
            {
                isMoving = false;
                if (finishRotateSound != null && AudioManager.Instance != null)
                    AudioManager.Instance.PlaySFX(finishRotateSound);
            }
        }

        /// <summary>Toggles between alignedAngle and misalignedAngle.</summary>
        public void ToggleAlignment()
        {
            float nextAngle = Mathf.Approximately(currentAngle, alignedAngle) ? misalignedAngle : alignedAngle;
            SetAngle(nextAngle);
        }

        /// <summary>Sets the alignment state and starts rotation toward the target angle.</summary>
        public void SetAlignment(bool aligned)
        {
            SetAngle(aligned ? alignedAngle : misalignedAngle);
        }

        /// <summary>Rotates the track segment to an explicit angle. Used by levers with custom rotation ranges.</summary>
        public void SetAngle(float angle)
        {
            targetAngle = angle;
            isMoving = true;

            if (startRotateSound != null && AudioManager.Instance != null)
                AudioManager.Instance.PlaySFX(startRotateSound);
        }

        private void ApplyRotation(float angle)
        {
            Vector3 euler = transform.localEulerAngles;
            switch (rotationAxis)
            {
                case LeverRotationAxis.X: euler.x = angle; break;
                case LeverRotationAxis.Y: euler.y = angle; break;
                case LeverRotationAxis.Z: euler.z = angle; break;
            }
            transform.localEulerAngles = euler;
        }
    }
}
