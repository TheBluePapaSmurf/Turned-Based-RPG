using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

namespace Soulcast.Combat.QTE
{
    public enum SwipeDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    public class SwipingQTEController : BaseQTEController
    {
        [Header("UI References")]
        public TextMeshProUGUI instructionText;
        public Image currentArrowImage;
        public TextMeshProUGUI sequenceText;
        public Slider progressBar;

        [Header("Arrow Sprites")]
        [SerializeField] private Sprite arrowUp;
        [SerializeField] private Sprite arrowDown;
        [SerializeField] private Sprite arrowLeft;
        [SerializeField] private Sprite arrowRight;

        [Header("Settings")]
        [SerializeField] private float swipeThreshold = 50f;
        [SerializeField] private int baseSwipesRequired = 3;

        private SwipeDirection[] requiredSwipes;
        private int currentSwipeIndex;
        private Vector2 swipeStartPos;
        private bool isSwiping;
        private InputAction touchPositionAction;
        private InputAction touchPressAction;

        protected override void OnQTEStart()
        {
            Debug.Log($"[SwipingQTE] OnQTEStart called - GameObject: {gameObject.name}, Active: {gameObject.activeInHierarchy}");
            
            int swipeCount = baseSwipesRequired + difficulty - 1;
            requiredSwipes = GenerateSwipeSequence(swipeCount);
            currentSwipeIndex = 0;

            Debug.Log($"[SwipingQTE] Generated {swipeCount} swipes");
            SetupInput();
            Debug.Log($"[SwipingQTE] Input setup complete");
            UpdateUI();
            Debug.Log($"[SwipingQTE] UI updated - InstructionText: {(instructionText != null ? instructionText.text : "NULL")}, Arrow: {(currentArrowImage != null ? currentArrowImage.sprite?.name : "NULL")}");
        }

        private void SetupInput()
        {
            touchPositionAction = new InputAction(binding: "<Mouse>/position");
            touchPositionAction.Enable();

            touchPressAction = new InputAction(binding: "<Mouse>/leftButton");
            touchPressAction.Enable();
            touchPressAction.started += OnSwipeStart;
            touchPressAction.canceled += OnSwipeEnd;
        }

        private SwipeDirection[] GenerateSwipeSequence(int count)
        {
            SwipeDirection[] sequence = new SwipeDirection[count];
            for (int i = 0; i < count; i++)
            {
                sequence[i] = (SwipeDirection)Random.Range(0, 4);
            }
            return sequence;
        }

        private void OnSwipeStart(InputAction.CallbackContext context)
        {
            if (!isActive) return;
            
            isSwiping = true;
            swipeStartPos = touchPositionAction.ReadValue<Vector2>();
        }

        private void OnSwipeEnd(InputAction.CallbackContext context)
        {
            if (!isActive || !isSwiping) return;

            isSwiping = false;
            Vector2 swipeEndPos = touchPositionAction.ReadValue<Vector2>();
            Vector2 swipeDelta = swipeEndPos - swipeStartPos;

            if (swipeDelta.magnitude >= swipeThreshold)
            {
                SwipeDirection detectedDirection = GetSwipeDirection(swipeDelta);
                CheckSwipe(detectedDirection);
            }
        }

        private SwipeDirection GetSwipeDirection(Vector2 delta)
        {
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                return delta.x > 0 ? SwipeDirection.Right : SwipeDirection.Left;
            }
            else
            {
                return delta.y > 0 ? SwipeDirection.Up : SwipeDirection.Down;
            }
        }

        private void CheckSwipe(SwipeDirection swipedDirection)
        {
            if (swipedDirection == requiredSwipes[currentSwipeIndex])
            {
                currentSwipeIndex++;

                if (currentSwipeIndex >= requiredSwipes.Length)
                {
                    float performanceScore = CalculatePerformance();
                    OnSuccess(performanceScore);
                }
                else
                {
                    UpdateUI();
                }
            }
            else
            {
                OnFail();
            }
        }

        private void Update()
        {
            if (!isActive) return;

            if (progressBar != null)
            {
                progressBar.value = 1f - GetTimeProgress();
            }
        }

        private void UpdateUI()
        {
            if (currentSwipeIndex >= requiredSwipes.Length) return;

            SwipeDirection nextDirection = requiredSwipes[currentSwipeIndex];

            if (instructionText != null)
            {
                instructionText.text = $"Swipe {nextDirection}! ({currentSwipeIndex + 1}/{requiredSwipes.Length})";
            }

            if (sequenceText != null)
            {
                sequenceText.text = $"{currentSwipeIndex} / {requiredSwipes.Length}";
            }

            if (currentArrowImage != null)
            {
                Sprite arrowSprite = nextDirection switch
                {
                    SwipeDirection.Up => arrowUp,
                    SwipeDirection.Down => arrowDown,
                    SwipeDirection.Left => arrowLeft,
                    SwipeDirection.Right => arrowRight,
                    _ => null
                };

                if (arrowSprite != null)
                {
                    currentArrowImage.sprite = arrowSprite;
                    currentArrowImage.enabled = true;
                }
                else
                {
                    Debug.LogWarning($"[SwipingQTE] Arrow sprite for {nextDirection} is not assigned!");
                    currentArrowImage.enabled = false;
                }
            }
        }

        private float CalculatePerformance()
        {
            float timeUsed = GetElapsedTime();
            float timeScore = 1f - (timeUsed / timeLimit);
            return Mathf.Clamp01(timeScore);
        }

        public override float GetCurrentScore()
        {
            if (requiredSwipes == null || requiredSwipes.Length == 0) return 0f;
            return Mathf.Clamp01((float)currentSwipeIndex / requiredSwipes.Length);
        }

        protected override void OnQTEEnd()
        {
            StartCoroutine(CleanupInputActions());
        }

        private System.Collections.IEnumerator CleanupInputActions()
        {
            yield return null;

            if (touchPressAction != null)
            {
                touchPressAction.started -= OnSwipeStart;
                touchPressAction.canceled -= OnSwipeEnd;
                touchPressAction.Disable();
                touchPressAction.Dispose();
                touchPressAction = null;
            }

            if (touchPositionAction != null)
            {
                touchPositionAction.Disable();
                touchPositionAction.Dispose();
                touchPositionAction = null;
            }
        }

        private void OnDestroy()
        {
            if (touchPressAction != null)
            {
                touchPressAction.started -= OnSwipeStart;
                touchPressAction.canceled -= OnSwipeEnd;
                touchPressAction.Disable();
                touchPressAction.Dispose();
            }

            if (touchPositionAction != null)
            {
                touchPositionAction.Disable();
                touchPositionAction.Dispose();
            }
        }
    }
}
