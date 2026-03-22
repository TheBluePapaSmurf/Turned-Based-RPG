using System;
using UnityEngine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// A single step in a guided tutorial sequence.
    /// </summary>
    [Serializable]
    public class GuidedTutorialStep
    {
        [Tooltip("Title displayed at the top of the popup (e.g. 'Skills', 'Turn Order').")]
        public string title;

        [Tooltip("Description text shown in the popup body.")]
        [TextArea(3, 8)]
        public string description;
    }
}
