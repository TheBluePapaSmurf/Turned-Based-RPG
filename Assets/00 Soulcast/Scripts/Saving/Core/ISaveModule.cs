namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Interface for modular save systems. Each module handles a specific domain of game data.
    /// </summary>
    public interface ISaveModule
    {
        /// <summary>
        /// Unique key used to identify this module's data in the save file.
        /// </summary>
        string SaveKey { get; }

        /// <summary>
        /// Serializes the module's current state and writes it to the save file.
        /// </summary>
        void SaveToFile(string fileName);

        /// <summary>
        /// Reads saved data from file and restores it to the runtime systems.
        /// </summary>
        void LoadFromFile(string fileName);

        /// <summary>
        /// Resets all managed data to default values for a new game.
        /// </summary>
        void ResetToDefault();
    }
}
