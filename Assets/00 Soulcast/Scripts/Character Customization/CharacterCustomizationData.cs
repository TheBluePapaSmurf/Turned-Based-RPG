using System;
using System.Collections.Generic;
using UnityEngine;

namespace Soulcast.CharacterCustomization
{
    [Serializable]
    public enum GenderType
    {
        Male,
        Female
    }

    [Serializable]
    public class CharacterAppearanceData
    {
        public GenderType gender = GenderType.Male;
        public int bodyIndex = 0;
        public int headIndex = 0;
        public int hairIndex = 0;
        public int eyeIndex = 0;
        public int mouthIndex = 0;
        public int eyebrowIndex = 0;

        public CharacterAppearanceData Clone()
        {
            return new CharacterAppearanceData
            {
                gender = this.gender,
                bodyIndex = this.bodyIndex,
                headIndex = this.headIndex,
                hairIndex = this.hairIndex,
                eyeIndex = this.eyeIndex,
                mouthIndex = this.mouthIndex,
                eyebrowIndex = this.eyebrowIndex
            };
        }
    }

    [CreateAssetMenu(fileName = "CharacterCustomizationData", menuName = "Soul Casters/Character Customization Data")]
    public class CharacterCustomizationData : ScriptableObject
    {
        [Header("Head Parts Prefabs")]
        public GameObject[] maleHeadPrefabs;
        public GameObject[] femaleHeadPrefabs;
        public GameObject[] hairPrefabs;
        public GameObject[] eyePrefabs;
        public GameObject[] mouthPrefabs;
        public GameObject[] eyebrowPrefabs;

        [Header("Body Skinned Mesh Names")]
        [Tooltip("Names of body GameObjects inside modular character prefab")]
        public string[] bodyMeshNames = new string[]
        {
            "Body01", "Body02", "Body03", "Body04", "Body05", "Body06",
            "Body07", "Body08", "Body09", "Body10", "Body11", "Body12",
            "Body13", "Body14", "Body15", "Body16", "Body17", "Body18",
            "Body19", "Body20", "Body21", "Body22", "Body23", "Body24"
        };

        public int GetBodyCount() => bodyMeshNames.Length;
        public int GetHeadCount(GenderType gender) => gender == GenderType.Male ? maleHeadPrefabs.Length : femaleHeadPrefabs.Length;
        public int GetHairCount() => hairPrefabs.Length;
        public int GetEyeCount() => eyePrefabs.Length;
        public int GetMouthCount() => mouthPrefabs.Length;
        public int GetEyebrowCount() => eyebrowPrefabs.Length;

        public GameObject GetHeadPrefab(GenderType gender, int index)
        {
            GameObject[] heads = gender == GenderType.Male ? maleHeadPrefabs : femaleHeadPrefabs;
            if (heads == null || heads.Length == 0) return null;
            return heads[Mathf.Clamp(index, 0, heads.Length - 1)];
        }

        public GameObject GetHairPrefab(int index)
        {
            if (hairPrefabs == null || hairPrefabs.Length == 0) return null;
            return hairPrefabs[Mathf.Clamp(index, 0, hairPrefabs.Length - 1)];
        }

        public GameObject GetEyePrefab(int index)
        {
            if (eyePrefabs == null || eyePrefabs.Length == 0) return null;
            return eyePrefabs[Mathf.Clamp(index, 0, eyePrefabs.Length - 1)];
        }

        public GameObject GetMouthPrefab(int index)
        {
            if (mouthPrefabs == null || mouthPrefabs.Length == 0) return null;
            return mouthPrefabs[Mathf.Clamp(index, 0, mouthPrefabs.Length - 1)];
        }

        public GameObject GetEyebrowPrefab(int index)
        {
            if (eyebrowPrefabs == null || eyebrowPrefabs.Length == 0) return null;
            return eyebrowPrefabs[Mathf.Clamp(index, 0, eyebrowPrefabs.Length - 1)];
        }
    }
}
