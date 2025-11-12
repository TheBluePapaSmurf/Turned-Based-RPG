namespace Soulcast.SaveSystem
{
    public interface ISaveable
    {
        void SaveState(SaveData saveData);

        void LoadState(SaveData saveData);
    }
}
