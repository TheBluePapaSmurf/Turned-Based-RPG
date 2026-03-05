using TMPro;
using UnityEngine;

namespace Soulcast.Puzzles
{
    /// <summary>
    /// Manages the interaction prompt panel shown near the ore cart.
    /// Attach to the root of the prompt UI panel. Controlled by OreCartController.
    /// </summary>
    public class OreCartInteractionPrompt : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI promptText;

        private void Awake()
        {
            gameObject.SetActive(false);
        }

        /// <summary>Shows the prompt with the given text.</summary>
        public void Show(string text)
        {
            if (promptText != null)
                promptText.text = text;

            gameObject.SetActive(true);
        }

        /// <summary>Hides the prompt.</summary>
        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
