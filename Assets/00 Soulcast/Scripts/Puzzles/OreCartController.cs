using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Soulcast.Player;

namespace Soulcast.Puzzles
{
    [Serializable]
    public struct WaypointSettings
    {
        public Transform transform;
        public bool isCurve;
    }

    /// <summary>
    /// Controls an ore cart that follows a waypoint-defined track path.
    /// Supports both straight (Linear) and curved (Spline) segments.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class OreCartController : MonoBehaviour
    {
        [Header("Path Configuration")]
        [Tooltip("Ordered waypoints. Mark waypoints as 'Is Curve' to create a smooth bend through that point.")]
        [SerializeField] private WaypointSettings[] trackWaypoints;

        [Header("Push Interaction")]
        [Tooltip("Cart speed in units per second while being pushed.")]
        [SerializeField] private float pushSpeed = 3f;

        [Tooltip("Distance from cart center within which the player can interact.")]
        [SerializeField] private float pushDetectionRange = 2.5f;

        [Tooltip("Layer mask for detecting the player.")]
        [SerializeField] private LayerMask playerLayerMask;

        [Header("Rotation")]
        [Tooltip("How fast the cart rotates at corners (degrees per second).")]
        [SerializeField] private float rotationSpeed = 360f;

        [Header("Smoothing")]
        [Tooltip("Enable Catmull-Rom spline smoothing for the path.")]
        [SerializeField] private bool usePathSmoothing = true;

        [Tooltip("Number of segments to generate between each waypoint pair.")]
        [SerializeField] private int pathSubdivisions = 10;

        [Header("Goal Settings")]
        [Tooltip("Transform marking the goal position on the track.")]
        [SerializeField] private Transform goalMarker;

        [Tooltip("How close the cart must be to the goal (in path distance) to count as solved.")]
        [SerializeField] private float goalThreshold = 0.5f;

        [Tooltip("Snap the cart exactly to the goal position when within threshold.")]
        [SerializeField] private bool snapToGoalOnReach = true;

        [Header("Events")]
        [SerializeField] private UnityEvent onPushStarted;
        [SerializeField] private UnityEvent onPushEnded;
        [SerializeField] private UnityEvent onGoalReached;
        [SerializeField] private UnityEvent onGoalLeft;

        [Header("UI")]
        [Tooltip("The interaction prompt UI panel (OreCartInteractionPrompt component).")]
        [SerializeField] private OreCartInteractionPrompt promptUI;

        [Header("Player Locking")]
        [Tooltip("Distance behind the cart where the player is locked while pushing.")]
        [SerializeField] private float playerPushOffset = 1.5f;

        [Tooltip("How fast the player rotates to match the cart direction while pushing.")]
        [SerializeField] private float playerRotationSpeed = 10f;

        private const string PromptPush = "[E]  To Push";
        private const string PromptRelease = "[E]  To Release";

        /// <summary>Fired when the cart reaches the goal zone.</summary>
        public event Action GoalReached;

        /// <summary>Fired when the cart leaves the goal zone.</summary>
        public event Action GoalLeft;

        public bool IsAtGoal => isAtGoal;
        public bool IsBeingPushed => isBeingPushed;
        public bool IsPlayerInRange => isPlayerInRange;
        public float CurrentPathProgress => currentPathProgress;
        public float TotalPathLength => totalPathLength;

        private Rigidbody cartRigidbody;
        private PlayerInputActions inputActions;

        private float[] segmentLengths;
        private float totalPathLength;
        private float currentPathProgress;
        private float goalPathProgress;
        private int currentSegmentIndex;

        private Vector3[] bakedPathPoints;
        private float[] bakedSegmentLengths;

        private bool isBeingPushed;
        private bool isAtGoal;
        private bool isPlayerInRange;
        private Vector2 cachedMoveInput;

        private CharacterController playerCharacterController;
        private PlayerMovementController playerMovementController;
        private Animator playerAnimator;
        private Transform playerTransform;

        private static readonly int AnimatorSpeedHash = Animator.StringToHash("Speed");
        private static readonly int AnimatorIsPushingHash = Animator.StringToHash("IsPushing");

        private void Awake()
        {
            cartRigidbody = GetComponent<Rigidbody>();
            cartRigidbody.isKinematic = true;
            cartRigidbody.useGravity = false;

            inputActions = new PlayerInputActions();
            ComputePathData();
        }

        private void OnEnable()
        {
            inputActions.Player.Enable();
            inputActions.Player.Interact.performed += HandleInteractPerformed;
        }

        private void OnDisable()
        {
            inputActions.Player.Interact.performed -= HandleInteractPerformed;
            inputActions.Player.Disable();

            if (isBeingPushed)
                EndPush();
        }

        /// <summary>
        /// Generates path points. Segments are linear (Lerp) by default, but smooth (Spline) 
        /// through any waypoint marked as 'isCurve'.
        /// </summary>
        private void ComputePathData()
        {
            if (trackWaypoints == null || trackWaypoints.Length < 2)
            {
                Debug.LogError($"[OreCartController] Needs at least 2 waypoints on '{gameObject.name}'.", this);
                enabled = false;
                return;
            }

            int wpCount = trackWaypoints.Length;
            int subdivisions = Mathf.Max(1, pathSubdivisions);
            
            // Temporary list to hold baked points
            var pointsList = new System.Collections.Generic.List<Vector3>();

            for (int i = 0; i < wpCount - 1; i++)
            {
                WaypointSettings current = trackWaypoints[i];
                WaypointSettings next = trackWaypoints[i + 1];

                // If either this point or the next is a curve center, we subdivide for smoothness
                if (current.isCurve || next.isCurve)
                {
                    for (int s = 0; s < subdivisions; s++)
                    {
                        float t = (float)s / subdivisions;
                        pointsList.Add(GetCatmullRomPosition(i, t));
                    }
                }
                else
                {
                    // Perfectly straight segment
                    pointsList.Add(current.transform.position);
                }
            }
            
            // Add final point
            pointsList.Add(trackWaypoints[^1].transform.position);
            
            bakedPathPoints = pointsList.ToArray();
            int totalBakedSegments = bakedPathPoints.Length - 1;
            bakedSegmentLengths = new float[totalBakedSegments];
            totalPathLength = 0f;

            // Compute total length and segment lengths
            for (int i = 0; i < totalBakedSegments; i++)
            {
                bakedSegmentLengths[i] = Vector3.Distance(bakedPathPoints[i], bakedPathPoints[i + 1]);
                totalPathLength += bakedSegmentLengths[i];
            }

            currentPathProgress = ProjectPositionOntoPath(transform.position);
            currentSegmentIndex = GetSegmentIndexAtProgress(currentPathProgress);

            if (goalMarker != null)
                goalPathProgress = ProjectPositionOntoPath(goalMarker.position);
        }

        private Vector3 GetCatmullRomPosition(int i, float t)
        {
            Vector3 p0 = trackWaypoints[Mathf.Max(0, i - 1)].transform.position;
            Vector3 p1 = trackWaypoints[i].transform.position;
            Vector3 p2 = trackWaypoints[Mathf.Min(trackWaypoints.Length - 1, i + 1)].transform.position;
            Vector3 p3 = trackWaypoints[Mathf.Min(trackWaypoints.Length - 1, i + 2)].transform.position;

            return 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * (t * t) +
                (-p0 + 3f * p1 - 3f * p2 + p3) * (t * t * t)
            );
        }

