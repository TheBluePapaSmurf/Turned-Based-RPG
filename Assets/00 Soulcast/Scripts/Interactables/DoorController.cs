using UnityEngine;
using UnityEngine.Events;

namespace Soulcast.Interactables
{
    /// <summary>
    /// Animates one or two door panels open and closed.
    /// Call OpenLeftDoor, OpenRightDoor, OpenBothDoors, or CloseDoors from UnityEvents
    /// (e.g. triggered by OreCartPuzzleManager.OnPuzzleCompleted or a trigger zone).
    /// </summary>
    public class DoorController : MonoBehaviour
    {
        [Header("Door Panels")]
        [Tooltip("Transform of the left door panel. Leave empty if the frame has only one door.")]
        [SerializeField] private Transform leftDoor;

        [Tooltip("Transform of the right door panel. Leave empty if the frame has only one door.")]
        [SerializeField] private Transform rightDoor;

        [Header("Open Settings")]
        [Tooltip("Angle in degrees the left door rotates to when fully open (local Y axis).")]
        [SerializeField] private float leftDoorOpenAngle = -90f;

        [Tooltip("Angle in degrees the right door rotates to when fully open (local Y axis).")]
        [SerializeField] private float rightDoorOpenAngle = 90f;

        [Tooltip("Speed in degrees per second at which doors swing open or close.")]
        [SerializeField] private float doorSwingSpeed = 90f;

        [Header("Events")]
        [SerializeField] private UnityEvent onDoorsFullyOpen;
        [SerializeField] private UnityEvent onDoorFullyClosed;

        private float leftClosedAngle;
        private float rightClosedAngle;

        private float leftCurrentAngle;
        private float rightCurrentAngle;

        private float leftTargetAngle;
        private float rightTargetAngle;

        private bool leftIsMoving;
        private bool rightIsMoving;
        private bool hasFiredfullOpenEvent;

        private void Awake()
        {
            // Snapshot the closed angles from the current transform at scene start
            if (leftDoor != null)
            {
                leftClosedAngle = leftDoor.localEulerAngles.y;
                leftCurrentAngle = leftClosedAngle;
                leftTargetAngle = leftClosedAngle;
            }

            if (rightDoor != null)
            {
                rightClosedAngle = rightDoor.localEulerAngles.y;
                rightCurrentAngle = rightClosedAngle;
                rightTargetAngle = rightClosedAngle;
            }
        }

        private void Update()
        {
            AnimateDoor(
                leftDoor,
                ref leftCurrentAngle,
                leftTargetAngle,
                ref leftIsMoving
            );

            AnimateDoor(
                rightDoor,
                ref rightCurrentAngle,
                rightTargetAngle,
                ref rightIsMoving
            );

            CheckFullyOpenEvent();
        }

        // ────────────────────────────────────────────────────────────────
        // Public API — call these from UnityEvents
        // ────────────────────────────────────────────────────────────────

        /// <summary>Swings the left door panel open.</summary>
        public void OpenLeftDoor()
        {
            SetLeftTarget(leftDoorOpenAngle);
        }

        /// <summary>Swings the right door panel open.</summary>
        public void OpenRightDoor()
        {
            SetRightTarget(rightDoorOpenAngle);
        }

        /// <summary>Swings both door panels open simultaneously.</summary>
        public void OpenBothDoors()
        {
            SetLeftTarget(leftDoorOpenAngle);
            SetRightTarget(rightDoorOpenAngle);
        }

        /// <summary>Swings both door panels back to their closed position.</summary>
        public void CloseDoors()
        {
            SetLeftTarget(leftClosedAngle);
            SetRightTarget(rightClosedAngle);
            hasFiredfullOpenEvent = false;
        }

        /// <summary>Closes a single door: left if isLeft is true, right otherwise.</summary>
        public void CloseDoor(bool isLeft)
        {
            if (isLeft) SetLeftTarget(leftClosedAngle);
            else SetRightTarget(rightClosedAngle);
        }

        // ────────────────────────────────────────────────────────────────
        // Internal
        // ────────────────────────────────────────────────────────────────

        /// <summary>Sets the left door's rotation target if the panel is assigned.</summary>
        private void SetLeftTarget(float angle)
        {
            if (leftDoor == null) return;
            leftTargetAngle = angle;
            leftIsMoving = true;
            hasFiredfullOpenEvent = false;
        }

        /// <summary>Sets the right door's rotation target if the panel is assigned.</summary>
        private void SetRightTarget(float angle)
        {
            if (rightDoor == null) return;
            rightTargetAngle = angle;
            rightIsMoving = true;
            hasFiredfullOpenEvent = false;
        }

        /// <summary>Steps a single door panel toward its target angle and applies the rotation.</summary>
        private void AnimateDoor(
            Transform door,
            ref float currentAngle,
            float targetAngle,
            ref bool isMoving)
        {
            if (door == null || !isMoving) return;

            currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, doorSwingSpeed * Time.deltaTime);

            Vector3 euler = door.localEulerAngles;
            euler.y = currentAngle;
            door.localEulerAngles = euler;

            if (Mathf.Approximately(currentAngle, targetAngle))
            {
                isMoving = false;

                bool isClosed = Mathf.Approximately(currentAngle, leftClosedAngle)
                             || Mathf.Approximately(currentAngle, rightClosedAngle);

                if (isClosed)
                    onDoorFullyClosed?.Invoke();
            }
        }

        /// <summary>Fires OnDoorsFullyOpen once when all active doors have finished opening.</summary>
        private void CheckFullyOpenEvent()
        {
            if (hasFiredfullOpenEvent) return;
            if (leftIsMoving || rightIsMoving) return;

            bool leftOpen = leftDoor == null || Mathf.Approximately(leftCurrentAngle, leftDoorOpenAngle);
            bool rightOpen = rightDoor == null || Mathf.Approximately(rightCurrentAngle, rightDoorOpenAngle);

            if (leftOpen && rightOpen)
            {
                hasFiredfullOpenEvent = true;
                onDoorsFullyOpen?.Invoke();
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (leftDoor != null)
            {
                UnityEditor.Handles.Label(
                    leftDoor.position + Vector3.up * 0.3f,
                    $"Left: {leftCurrentAngle:F0}° → {leftTargetAngle:F0}°"
                );
            }

            if (rightDoor != null)
            {
                UnityEditor.Handles.Label(
                    rightDoor.position + Vector3.up * 0.3f,
                    $"Right: {rightCurrentAngle:F0}° → {rightTargetAngle:F0}°"
                );
            }
        }
#endif
    }
}
