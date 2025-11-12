using System;
using Soulcast.CharacterCustomization;

namespace Soulcast.SaveSystem
{
    [Serializable]
    public class PlayerCharacterData
    {
        public string playerName;
        public int gender;
        public int bodyIndex;
        public int headIndex;
        public int hairIndex;
        public int eyeIndex;
        public int mouthIndex;
        public int eyebrowIndex;

        public PlayerCharacterData()
        {
            playerName = "";
            gender = 0;
            bodyIndex = 0;
            headIndex = 0;
            hairIndex = 0;
            eyeIndex = 0;
            mouthIndex = 0;
            eyebrowIndex = 0;
        }

        public PlayerCharacterData(string name, CharacterAppearanceData appearance)
        {
            playerName = name;
            gender = (int)appearance.gender;
            bodyIndex = appearance.bodyIndex;
            headIndex = appearance.headIndex;
            hairIndex = appearance.hairIndex;
            eyeIndex = appearance.eyeIndex;
            mouthIndex = appearance.mouthIndex;
            eyebrowIndex = appearance.eyebrowIndex;
        }

        public CharacterAppearanceData ToCharacterAppearanceData()
        {
            return new CharacterAppearanceData
            {
                gender = (GenderType)gender,
                bodyIndex = bodyIndex,
                headIndex = headIndex,
                hairIndex = hairIndex,
                eyeIndex = eyeIndex,
                mouthIndex = mouthIndex,
                eyebrowIndex = eyebrowIndex
            };
        }
    }
}
