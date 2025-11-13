using System.Collections;
using TMPro;
using UnityEngine;

namespace Soulcast.DialogueSystem
{
    public class TypewriterEffect : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI textComponent;
        [SerializeField] private float charactersPerSecond = 30f;
        [SerializeField] private bool skipOnAnyKey = true;

        private Coroutine typewriterCoroutine;
        private string currentFullText;
        private bool isTyping;

        public bool IsTyping => isTyping;

        private void Awake()
        {
            if (textComponent == null)
            {
                textComponent = GetComponent<TextMeshProUGUI>();
            }
        }

        public void TypeText(string text)
        {
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
            }

            currentFullText = text;
            typewriterCoroutine = StartCoroutine(TypeTextCoroutine(text));
        }

        public void SkipToEnd()
        {
            if (isTyping && typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
                textComponent.text = currentFullText;
                isTyping = false;
            }
        }

        public void SetText(string text)
        {
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
            }

            currentFullText = text;
            textComponent.text = text;
            isTyping = false;
        }

        private IEnumerator TypeTextCoroutine(string text)
        {
            isTyping = true;
            textComponent.text = "";

            float delay = 1f / charactersPerSecond;
            int characterIndex = 0;

            while (characterIndex < text.Length)
            {
                if (skipOnAnyKey && Input.anyKeyDown)
                {
                    SkipToEnd();
                    yield break;
                }

                textComponent.text = text.Substring(0, characterIndex + 1);
                characterIndex++;

                yield return new WaitForSeconds(delay);
            }

            isTyping = false;
        }

        public void SetTypingSpeed(float charactersPerSecond)
        {
            this.charactersPerSecond = Mathf.Max(1f, charactersPerSecond);
        }
    }
}