        /// <summary>Returns the world position at a given progress value along the path.</summary>
        private Vector3 GetPositionAtProgress(float progress)
        {
            float accumulated = 0f;

            for (int i = 0; i < bakedSegmentLengths.Length; i++)
            {
                float segmentEnd = accumulated + bakedSegmentLengths[i];

                if (progress <= segmentEnd || i == bakedSegmentLengths.Length - 1)
                {
                    float localT = bakedSegmentLengths[i] > 0.001f
                        ? (progress - accumulated) / bakedSegmentLengths[i]
                        : 0f;

                    return Vector3.Lerp(
                        bakedPathPoints[i],
                        bakedPathPoints[i + 1],
                        Mathf.Clamp01(localT)
                    );
                }

                accumulated = segmentEnd;
            }

            return bakedPathPoints[^1];
        }

        /// <summary>Returns the normalized direction of a path segment.</summary>
        private Vector3 GetSegmentDirection(int segmentIndex)
        {
            segmentIndex = Mathf.Clamp(segmentIndex, 0, bakedPathPoints.Length - 2);
            return (bakedPathPoints[segmentIndex + 1] - bakedPathPoints[segmentIndex]).normalized;
        }

        /// <summary>Returns which segment the cart is on at a given progress value.</summary>
        private int GetSegmentIndexAtProgress(float progress)
        {
            float accumulated = 0f;

            for (int i = 0; i < bakedSegmentLengths.Length; i++)
            {
                accumulated += bakedSegmentLengths[i];
                if (progress <= accumulated)
                    return i;
            }

            return bakedSegmentLengths.Length - 1;
        }

