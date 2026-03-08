using TMPro;
using UnityEngine;

namespace Soulcast.UI.Options
{
    /// <summary>
    /// A single row in the Controls list showing a key label and an action name.
    /// Attach to the ControlBindingRow prefab.
    /// </summary>
    public class ControlBindingRow : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI keyLabelText;
        [SerializeField] private TextMeshProUGUI actionNameText;

        /// <summary>Populates this row with the given binding data.</summary>
        public void Populate(ControlBindingData bindingData)
        {
            if (keyLabelText != null)
                keyLabelText.text = bindingData.keyLabel;

            if (actionNameText != null)
                actionNameText.text = bindingData.actionDisplayName;
        }
    }
}
