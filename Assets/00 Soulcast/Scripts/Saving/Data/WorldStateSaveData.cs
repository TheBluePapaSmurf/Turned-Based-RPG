using System;
using System.Collections.Generic;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Holds transient world state data such as defeated enemies within the current scene session.
    /// Defeated enemies respawn when the player re-enters a scene.
    /// </summary>
    [Serializable]
    public class WorldStateSaveData
    {
        /// <summary>
        /// Scene name associated with the defeated enemy list.
        /// Used to clear the list when a different scene is entered (respawn behavior).
        /// </summary>
        public string trackedSceneName = string.Empty;

        /// <summary>
        /// Unique IDs of enemies defeated during the current scene visit.
        /// Cleared on scene re-entry to allow respawning.
        /// </summary>
        public List<string> defeatedEnemyIds = new List<string>();

        /// <summary>
        /// Unique IDs of permanently defeated enemies (bosses, story enemies).
        /// These never respawn, even when re-entering the scene.
        /// </summary>
        public List<string> permanentlyDefeatedEnemyIds = new List<string>();

        /// <summary>
        /// Unique IDs of world objects that have been interacted with (chests, triggers, etc.).
        /// These are permanent across scenes.
        /// </summary>
        public List<string> interactedObjectIds = new List<string>();
    }
}
