using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.Tutorial
{
    /// <summary>
    /// ScriptableObject that holds a single guided tutorial with its ordered list of steps.
    /// Create instances via Assets > Create > Soulcast > Tutorial > Guided Tutorial.
    /// </summary>
    [CreateAssetMenu(fileName = "NewGuidedTutorial", menuName = "Soulcast/Tutorial/Guided Tutorial")]
    public class GuidedTutorialData : ScriptableObject
    {
        [Tooltip("Unique identifier used for save/load. Must be unique across all tutorials.")]
        public string tutorialId;

        [Tooltip("Ordered list of popup steps shown in sequence.")]
        public List<GuidedTutorialStep> steps = new List<GuidedTutorialStep>();
    }
}