        /// <summary>
        /// Projects a world position onto the closest point on the path and returns the progress value.
        /// </summary>
        private float ProjectPositionOntoPath(Vector3 worldPosition)
        {
            float closestProgress = 0f;
            float closestDistanceSqr = float.MaxValue;
            float accumulated = 0f;

            for (int i = 0; i < bakedSegmentLengths.Length; i++)
            {
                Vector3 segmentStart = bakedPathPoints[i];
                Vector3 segmentEnd = bakedPathPoints[i + 1];
                Vector3 segmentDelta = segmentEnd - segmentStart;

                float segmentLengthSqr = segmentDelta.sqrMagnitude;
                float projectionFactor = segmentLengthSqr > 0.0001f
                    ? Mathf.Clamp01(Vector3.Dot(worldPosition - segmentStart, segmentDelta) / segmentLengthSqr)
                    : 0f;

                Vector3 closestPoint = Vector3.Lerp(segmentStart, segmentEnd, projectionFactor);
                float distanceSqr = (worldPosition - closestPoint).sqrMagnitude;

                if (distanceSqr < closestDistanceSqr)
                {
                    closestDistanceSqr = distanceSqr;
                    closestProgress = accumulated + projectionFactor * bakedSegmentLengths[i];
                }

                accumulated += bakedSegmentLengths[i];
            }

            return closestProgress;
        }

        private void Update()
        {
            CheckPlayerProximity();
            CheckGoalState();

            if (isBeingPushed)
            {
                cachedMoveInput = inputActions.Player.Move.ReadValue<Vector2>();
                LockPlayerBehindCart();
            }
        }

        private void FixedUpdate()
        {
            if (!isBeingPushed)
                return;

            ApplyPushMovement();
            ApplyPositionAndRotation();
        }

        /// <summary>Detects whether a player collider is within push range.</summary>
        private void CheckPlayerProximity()
        {
            Collider[] nearbyColliders = Physics.OverlapSphere(
                transform.position,
                pushDetectionRange,
                playerLayerMask,
                QueryTriggerInteraction.Ignore
            );

            bool playerNearby = nearbyColliders.Length > 0;

            // Player just entered range: cache references and show prompt
            if (playerNearby && !isPlayerInRange)
            {
                CachePlayerReferences(nearbyColliders[0]);
                promptUI?.Show(PromptPush);
            }

            // Player just left range: hide prompt and release push
            if (!playerNearby && isPlayerInRange)
            {
                if (isBeingPushed)
                    EndPush();

                promptUI?.Hide();
            }

            isPlayerInRange = playerNearby;
        }

        /// <summary>Caches CharacterController, PlayerMovementController and Animator from the detected player.</summary>
        private void CachePlayerReferences(Collider playerCollider)
        {
            playerCharacterController = playerCollider.GetComponent<CharacterController>();

            if (playerCharacterController == null)
                playerCharacterController = playerCollider.GetComponentInParent<CharacterController>();

            if (playerCharacterController != null)
            {
                playerTransform = playerCharacterController.transform;
                playerMovementController = playerTransform.GetComponent<PlayerMovementController>();
                playerAnimator = playerTransform.GetComponent<Animator>();
            }
        }

        /// <summary>Toggles push mode when the player presses Interact.</summary>
        private void HandleInteractPerformed(InputAction.CallbackContext context)
        {
            if (!isPlayerInRange)
                return;

            if (isBeingPushed)
                EndPush();
            else
                StartPush();
        }

        private void StartPush()
        {
            isBeingPushed = true;
            playerMovementController?.FreezeMovementInput();
            
            if (playerAnimator != null)
                playerAnimator.SetBool(AnimatorIsPushingHash, true);

            promptUI?.Show(PromptRelease);
            onPushStarted?.Invoke();
        }

        private void EndPush()
        {
            isBeingPushed = false;
            cachedMoveInput = Vector2.zero;
            playerMovementController?.UnfreezeMovementInput();

            if (playerAnimator != null)
            {
                playerAnimator.SetBool(AnimatorIsPushingHash, false);
                playerAnimator.SetFloat(AnimatorSpeedHash, 0f);
            }

            // Show push prompt again if player is still nearby
            if (isPlayerInRange)
                promptUI?.Show(PromptPush);

            onPushEnded?.Invoke();
        }

        /// <summary>
        /// Locks the player's XZ position directly behind the cart while pushing.
        /// Gravity is still handled by the player's own PlayerMovementController.
        /// Also drives the player's animator Speed to match the push movement.
        /// </summary>
        private void LockPlayerBehindCart()
        {
            if (playerCharacterController == null || playerTransform == null)
                return;

            Vector3 cartForward = GetSegmentDirection(currentSegmentIndex);
            Vector3 targetPosition = transform.position - cartForward * playerPushOffset;

            // Only override XZ — Y is handled by the player's gravity
            Vector3 horizontalDelta = new Vector3(
                targetPosition.x - playerTransform.position.x,
                0f,
                targetPosition.z - playerTransform.position.z
            );

            playerCharacterController.Move(horizontalDelta);

            // Rotate player to face the same direction as the cart
            if (cartForward.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(cartForward, Vector3.up);
                playerTransform.rotation = Quaternion.Slerp(
                    playerTransform.rotation,
                    targetRotation,
                    playerRotationSpeed * Time.deltaTime
                );
            }

            // Drive animator to show walk animation proportional to push input
            if (playerAnimator != null)
            {
                float pushMagnitude = Mathf.Abs(Vector3.Dot(
                    new Vector3(cachedMoveInput.x, 0f, cachedMoveInput.y),
                    cartForward
                ));
                playerAnimator.SetFloat(AnimatorSpeedHash, pushMagnitude * pushSpeed);
            }
        }

