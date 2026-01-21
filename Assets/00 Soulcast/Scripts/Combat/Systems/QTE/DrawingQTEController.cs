using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections.Generic;

namespace Soulcast.Combat.QTE
{
    public enum DrawingShape
    {
        Circle,
        Triangle,
        Square,
        Star
    }

    public class DrawingQTEController : BaseQTEController
    {
        [Header("UI References")]
        public TextMeshProUGUI instructionText;
        public Image shapeTemplateImage;
        public TextMeshProUGUI feedbackText;
        public LineRenderer drawingLineRenderer;
        public Slider progressBar;

        [Header("Shape Templates")]
        [SerializeField] private Sprite circleSprite;
        [SerializeField] private Sprite triangleSprite;
        [SerializeField] private Sprite squareSprite;
        [SerializeField] private Sprite starSprite;

        [Header("Settings")]
        [SerializeField] private float accuracyThreshold = 0.75f;
        [SerializeField] private int minPointsRequired = 20;

        private DrawingShape requiredShape;
        private List<Vector2> drawnPoints = new List<Vector2>();
        private bool isDrawing;
        private InputAction touchPositionAction;
        private InputAction touchPressAction;
        private UnityEngine.Camera mainCamera;

        protected override void OnQTEStart()
        {
            mainCamera = UnityEngine.Camera.main;
            requiredShape = (DrawingShape)Random.Range(0, 4);

            SetupInput();
            SetupDrawingLine();
            UpdateUI();
        }

        private void SetupInput()
        {
            touchPositionAction = new InputAction(binding: "<Mouse>/position");
            touchPositionAction.Enable();

            touchPressAction = new InputAction(binding: "<Mouse>/leftButton");
            touchPressAction.Enable();
            touchPressAction.started += OnDrawStart;
            touchPressAction.canceled += OnDrawEnd;
        }

        private void SetupDrawingLine()
        {
            if (drawingLineRenderer != null)
            {
                drawingLineRenderer.positionCount = 0;
                drawingLineRenderer.startWidth = 0.05f;
                drawingLineRenderer.endWidth = 0.05f;
            }
        }

        private void OnDrawStart(InputAction.CallbackContext context)
        {
            if (!isActive) return;

            isDrawing = true;
            drawnPoints.Clear();

            if (drawingLineRenderer != null)
            {
                drawingLineRenderer.positionCount = 0;
            }
        }

        private void OnDrawEnd(InputAction.CallbackContext context)
        {
            if (!isActive || !isDrawing) return;

            isDrawing = false;
            EvaluateDrawing();
        }

        private void Update()
        {
            if (!isActive) return;

            if (isDrawing)
            {
                Vector2 screenPos = touchPositionAction.ReadValue<Vector2>();
                Vector2 worldPos = mainCamera.ScreenToWorldPoint(screenPos);
                
                drawnPoints.Add(worldPos);

                if (drawingLineRenderer != null)
                {
                    drawingLineRenderer.positionCount = drawnPoints.Count;
                    drawingLineRenderer.SetPosition(drawnPoints.Count - 1, worldPos);
                }
            }

            if (feedbackText != null && drawnPoints.Count > 0)
            {
                int currentPoints = drawnPoints.Count;
                feedbackText.text = $"Points: {currentPoints}";
            }

            if (progressBar != null)
            {
                progressBar.value = 1f - GetTimeProgress();
            }
        }

        private void EvaluateDrawing()
        {
            if (drawnPoints.Count < minPointsRequired)
            {
                OnFail();
                return;
            }

            float accuracy = CalculateShapeAccuracy();

            if (accuracy >= accuracyThreshold)
            {
                float performanceScore = accuracy;
                OnSuccess(performanceScore);
            }
            else
            {
                OnFail();
            }
        }

        private float CalculateShapeAccuracy()
        {
            switch (requiredShape)
            {
                case DrawingShape.Circle:
                    return CalculateCircleAccuracy();
                case DrawingShape.Triangle:
                    return CalculatePolygonAccuracy(3);
                case DrawingShape.Square:
                    return CalculatePolygonAccuracy(4);
                case DrawingShape.Star:
                    return CalculateStarAccuracy();
                default:
                    return 0f;
            }
        }

        private float CalculateCircleAccuracy()
        {
            if (drawnPoints.Count < 3) return 0f;

            Vector2 center = Vector2.zero;
            foreach (var point in drawnPoints)
            {
                center += point;
            }
            center /= drawnPoints.Count;

            float avgRadius = 0f;
            foreach (var point in drawnPoints)
            {
                avgRadius += Vector2.Distance(point, center);
            }
            avgRadius /= drawnPoints.Count;

            float variance = 0f;
            foreach (var point in drawnPoints)
            {
                float distance = Vector2.Distance(point, center);
                variance += Mathf.Pow(distance - avgRadius, 2);
            }
            variance /= drawnPoints.Count;

            float consistency = 1f - Mathf.Clamp01(variance / (avgRadius * avgRadius));
            return consistency;
        }

        private float CalculatePolygonAccuracy(int sides)
        {
            return CalculateCircleAccuracy() * 0.9f;
        }

        private float CalculateStarAccuracy()
        {
            return CalculateCircleAccuracy() * 0.85f;
        }

        private void UpdateUI()
        {
            if (instructionText != null)
            {
                instructionText.text = $"Draw a {requiredShape}!";
            }

            if (shapeTemplateImage != null)
            {
                shapeTemplateImage.sprite = requiredShape switch
                {
                    DrawingShape.Circle => circleSprite,
                    DrawingShape.Triangle => triangleSprite,
                    DrawingShape.Square => squareSprite,
                    DrawingShape.Star => starSprite,
                    _ => null
                };
            }
        }

        public override float GetCurrentScore()
        {
            return CalculateShapeAccuracy();
        }

        protected override void OnQTEEnd()
        {
            if (touchPressAction != null)
            {
                touchPressAction.started -= OnDrawStart;
                touchPressAction.canceled -= OnDrawEnd;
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
                touchPressAction.started -= OnDrawStart;
                touchPressAction.canceled -= OnDrawEnd;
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
