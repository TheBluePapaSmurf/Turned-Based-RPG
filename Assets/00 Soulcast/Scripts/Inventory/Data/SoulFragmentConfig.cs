using UnityEngine;

namespace Soulcast.Inventory
{
    [CreateAssetMenu(fileName = "SoulFragmentConfig", menuName = "Soul Casters/Config/Soul Fragment Config")]
    public class SoulFragmentConfig : ScriptableObject
    {
        [Header("Duplicate Monster Conversion")]
        [Tooltip("Fragments received when a duplicate 1-star monster is summoned")]
        [SerializeField] private int oneStarMonsterValue = 30;

        [Tooltip("Fragments received when a duplicate 2-star monster is summoned")]
        [SerializeField] private int twoStarMonsterValue = 50;

        [Tooltip("Fragments received when a duplicate 3-star monster is summoned")]
        [SerializeField] private int threeStarMonsterValue = 80;

        [Tooltip("Fragments received when a duplicate 4-star monster is summoned")]
        [SerializeField] private int fourStarMonsterValue = 120;

        [Tooltip("Fragments received when a duplicate 5-star monster is summoned")]
        [SerializeField] private int fiveStarMonsterValue = 200;

        public int GetFragmentValueForStars(int stars)
        {
            switch (stars)
            {
                case 1: return oneStarMonsterValue;
                case 2: return twoStarMonsterValue;
                case 3: return threeStarMonsterValue;
                case 4: return fourStarMonsterValue;
                case 5: return fiveStarMonsterValue;
                default:
                    Debug.LogWarning($"Invalid star count: {stars}. Defaulting to 1-star value.");
                    return oneStarMonsterValue;
            }
        }
    }
}
