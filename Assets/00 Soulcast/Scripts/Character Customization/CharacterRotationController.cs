using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

namespace Soulcast.CharacterCustomization
{
    public class CharacterRotationController : MonoBehaviour
    {
        [Header("Rotation Settings")]
        [SerializeField] private Transform characterTransform;
        [SerializeField] private float rotationSpeed = 100f;
        [SerializeField] private bool invertRotation = false;

        [Header("Input Settings")]
        [SerializeField] private bool rotateOnlyWhenMousePressed = true;

        private bool isRotating = false;
        private Vector2 lastMousePosition;
        private Vector2 mouseDelta;

        private void Update()
        {
            if (characterTransform == null) return;

            HandleRotationInput();
        }

        private void HandleRotationInput()
        {
            bool isLeftMouseButtonPressed = Mouse.current.leftButton.isPressed;
            bool isPointerOverUI = IsPointerOverUIElement();

            if (rotateOnlyWhenMousePressed)
            {
                if (isLeftMouseButtonPressed && !isPointerOverUI)
                {
                    if (!isRotating)
                    {
                        isRotating = true;
                        lastMousePosition = Mouse.current.position.ReadValue();
                    }
                    
                    Vector2 currentMousePosition = Mouse.current.position.ReadValue();
                    mouseDelta = currentMousePosition - lastMousePosition;
                    lastMousePosition = currentMousePosition;

                    RotateCharacter(mouseDelta.x);
                }
                else
                {
                    isRotating = false;
                }
            }
            else
            {
                if (!isPointerOverUI)
                {
                    Vector2 currentMousePosition = Mouse.current.position.ReadValue();
                    mouseDelta = currentMousePosition - lastMousePosition;
                    lastMousePosition = currentMousePosition;

                    RotateCharacter(mouseDelta.x);
                }
            }
        }

        private void RotateCharacter(float horizontalInput)
        {
            float rotationAmount = horizontalInput * rotationSpeed * Time.deltaTime;
            
            if (invertRotation)
            {
                rotationAmount = -rotationAmount;
            }

            characterTransform.Rotate(Vector3.up, rotationAmount, Space.World);
        }

        private bool IsPointerOverUIElement()
        {
            if (EventSystem.current == null) return false;

            return EventSystem.current.IsPointerOverGameObject();
        }

        public void SetCharacterTransform(Transform newTransform)
        {
            characterTransform = newTransform;
        }

        public void SetRotationSpeed(float speed)
        {
            rotationSpeed = speed;
        }

        public void SetInvertRotation(bool invert)
        {
            invertRotation = invert;
        }
    }
}
