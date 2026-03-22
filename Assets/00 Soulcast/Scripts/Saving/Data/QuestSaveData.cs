using System;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Wrapper for Pixel Crushers SaveSystem data.
    /// Stores the serialized SavedGameData string from all Pixel Crushers Saver components
    /// (Quest Machine, Dialogue System, etc.).
    /// </summary>
    [Serializable]
    public class QuestSaveData
    {
        /// <summary>
        /// The serialized Pixel Crushers SavedGameData containing all quest states,
        /// dialogue states, and other Pixel Crushers saver data.
        /// </summary>
        public string pixelCrushersSaveData = string.Empty;
    }
}
