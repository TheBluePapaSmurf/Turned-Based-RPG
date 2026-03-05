using UnityEngine;

namespace Soulcast.Camera
{
    public class CameraFollowController : MonoBehaviour
    {
        [Header("Target Settings")]
        [SerializeField] private Transform playerTarget;

        /// <summary>Returns the current player target transform.</summary>
        public Transform PlayerTarget => playerTarget;

        [Header("Top-Down Camera Settings")]
        [SerializeField] private float cameraHeight = 10f;
        [SerializeField] private float cameraDistance = 8f;
        [SerializeField] private float cameraAngle = 45f;

        [Header("Follow Settings")]
        [SerializeField] private float followSmoothSpeed = 5f;
        [SerializeField] private bool smoothRotation = false;
        [SerializeField] private float rotationSmoothSpeed = 3f;

        [Header("Offset Settings")]
        [SerializeField] private Vector3 targetOffset = Vector3.zero;

        private Vector3 currentVelocity;

        private void LateUpdate()
        {
            if (playerTarget == null)
                return;

            FollowPlayerTopDown();
        }

        private void FollowPlayerTopDown()
        {
            Vector3 targetPosition = playerTarget.position + targetOffset;

            float angleInRadians = cameraAngle * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(0f, cameraHeight, -cameraDistance * Mathf.Cos(angleInRadians));

            Vector3 desiredPosition = targetPosition + offset;

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref currentVelocity,
                1f / followSmoothSpeed
            );

            Vector3 lookAtPosition = targetPosition;
            Quaternion targetRotation = Quaternion.LookRotation(lookAtPosition - transform.position);

            if (smoothRotation)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSmoothSpeed * Time.deltaTime
                );
            }
            else
            {
                transform.rotation = targetRotation;
            }
        }

        public void SetPlayerTarget(Transform newTarget)
        {
            playerTarget = newTarget;
        }

        public void SetCameraHeight(float height)
        {
            cameraHeight = height;
        }

        public void SetCameraDistance(float distance)
        {
            cameraDistance = distance;
        }

        public void SetCameraAngle(float angle)
        {
            cameraAngle = Mathf.Clamp(angle, 0f, 90f);
        }
    }
}
