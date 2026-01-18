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

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int AttackHash = Animator.StringToHash("Attack");

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            animator = GetComponent<Animator>();
            mainCamera = UnityEngine.Camera.main;

            playerInputActions = new PlayerInputActions();
            playerInputActions.Player.Attack.performed += OnAttackPerformed;
        }

        private void Update()
        {
            ApplyMovement();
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

        public void OnMove(InputAction.CallbackContext context)
        {
            movementInput = context.ReadValue<Vector2>();
        }

        public void OnRun(InputAction.CallbackContext context)
        {
            isRunning = context.ReadValueAsButton();
        }

        public void StopMovement()
        {
            movementInput = Vector2.zero;
            verticalVelocity = Vector3.zero;
            currentAnimationSpeed = 0f;
            animationSpeedVelocity = 0f;
            isRunning = false;

            if (animator != null)
            {
                animator.SetFloat(SpeedHash, 0f);
            }
        }

        private void OnAttackPerformed(InputAction.CallbackContext context)
        {
            animator.SetTrigger(AttackHash);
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
        }
    }
}
