using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using DamageNumbersPro;
using Soulcast.Player;

namespace Soulcast.Puzzles
{
    [Serializable]
    public struct WaypointSettings
    {
        public Transform transform;
        public bool isCurve;
    }

    [Serializable]
    public struct TrackJunction
    {
        [Tooltip("The rotating track piece that gates this junction.")]
        public RotatingTrackSegment segment;

        [Tooltip("The angle (degrees) the segment must be at for THIS cart to pass. Compared against the segment's CurrentAngle within a small tolerance.")]
        public float requiredAngle;

        [Tooltip("Tolerance in degrees for the required angle comparison.")]
        public float angleTolerance;

        [Tooltip("Index of the waypoint where the cart is blocked when approaching forward (e.g. 1 for WP_CornerStart).")]
        public int forwardBlockWaypointIndex;

        [Tooltip("Index of the waypoint where the cart is blocked when approaching backward (e.g. 3 for WP_CornerEnd).")]
        public int backwardBlockWaypointIndex;
    }

    /// <summary>
    /// Controls an ore cart that follows a waypoint-defined track path.
    /// Supports multiple switchable tracks and both straight (Linear) and curved (Spline) segments.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class OreCartController : MonoBehaviour
    {
        [Header("Track Configuration")]
        [Tooltip("Available track configurations. Index 0 is the default track. Use TrackSwitchLever to switch between them at runtime.")]
        [SerializeField] private TrackConfiguration[] availableTracks;

        [Header("Smoothing")]
        [Tooltip("Enable Catmull-Rom spline smoothing for the path.")]
        [SerializeField] private bool usePathSmoothing = true;

        [Tooltip("Number of segments to generate between each waypoint pair.")]
        [SerializeField] private int pathSubdivisions = 10;

        [Header("Push Interaction")]
        [Tooltip("Cart speed in units per second while being pushed.")]
        [SerializeField] private float pushSpeed = 3f;

        [Header("Junction Logic")]
        [SerializeField] private TrackJunction[] junctions;

        [Tooltip("Distance from cart center within which the player can interact.")]
        [SerializeField] private float pushDetectionRange = 2.5f;

        [Tooltip("Layer mask for detecting the player.")]
        [SerializeField] private LayerMask playerLayerMask;

        [Header("Rotation")]
        [Tooltip("How fast the cart rotates at corners (degrees per second).")]
        [SerializeField] private float rotationSpeed = 360f;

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
        [SerializeField] private UnityEvent<int> onTrackSwitched;

        [Header("Interact Prompt (DamageNumbersPro)")]
        [Tooltip("DamageNumbersPro InteractText prefab for the 3D world-space prompt above the cart.")]
        [SerializeField] private DamageNumber interactTextPrefab;

        [Tooltip("Height offset above the cart where the prompt spawns.")]
        [SerializeField] private float promptHeightOffset = 1.5f;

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

        /// <summary>Fired when the active track is switched. Passes the new track index.</summary>
        public event Action<int> TrackSwitched;

        public bool IsAtGoal => isAtGoal;
        public bool IsBeingPushed => isBeingPushed;
        public bool IsPlayerInRange => isPlayerInRange;
        public float CurrentPathProgress => currentPathProgress;
        public float TotalPathLength => totalPathLength;
        public int ActiveTrackIndex => activeTrackIndex;
        public int TrackCount => availableTracks != null ? availableTracks.Length : 0;

        private Rigidbody cartRigidbody;
        private PlayerInputActions inputActions;

        private int activeTrackIndex;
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

        private DamageNumber activePromptInstance;

        private static readonly int AnimatorSpeedHash = Animator.StringToHash(GameStrings.AnimatorParameters.Speed);
        private static readonly int AnimatorIsPushingHash = Animator.StringToHash(GameStrings.AnimatorParameters.IsPushing);

        /// <summary>Returns the waypoints of the currently active track.</summary>
        private WaypointSettings[] ActiveWaypoints => availableTracks[activeTrackIndex].waypoints;

        private void Awake()
        {
            cartRigidbody = GetComponent<Rigidbody>();
            cartRigidbody.isKinematic = true;
            cartRigidbody.useGravity = false;

            inputActions = new PlayerInputActions();

            activeTrackIndex = 0;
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
            DestroyPrompt();

            if (isBeingPushed)
                EndPush();
        }

        // ────────────────────────────────────────────────────────────────
        // Track Switching
        // ────────────────────────────────────────────────────────────────

        /// <summary>
        /// Switches to a specific track by index. Recomputes the path and projects
        /// the cart's current world position onto the new track.
        /// </summary>
        public void SwitchToTrack(int trackIndex)
        {
            if (availableTracks == null || availableTracks.Length == 0)
            {
                Debug.LogError($"[OreCartController] No tracks configured on '{gameObject.name}'.", this);
                return;
            }

            if (trackIndex < 0 || trackIndex >= availableTracks.Length)
            {
                Debug.LogError($"[OreCartController] Track index {trackIndex} is out of range (0..{availableTracks.Length - 1}).", this);
                return;
            }

            if (trackIndex == activeTrackIndex)
                return;

            activeTrackIndex = trackIndex;

            // Recompute path for the new track and project cart position
            Vector3 currentWorldPosition = transform.position;
            ComputePathData();
            currentPathProgress = ProjectPositionOntoPath(currentWorldPosition);
            currentSegmentIndex = GetSegmentIndexAtProgress(currentPathProgress);

            string trackName = availableTracks[activeTrackIndex].trackName;
            Debug.Log($"[OreCartController] Switched to track '{trackName}' (index {activeTrackIndex}).");

            onTrackSwitched?.Invoke(activeTrackIndex);
            TrackSwitched?.Invoke(activeTrackIndex);
        }

        /// <summary>
        /// Toggles to the next track in the list (wraps around).
        /// Returns the new active track index.
        /// </summary>
        public int ToggleTrack()
        {
            int nextIndex = (activeTrackIndex + 1) % availableTracks.Length;
            SwitchToTrack(nextIndex);
            return activeTrackIndex;
        }

        // ────────────────────────────────────────────────────────────────
        // Path Computation
        // ────────────────────────────────────────────────────────────────

        /// <summary>
        /// Generates baked path points for the currently active track.
        /// Segments are linear (Lerp) by default, but smooth (Spline) through any waypoint marked as 'isCurve'.
        /// </summary>
        private void ComputePathData()
        {
            if (availableTracks == null || availableTracks.Length == 0)
            {
                Debug.LogError($"[OreCartController] No tracks configured on '{gameObject.name}'.", this);
                enabled = false;
                return;
            }

            WaypointSettings[] waypoints = ActiveWaypoints;

            if (waypoints == null || waypoints.Length < 2)
            {
                Debug.LogError($"[OreCartController] Track '{availableTracks[activeTrackIndex].trackName}' needs at least 2 waypoints.", this);
                enabled = false;
                return;
            }

            int wpCount = waypoints.Length;
            int subdivisions = Mathf.Max(1, pathSubdivisions);

            var pointsList = new System.Collections.Generic.List<Vector3>();

            for (int i = 0; i < wpCount - 1; i++)
            {
                WaypointSettings current = waypoints[i];
                WaypointSettings next = waypoints[i + 1];

                // Subdivide curved segments for smooth spline interpolation
                if (current.isCurve || next.isCurve)
                {
                    for (int s = 0; s < subdivisions; s++)
                    {
                        float t = (float)s / subdivisions;
                        pointsList.Add(GetCatmullRomPosition(waypoints, i, t));
                    }
                }
                else
                {
                    pointsList.Add(current.transform.position);
                }
            }

            // Add final point
            pointsList.Add(waypoints[^1].transform.position);

            bakedPathPoints = pointsList.ToArray();
            int totalBakedSegments = bakedPathPoints.Length - 1;
            bakedSegmentLengths = new float[totalBakedSegments];
            totalPathLength = 0f;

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

        /// <summary>Computes a Catmull-Rom spline position for a given waypoint array and segment.</summary>
        private Vector3 GetCatmullRomPosition(WaypointSettings[] waypoints, int i, float t)
        {
            Vector3 p0 = waypoints[Mathf.Max(0, i - 1)].transform.position;
            Vector3 p1 = waypoints[i].transform.position;
            Vector3 p2 = waypoints[Mathf.Min(waypoints.Length - 1, i + 1)].transform.position;
            Vector3 p3 = waypoints[Mathf.Min(waypoints.Length - 1, i + 2)].transform.position;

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
                ShowPrompt(PromptPush);
            }

            // Player just left range: hide prompt and release push
            if (!playerNearby && isPlayerInRange)
            {
                if (isBeingPushed)
                    EndPush();

                DestroyPrompt();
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

            ShowPrompt(PromptRelease);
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
                ShowPrompt(PromptPush);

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

            float delta = pushMagnitude * pushSpeed * Time.fixedDeltaTime;
            float nextProgress = currentPathProgress + delta;

            // Controleer of we door een niet-passeerbare junction proberen te rijden
            foreach (var junction in junctions)
            {
                if (junction.segment == null) continue;

                // De junction is passeerbaar als de track stilstaat én op de vereiste hoek staat
                float tolerance = junction.angleTolerance > 0f ? junction.angleTolerance : 1f;
                bool isPassable = !junction.segment.IsMoving
                    && Mathf.Abs(Mathf.DeltaAngle(junction.segment.CurrentAngle, junction.requiredAngle)) <= tolerance;

                if (isPassable) continue;

                WaypointSettings[] waypoints = ActiveWaypoints;
                int forwardIndex = Mathf.Clamp(junction.forwardBlockWaypointIndex, 0, waypoints.Length - 1);
                int backwardIndex = Mathf.Clamp(junction.backwardBlockWaypointIndex, 0, waypoints.Length - 1);

                float forwardBlock = ProjectPositionOntoPath(waypoints[forwardIndex].transform.position);
                float backwardBlock = ProjectPositionOntoPath(waypoints[backwardIndex].transform.position);

                // Vooruit rijden: blokkeer aan het begin van de geblokkeerde zone
                if (delta > 0 && currentPathProgress <= forwardBlock && nextProgress > forwardBlock)
                    nextProgress = forwardBlock;

                // Achteruit rijden: blokkeer aan het einde van de geblokkeerde zone
                if (delta < 0 && currentPathProgress >= backwardBlock && nextProgress < backwardBlock)
                    nextProgress = backwardBlock;
            }

            currentPathProgress = Mathf.Clamp(nextProgress, 0f, totalPathLength);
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

        // ────────────────────────────────────────────────────────────────
        // Prompt (DamageNumbersPro InteractText)
        // ────────────────────────────────────────────────────────────────

        /// <summary>Shows a 3D interact prompt above the cart. Destroys any existing prompt first.</summary>
        private void ShowPrompt(string text)
        {
            DestroyPrompt();

            if (interactTextPrefab == null) return;

            Vector3 spawnPosition = transform.position + Vector3.up * promptHeightOffset;
            activePromptInstance = interactTextPrefab.Spawn(spawnPosition, text, transform);
        }

        /// <summary>Destroys the active interact prompt.</summary>
        private void DestroyPrompt()
        {
            if (activePromptInstance != null)
            {
                activePromptInstance.DestroyDNP();
                activePromptInstance = null;
            }
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (availableTracks == null || availableTracks.Length == 0)
                return;

            Color[] trackColors = { Color.cyan, Color.magenta, Color.yellow, Color.green };

            for (int t = 0; t < availableTracks.Length; t++)
            {
                TrackConfiguration track = availableTracks[t];
                if (track.waypoints == null || track.waypoints.Length < 2)
                    continue;

                Color trackColor = trackColors[t % trackColors.Length];
                bool isActiveTrack = t == activeTrackIndex;

                // Draw waypoint markers
                for (int i = 0; i < track.waypoints.Length; i++)
                {
                    Transform wp = track.waypoints[i].transform;
                    if (wp == null) continue;

                    Gizmos.color = track.waypoints[i].isCurve ? Color.yellow : trackColor;
                    if (i == 0) Gizmos.color = Color.green;
                    if (i == track.waypoints.Length - 1) Gizmos.color = Color.red;

                    float sphereSize = isActiveTrack ? 0.25f : 0.15f;
                    Gizmos.DrawWireSphere(wp.position, sphereSize);

                    string label = track.waypoints[i].isCurve
                        ? $"[{track.trackName}] CURVE {i}"
                        : $"[{track.trackName}] WP {i}";
                    UnityEditor.Handles.Label(wp.position + Vector3.up * 0.5f, label);
                }

                // Draw lines between waypoints
                Gizmos.color = isActiveTrack ? trackColor : new Color(trackColor.r, trackColor.g, trackColor.b, 0.3f);
                for (int i = 0; i < track.waypoints.Length - 1; i++)
                {
                    if (track.waypoints[i].transform != null && track.waypoints[i + 1].transform != null)
                    {
                        Gizmos.DrawLine(
                            track.waypoints[i].transform.position,
                            track.waypoints[i + 1].transform.position
                        );
                    }
                }
            }

            // Draw baked path for active track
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
