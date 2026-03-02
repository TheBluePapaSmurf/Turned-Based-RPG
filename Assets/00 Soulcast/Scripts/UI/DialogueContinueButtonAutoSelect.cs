using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Soulcast.UI
{
    /// <summary>
    /// Selecteert de Continue Button automatisch in het EventSystem wanneer hij actief wordt.
    /// Dit zorgt ervoor dat de Submit action (Space / Enter) de button triggert.
    /// Attach dit op het Continue Button GameObject binnen het Subtitle Panel.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class DialogueContinueButtonAutoSelect : MonoBehaviour
    {
        /// <summary>
        /// Selecteert de button zodat Submit de button kan triggeren.
        /// </summary>
        private void OnEnable()
        {
            if (EventSystem.current == null)
                return;

            EventSystem.current.SetSelectedGameObject(gameObject);
        }

        /// <summary>
        /// Verwijdert de selectie wanneer de button verdwijnt.
        /// </summary>
        private void OnDisable()
        {
            if (EventSystem.current == null)
                return;

            if (EventSystem.current.currentSelectedGameObject == gameObject)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}
