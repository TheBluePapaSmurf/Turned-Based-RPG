using System;

namespace Soulcast.SaveSystem
{
    /// <summary>
    /// Persistent data for the player character: appearance, combat style, and runtime monster data.
    /// </summary>
    [Serializable]
    public class PlayerCharacterSaveData
    {
        public PlayerCharacterData characterData = new PlayerCharacterData();
        public SerializablePlayerMonsterData playerMonsterData;
    }
}