        /// <summary>
        /// Projects the player's 2D input onto the current segment's 3D direction.
        /// Positive dot product = push forward along path, negative = push backward.
        /// </summary>
        private void ApplyPushMovement()
        {
            Vector3 worldMoveInput = new Vector3(cachedMoveInput.x, 0f, cachedMoveInput.y);
            Vector3 segmentDirection = GetSegmentDirection(currentSegmentIndex);

            float pushMagnitude = Vector3.Dot(worldMoveInput, segmentDirection);

            currentPathProgress = Mathf.Clamp(
                currentPathProgress + pushMagnitude * pushSpeed * Time.fixedDeltaTime,
                0f,
                totalPathLength
            );

            currentSegmentIndex = GetSegmentIndexAtProgress(currentPathProgress);
        }

        /// <summary>
        /// Moves the cart to its path position and smoothly rotates it to face the current segment direction.
        /// </summary>
        private void ApplyPositionAndRotation()
        {
            Vector3 targetPosition = GetPositionAtProgress(currentPathProgress);
            cartRigidbody.MovePosition(targetPosition);

            Vector3 segmentDirection = GetSegmentDirection(currentSegmentIndex);
            if (segmentDirection.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(segmentDirection, Vector3.up);
                Quaternion smoothedRotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.fixedDeltaTime
                );
                cartRigidbody.MoveRotation(smoothedRotation);
            }
        }

        /// <summary>Checks if the cart is within the goal threshold and fires events on state change.</summary>
        private void CheckGoalState()
        {
            if (goalMarker == null)
                return;

            bool nowAtGoal = Mathf.Abs(currentPathProgress - goalPathProgress) <= goalThreshold;

            if (nowAtGoal && !isAtGoal)
            {
                isAtGoal = true;

                if (snapToGoalOnReach && isBeingPushed)
                {
                    currentPathProgress = goalPathProgress;
                    currentSegmentIndex = GetSegmentIndexAtProgress(currentPathProgress);
                    cartRigidbody.MovePosition(GetPositionAtProgress(goalPathProgress));
                    EndPush();
                }

                onGoalReached?.Invoke();
                GoalReached?.Invoke();
            }
            else if (!nowAtGoal && isAtGoal)
            {
                isAtGoal = false;
                onGoalLeft?.Invoke();
                GoalLeft?.Invoke();
            }
        }

        /// <summary>Resets the cart to the start of the path.</summary>
        public void ResetCart()
        {
            if (isBeingPushed)
                EndPush();

            currentPathProgress = 0f;
            currentSegmentIndex = 0;
            isAtGoal = false;

            Vector3 startPosition = GetPositionAtProgress(0f);
            transform.position = startPosition;
            cartRigidbody.MovePosition(startPosition);

            Vector3 startDirection = GetSegmentDirection(0);
            if (startDirection.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(startDirection, Vector3.up);
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (trackWaypoints == null || trackWaypoints.Length < 2)
                return;

            // Draw waypoint markers with labels
            for (int i = 0; i < trackWaypoints.Length; i++)
            {
                Transform wp = trackWaypoints[i].transform;
                if (wp == null) continue;

                Gizmos.color = trackWaypoints[i].isCurve ? Color.yellow : Color.white;
                if (i == 0) Gizmos.color = Color.green;
                if (i == trackWaypoints.Length - 1) Gizmos.color = Color.red;

                Gizmos.DrawWireSphere(wp.position, 0.25f);
                string label = trackWaypoints[i].isCurve ? $"CURVE {i}" : $"WP {i}";
                UnityEditor.Handles.Label(wp.position + Vector3.up * 0.5f, label);
            }

            // Draw baked path
            if (bakedPathPoints != null && bakedPathPoints.Length > 1)
            {
                Gizmos.color = new Color(1, 0.5f, 0, 0.5f);
                for (int i = 0; i < bakedPathPoints.Length - 1; i++)
                {
                    Gizmos.DrawLine(bakedPathPoints[i], bakedPathPoints[i + 1]);
                }
            }
        }
#endif
    }
}
