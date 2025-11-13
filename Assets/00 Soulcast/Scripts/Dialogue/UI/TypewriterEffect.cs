using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Soulcast.DialogueSystem
{
    public class TypewriterEffect : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI textComponent;
        [SerializeField] private float charactersPerSecond = 30f;
        [SerializeField] private bool skipOnAnyKey = true;
        [SerializeField] private float skipInputDelay = 0.2f;
        [SerializeField] private float nodeStartInputDelay = 0.2f;
        [SerializeField] private bool useNewInputSystem = true;

        [Header("Debug")]
        [SerializeField] private bool showDebugInfo = false;

        private Coroutine typewriterCoroutine;
        private string currentFullText;
        private bool isTyping;
        private float typeStartTime;
        private float nodeStartTime;

        public bool IsTyping => isTyping;

        private void Awake()
        {
            if (textComponent == null)
            {
                textComponent = GetComponent<TextMeshProUGUI>();
            }

            if (showDebugInfo)
            {
                Debug.Log($"[TypewriterEffect] Initialized on {gameObject.name}");
                Debug.Log($"[TypewriterEffect] TextComponent: {(textComponent != null ? textComponent.name : "NULL")}");
            }
        }

        public void TypeText(string text)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[TypewriterEffect] TypeText called with: \"{text}\"");
                Debug.Log($"[TypewriterEffect] Text length: {text?.Length ?? 0}");
            }

            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
            }

            currentFullText = text;
            typeStartTime = Time.time;
            nodeStartTime = Time.time;
            typewriterCoroutine = StartCoroutine(TypeTextCoroutine(text));
        }

        public void SkipToEnd()
        {
            if (isTyping && typewriterCoroutine != null)
            {
                if (showDebugInfo)
                {
                    Debug.Log($"[TypewriterEffect] Skipping to end");
                }
                StopCoroutine(typewriterCoroutine);
                textComponent.text = currentFullText;
                isTyping = false;
            }
        }

        public void SetText(string text)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[TypewriterEffect] SetText called with: \"{text}\"");
            }

            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
            }

            currentFullText = text;
            textComponent.text = text;
            isTyping = false;
            nodeStartTime = Time.time;
        }

        private IEnumerator TypeTextCoroutine(string text)
        {
            if (showDebugInfo)
            {
                Debug.Log($"[TypewriterEffect] Starting typewriter coroutine");
            }

            isTyping = true;
            textComponent.text = "";

            if (string.IsNullOrEmpty(text))
            {
                Debug.LogWarning($"[TypewriterEffect] Text is null or empty!");
                isTyping = false;
                yield break;
            }

            float delay = 1f / charactersPerSecond;
            int characterIndex = 0;

            while (characterIndex < text.Length)
            {
                if (skipOnAnyKey && CanSkip() && CanAcceptInput() && CheckAnyKeyPressed())
                {
                    if (showDebugInfo)
                    {
                        Debug.Log($"[TypewriterEffect] Key pressed, skipping to end");
                    }
                    SkipToEnd();
                    yield break;
                }

                textComponent.text = text.Substring(0, characterIndex + 1);
                characterIndex++;

                yield return new WaitForSeconds(delay);
            }

            if (showDebugInfo)
            {
                Debug.Log($"[TypewriterEffect] Finished typing text");
            }

            isTyping = false;
        }

        private bool CanSkip()
        {
            return Time.time >= typeStartTime + skipInputDelay;
        }

        private bool CanAcceptInput()
        {
            return Time.time >= nodeStartTime + nodeStartInputDelay;
        }

        private bool CheckAnyKeyPressed()
        {
            if (useNewInputSystem)
            {
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
                {
                    return true;
                }

                if (Keyboard.current != null)
                {
                    if (Keyboard.current.spaceKey.wasPressedThisFrame ||
                        Keyboard.current.enterKey.wasPressedThisFrame ||
                        Keyboard.current.escapeKey.wasPressedThisFrame)
                    {
                        return true;
                    }
                }

                if (Gamepad.current != null && Gamepad.current.aButton.wasPressedThisFrame)
                {
                    return true;
                }

                return false;
            }
            else
            {
                return Input.anyKeyDown;
            }
        }

        public void SetTypingSpeed(float charactersPerSecond)
        {
            this.charactersPerSecond = Mathf.Max(1f, charactersPerSecond);

            if (showDebugInfo)
            {
                Debug.Log($"[TypewriterEffect] Typing speed set to: {this.charactersPerSecond}");
            }
        }
    }
}
