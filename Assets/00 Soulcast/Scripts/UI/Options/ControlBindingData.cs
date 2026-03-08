using UnityEngine;

namespace Soulcast.UI.Options
{
    /// <summary>
    /// Represents a single control binding entry shown in the Controls overview.
    /// </summary>
    [System.Serializable]
    public class ControlBindingData
    {
        [Tooltip("Display name of the action, e.g. 'Move'")]
        public string actionDisplayName;

        [Tooltip("Human-readable key or button label, e.g. 'WASD' or 'Left Shift'")]
        public string keyLabel;
    }
}
