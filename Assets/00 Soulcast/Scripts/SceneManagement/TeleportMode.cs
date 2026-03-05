namespace Soulcast.SceneManagement
{
    /// <summary>
    /// Defines the type of teleportation a Teleporter performs.
    /// </summary>
    public enum TeleportMode
    {
        /// <summary>Teleports the player to a different SpawnPoint within the current scene.</summary>
        SameScene = 0,

        /// <summary>Loads a different scene and spawns the player at the target SpawnPoint.</summary>
        CrossScene = 1
    }
}
