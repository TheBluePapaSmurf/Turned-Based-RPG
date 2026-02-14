using UnityEngine;

namespace Soulcast.Inventory
{
    public enum SoulStoneRarity
    {
        Normal,
        Mythical,
        Legendary
    }

    [CreateAssetMenu(fileName = "SoulStone", menuName = "Soul Casters/Items/Soul Stone")]
    public class SoulStoneData : ScriptableObject
    {
        [Header("Basic Info")]
        [SerializeField] private string stoneName;
        [SerializeField] private SoulStoneRarity rarity;
        [SerializeField] private Sprite icon;

        [Header("UI Display")]
        [Tooltip("Banner image shown in summon panel center display")]
        [SerializeField] private Sprite bannerImage;
        [Tooltip("Description text shown in summon panel")]
        [TextArea(3, 5)]
        [SerializeField] private string description;

        [Header("Summon Configuration")]
        [Tooltip("Cost per summon")]
        [SerializeField] private int summonCost = 1;

        [Header("Star Drop Rates")]
        [Tooltip("Possible star values for this soul stone")]
        [SerializeField] private StarDropRate[] starDropRates;

        public string StoneName => stoneName;
        public SoulStoneRarity Rarity => rarity;
        public Sprite Icon => icon;
        public Sprite BannerImage => bannerImage;
        public string Description => description;
        public int SummonCost => summonCost;

        public int GetRandomStars()
        {
            if (starDropRates == null || starDropRates.Length == 0)
            {
                Debug.LogError($"No star drop rates configured for {stoneName}!");
                return 1;
            }

            float totalWeight = 0f;
            foreach (var rate in starDropRates)
            {
                totalWeight += rate.weight;
            }

            float randomValue = Random.Range(0f, totalWeight);
            float currentWeight = 0f;

            foreach (var rate in starDropRates)
            {
                currentWeight += rate.weight;
                if (randomValue <= currentWeight)
                {
                    return rate.stars;
                }
            }

            return starDropRates[starDropRates.Length - 1].stars;
        }

        public (int minStars, int maxStars) GetStarRange()
        {
            if (starDropRates == null || starDropRates.Length == 0)
                return (1, 1);

            int min = int.MaxValue;
            int max = int.MinValue;

            foreach (var rate in starDropRates)
            {
                if (rate.stars < min) min = rate.stars;
                if (rate.stars > max) max = rate.stars;
            }

            return (min, max);
        }

        public float GetDropRateForStars(int stars)
        {
            foreach (var rate in starDropRates)
            {
                if (rate.stars == stars)
                    return rate.weight;
            }
            return 0f;
        }

        private void OnValidate()
        {
            if (string.IsNullOrEmpty(stoneName))
            {
                stoneName = rarity.ToString() + " Soul Stone";
            }
        }
    }

    [System.Serializable]
    public class StarDropRate
    {
        [Tooltip("Number of stars")]
        [Range(1, 5)]
        public int stars = 1;

        [Tooltip("Drop weight/chance (higher = more common)")]
        [Range(0, 100)]
        public float weight = 50f;
    }
}
