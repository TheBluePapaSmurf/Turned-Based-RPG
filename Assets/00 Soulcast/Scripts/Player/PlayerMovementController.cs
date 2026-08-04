using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.Player
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(Animator))]
    public class PlayerMovementController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 3f;
        [SerializeField] private float runSpeed = 6f;
        [SerializeField] private float rotationSpeed = 10f;

        [Header("Gravity Settings")]
        [SerializeField] private float gravityMultiplier = 2f;

        [Header("Jump Settings")]
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private float coyoteTime = 0.2f;
        [SerializeField] private float jumpBufferTime = 0.2f;

        [Header("Animation Settings")]
        [SerializeField] private float animationSpeedSmoothTime = 0.1f;

        private CharacterController characterController;
        private Animator animator;
        private Vector2 movementInput;
        private Vector3 verticalVelocity;
        private UnityEngine.Camera mainCamera;
        private PlayerInputActions playerInputActions;

        private float currentAnimationSpeed;
        private float animationSpeedVelocity;
        private bool isRunning;
        private bool isJumping;
        private bool jumpRequested;
        private float lastGroundedTime;
        private float lastJumpRequestTime;

        private static readonly int SpeedHash = Animator.StringToHash(GameStrings.AnimatorParameters.Speed);
        private static readonly int AttackHash = Animator.StringToHash(GameStrings.AnimatorParameters.Attack);
        private static readonly int JumpHash = Animator.StringToHash(GameStrings.AnimatorParameters.Jump);
        private static readonly int IsGroundedHash = Animator.StringToHash(GameStrings.AnimatorParameters.IsGrounded);
        private static readonly int VerticalVelocityHash = Animator.StringToHash(GameStrings.AnimatorParameters.VerticalVelocity);

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            animator = GetComponent<Animator>();
            mainCamera = UnityEngine.Camera.main;

            playerInputActions = new PlayerInputActions();
            playerInputActions.Player.Attack.performed += OnAttackPerformed;
            playerInputActions.Player.Jump.performed += OnJumpPerformed;
        }

        private void Update()
        {
            UpdateGroundedTimer();
            ApplyMovement();
            HandleJump();
            ApplyGravity();
            UpdateAnimations();
        }

        private void OnEnable()
        {
            playerInputActions.Player.Enable();
        }

        private void OnDisable()
        {
            playerInputActions.Player.Disable();
        }

        private void OnDestroy()
        {
            playerInputActions.Player.Attack.performed -= OnAttackPerformed;
            playerInputActions.Player.Jump.performed -= OnJumpPerformed;
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            movementInput = context.ReadValue<Vector2>();
        }

        public void OnRun(InputAction.CallbackContext context)
        {
            isRunning = context.ReadValueAsButton();
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                jumpRequested = true;
                lastJumpRequestTime = Time.time;
            }
        }

        public void StopMovement()
        {
            movementInput = Vector2.zero;
            verticalVelocity = Vector3.zero;
            currentAnimationSpeed = 0f;
            animationSpeedVelocity = 0f;
            isRunning = false;
            isJumping = false;
            jumpRequested = false;

            if (animator != null)
            {
                animator.SetFloat(SpeedHash, 0f);
            }
        }

        /// <summary>Disables the Player action map and clears all movement state. Used during dialogue and cutscenes.</summary>
        public void FreezeMovementInput()
        {
            playerInputActions.Player.Disable();
            StopMovement();
        }

        /// <summary>Re-enables the Player action map after dialogue or cutscenes.</summary>
        public void UnfreezeMovementInput()
        {
            playerInputActions.Player.Enable();
        }

        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            animator.SetTrigger(AttackHash);
        }

        private void OnJumpPerformed(InputAction.CallbackContext context)
        {
            jumpRequested = true;
            lastJumpRequestTime = Time.time;
        }

        private void UpdateGroundedTimer()
        {
            if (characterController.isGrounded)
            {
                lastGroundedTime = Time.time;
            }
        }

        private void HandleJump()
        {
            bool canJump = Time.time - lastGroundedTime <= coyoteTime;
            bool hasJumpRequest = jumpRequested && Time.time - lastJumpRequestTime <= jumpBufferTime;

            if (canJump && hasJumpRequest && !isJumping)
            {
                PerformJump();
            }

            if (characterController.isGrounded && isJumping)
            {
                isJumping = false;
            }
        }

        private void PerformJump()
        {
            float jumpVelocity = Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(Physics.gravity.y) * gravityMultiplier);
            verticalVelocity.y = jumpVelocity;
            isJumping = true;
            jumpRequested = false;

            animator.SetTrigger(JumpHash);
        }

        private void ApplyMovement()
        {
            if (movementInput.sqrMagnitude < 0.01f)
                return;

            Vector3 cameraForward = mainCamera.transform.forward;
            Vector3 cameraRight = mainCamera.transform.right;

            cameraForward.y = 0f;
            cameraRight.y = 0f;

            cameraForward.Normalize();
            cameraRight.Normalize();

            Vector3 movementDirection = cameraForward * movementInput.y + cameraRight * movementInput.x;
            movementDirection.Normalize();

            float currentSpeed = isRunning ? runSpeed : walkSpeed;
            Vector3 movement = movementDirection * currentSpeed * Time.deltaTime;
            characterController.Move(movement);

            RotatePlayerTowardsMovementDirection(movementDirection);
        }

        private void RotatePlayerTowardsMovementDirection(Vector3 direction)
        {
            if (direction.sqrMagnitude < 0.01f)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        private void ApplyGravity()
        {
            if (characterController.isGrounded && verticalVelocity.y < 0)
            {
                verticalVelocity.y = -2f;
            }
            else
            {
                verticalVelocity.y += Physics.gravity.y * gravityMultiplier * Time.deltaTime;
            }

            characterController.Move(verticalVelocity * Time.deltaTime);
        }

        private void UpdateAnimations()
        {
            float targetSpeed = 0f;

            if (movementInput.sqrMagnitude > 0.01f)
            {
                targetSpeed = isRunning ? runSpeed : walkSpeed;
            }

            currentAnimationSpeed = Mathf.SmoothDamp(
                currentAnimationSpeed,
                targetSpeed,
                ref animationSpeedVelocity,
                animationSpeedSmoothTime
            );

            animator.SetFloat(SpeedHash, currentAnimationSpeed);
            animator.SetBool(IsGroundedHash, characterController.isGrounded);
            animator.SetFloat(VerticalVelocityHash, verticalVelocity.y);
        }
    }
}
