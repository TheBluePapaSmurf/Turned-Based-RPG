using System;
using UnityEngine;

namespace Soulcast.Combat.Data
{
    [Serializable]
    public struct EvolutionCost
    {
        [SerializeField] private int soulCoins;
        [SerializeField] private int soulFragments;

        public int SoulCoins => soulCoins;
        public int SoulFragments => soulFragments;

        public EvolutionCost(int soulCoins, int soulFragments)
        {
            this.soulCoins = Mathf.Max(0, soulCoins);
            this.soulFragments = Mathf.Max(0, soulFragments);
        }

        public bool IsFree => soulCoins <= 0 && soulFragments <= 0;

        public override string ToString()
        {
            return $"{soulCoins:N0} Soul Coins, {soulFragments:N0} Soul Fragments";
        }
    }

    [Serializable]
    public class DefaultRarityEvolutionSettings
    {
        [Range(MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity)]
        [SerializeField] private int defaultRarity = 1;

        [Min(0f)]
        [SerializeField] private float statMultiplier = 1f;

        [Min(0f)]
        [SerializeField] private float soulCoinCostMultiplier = 1f;

        [Min(0f)]
        [SerializeField] private float fragmentCostMultiplier = 1f;

        public int DefaultRarity => defaultRarity;
        public float StatMultiplier => statMultiplier;
        public float SoulCoinCostMultiplier => soulCoinCostMultiplier;
        public float FragmentCostMultiplier => fragmentCostMultiplier;

        public DefaultRarityEvolutionSettings()
        {
        }

        public DefaultRarityEvolutionSettings(int defaultRarity, float statMultiplier, float fragmentCostMultiplier, float soulCoinCostMultiplier = 1f)
        {
            this.defaultRarity = defaultRarity;
            this.statMultiplier = statMultiplier;
            this.fragmentCostMultiplier = fragmentCostMultiplier;
            this.soulCoinCostMultiplier = soulCoinCostMultiplier;
            Clamp();
        }

        public void Clamp()
        {
            defaultRarity = Mathf.Clamp(defaultRarity, MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity);
            statMultiplier = Mathf.Max(0f, statMultiplier);
            soulCoinCostMultiplier = Mathf.Max(0f, soulCoinCostMultiplier);
            fragmentCostMultiplier = Mathf.Max(0f, fragmentCostMultiplier);
        }
    }

    [Serializable]
    public class EvolutionLevelMultiplierSettings
    {
        [Range(MonsterEvolutionConfig.MinEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel)]
        [SerializeField] private int evolutionLevel;

        [Min(0f)]
        [SerializeField] private float statMultiplier = 1f;

        public int EvolutionLevel => evolutionLevel;
        public float StatMultiplier => statMultiplier;

        public EvolutionLevelMultiplierSettings()
        {
        }

        public EvolutionLevelMultiplierSettings(int evolutionLevel, float statMultiplier)
        {
            this.evolutionLevel = evolutionLevel;
            this.statMultiplier = statMultiplier;
            Clamp();
        }

        public void Clamp()
        {
            evolutionLevel = Mathf.Clamp(evolutionLevel, MonsterEvolutionConfig.MinEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel);
            statMultiplier = Mathf.Max(0f, statMultiplier);
        }
    }

    [Serializable]
    public class EvolutionCostSettings
    {
        [Tooltip("The transition starts at this current evolution level. Example: 0 means Evo 0 -> Evo 1.")]
        [Range(MonsterEvolutionConfig.MinEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel - 1)]
        [SerializeField] private int currentEvolutionLevel;

        [Min(0)]
        [SerializeField] private int baseSoulCoins;

        [Min(0)]
        [SerializeField] private int baseSoulFragments;

        public int CurrentEvolutionLevel => currentEvolutionLevel;
        public int BaseSoulCoins => baseSoulCoins;
        public int BaseSoulFragments => baseSoulFragments;

        public EvolutionCostSettings()
        {
        }

        public EvolutionCostSettings(int currentEvolutionLevel, int baseSoulCoins, int baseSoulFragments)
        {
            this.currentEvolutionLevel = currentEvolutionLevel;
            this.baseSoulCoins = baseSoulCoins;
            this.baseSoulFragments = baseSoulFragments;
            Clamp();
        }

        public void Clamp()
        {
            currentEvolutionLevel = Mathf.Clamp(currentEvolutionLevel, MonsterEvolutionConfig.MinEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel - 1);
            baseSoulCoins = Mathf.Max(0, baseSoulCoins);
            baseSoulFragments = Mathf.Max(0, baseSoulFragments);
        }
    }

    [Serializable]
    public class EvolutionStarDisplay
    {
        [Range(GameConstants.Stars.MinStars, GameConstants.Stars.MaxStars)]
        [SerializeField] private int starCount = 1;

        [Range(0, GameConstants.Evolution.MaxEvolutionPlusCount)]
        [SerializeField] private int plusCount;

        public int StarCount => starCount;
        public int PlusCount => plusCount;

        public string DisplayText => $"{starCount}\u2605{new string('+', plusCount)}";

        public EvolutionStarDisplay()
        {
        }

        public EvolutionStarDisplay(int starCount, int plusCount = 0)
        {
            this.starCount = starCount;
            this.plusCount = plusCount;
            Clamp();
        }

        public void Clamp()
        {
            starCount = Mathf.Clamp(starCount, GameConstants.Stars.MinStars, GameConstants.Stars.MaxStars);
            plusCount = Mathf.Clamp(plusCount, 0, GameConstants.Evolution.MaxEvolutionPlusCount);
        }
    }

    [Serializable]
    public class DefaultRarityStarRule
    {
        [Range(MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity)]
        [SerializeField] private int defaultRarity = 1;

        [Tooltip("Index 0 = Evo 0, index 5 = Evo 5.")]
        [SerializeField] private EvolutionStarDisplay[] displayByEvolutionLevel = new EvolutionStarDisplay[MonsterEvolutionConfig.MaxEvolutionLevel + 1];

        public int DefaultRarity => defaultRarity;

        public DefaultRarityStarRule()
        {
        }

        public DefaultRarityStarRule(int defaultRarity, EvolutionStarDisplay[] displayByEvolutionLevel)
        {
            this.defaultRarity = defaultRarity;
            this.displayByEvolutionLevel = displayByEvolutionLevel;
            Clamp();
        }

        public EvolutionStarDisplay GetDisplay(int evolutionLevel)
        {
            evolutionLevel = Mathf.Clamp(evolutionLevel, MonsterEvolutionConfig.MinEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel);

            if (displayByEvolutionLevel != null &&
                evolutionLevel >= 0 &&
                evolutionLevel < displayByEvolutionLevel.Length &&
                displayByEvolutionLevel[evolutionLevel] != null)
            {
                return displayByEvolutionLevel[evolutionLevel];
            }

            return new EvolutionStarDisplay(defaultRarity);
        }

        public void Clamp()
        {
            defaultRarity = Mathf.Clamp(defaultRarity, MonsterEvolutionConfig.MinDefaultRarity, MonsterEvolutionConfig.MaxDefaultRarity);

            if (displayByEvolutionLevel == null || displayByEvolutionLevel.Length != MonsterEvolutionConfig.MaxEvolutionLevel + 1)
            {
                Array.Resize(ref displayByEvolutionLevel, MonsterEvolutionConfig.MaxEvolutionLevel + 1);
            }

            for (int i = 0; i < displayByEvolutionLevel.Length; i++)
            {
                if (displayByEvolutionLevel[i] == null)
                    displayByEvolutionLevel[i] = new EvolutionStarDisplay(defaultRarity);

                displayByEvolutionLevel[i].Clamp();
            }
        }
    }

    [CreateAssetMenu(fileName = "MonsterEvolutionConfig", menuName = "Soul Casters/Data/Monster Evolution Config")]
    public class MonsterEvolutionConfig : ScriptableObject
    {
        public const int MinDefaultRarity = GameConstants.Evolution.MinDefaultRarity;
        public const int MaxDefaultRarity = GameConstants.Evolution.MaxDefaultRarity;
        public const int MinEvolutionLevel = GameConstants.Evolution.MinEvolutionLevel;
        public const int MaxEvolutionLevel = GameConstants.Evolution.MaxEvolutionLevel;

        private const string DefaultResourcePath = GameStrings.ResourcePaths.MonsterEvolutionConfig;

        private static MonsterEvolutionConfig defaultConfig;

        [Header("Default Rarity Multipliers")]
        [SerializeField] private DefaultRarityEvolutionSettings[] defaultRaritySettings = CreateDefaultRaritySettings();

        [Header("Evolution Level Multipliers")]
        [SerializeField] private EvolutionLevelMultiplierSettings[] evolutionLevelMultipliers = CreateDefaultEvolutionMultipliers();

        [Header("Evolution Costs")]
        [SerializeField] private EvolutionCostSettings[] evolutionCosts = CreateDefaultEvolutionCosts();

        [Header("Star Display Rules")]
        [SerializeField] private DefaultRarityStarRule[] starRules = CreateDefaultStarRules();

        public static MonsterEvolutionConfig Default
        {
            get
            {
                if (defaultConfig == null)
                {
                    defaultConfig = Resources.Load<MonsterEvolutionConfig>(DefaultResourcePath);
                    if (defaultConfig == null)
                    {
                        defaultConfig = CreateInstance<MonsterEvolutionConfig>();
                        defaultConfig.ResetToDefaults();
                    }
                }

                return defaultConfig;
            }
            set => defaultConfig = value;
        }

        public int ClampDefaultRarity(int defaultRarity)
        {
            return Mathf.Clamp(defaultRarity, MinDefaultRarity, MaxDefaultRarity);
        }

        public int ClampEvolutionLevel(int evolutionLevel)
        {
            return Mathf.Clamp(evolutionLevel, MinEvolutionLevel, MaxEvolutionLevel);
        }

        public bool CanEvolve(int currentEvolutionLevel)
        {
            return ClampEvolutionLevel(currentEvolutionLevel) < MaxEvolutionLevel;
        }

        public float GetDefaultRarityMultiplier(int defaultRarity)
        {
            defaultRarity = ClampDefaultRarity(defaultRarity);
            DefaultRarityEvolutionSettings settings = FindRaritySettings(defaultRarity);
            return settings != null ? settings.StatMultiplier : GetFallbackRarityStatMultiplier(defaultRarity);
        }

        public float GetFragmentCostMultiplier(int defaultRarity)
        {
            defaultRarity = ClampDefaultRarity(defaultRarity);
            DefaultRarityEvolutionSettings settings = FindRaritySettings(defaultRarity);
            return settings != null ? settings.FragmentCostMultiplier : GetFallbackFragmentCostMultiplier(defaultRarity);
        }

        public float GetSoulCoinCostMultiplier(int defaultRarity)
        {
            defaultRarity = ClampDefaultRarity(defaultRarity);
            DefaultRarityEvolutionSettings settings = FindRaritySettings(defaultRarity);
            return settings != null ? settings.SoulCoinCostMultiplier : 1f;
        }

        public float GetEvolutionStatMultiplier(int evolutionLevel)
        {
            evolutionLevel = ClampEvolutionLevel(evolutionLevel);
            EvolutionLevelMultiplierSettings settings = FindEvolutionMultiplier(evolutionLevel);
            return settings != null ? settings.StatMultiplier : GetFallbackEvolutionStatMultiplier(evolutionLevel);
        }

        public EvolutionCost GetEvolutionCost(int currentEvolutionLevel, int defaultRarity)
        {
            if (currentEvolutionLevel < MinEvolutionLevel || currentEvolutionLevel >= MaxEvolutionLevel)
                return new EvolutionCost(0, 0);

            currentEvolutionLevel = ClampEvolutionLevel(currentEvolutionLevel);
            defaultRarity = ClampDefaultRarity(defaultRarity);

            EvolutionCostSettings costSettings = FindEvolutionCost(currentEvolutionLevel);
            int baseCoins = costSettings != null ? costSettings.BaseSoulCoins : GetFallbackSoulCoinCost(currentEvolutionLevel);
            int baseFragments = costSettings != null ? costSettings.BaseSoulFragments : GetFallbackSoulFragmentCost(currentEvolutionLevel);

            int soulCoins = Mathf.RoundToInt(baseCoins * GetSoulCoinCostMultiplier(defaultRarity));
            int soulFragments = Mathf.RoundToInt(baseFragments * GetFragmentCostMultiplier(defaultRarity));

            return new EvolutionCost(soulCoins, soulFragments);
        }

        public EvolutionCost GetEvolutionCostToLevel(int currentEvolutionLevel, int targetEvolutionLevel, int defaultRarity)
        {
            currentEvolutionLevel = ClampEvolutionLevel(currentEvolutionLevel);
            targetEvolutionLevel = ClampEvolutionLevel(targetEvolutionLevel);

            if (targetEvolutionLevel <= currentEvolutionLevel)
                return new EvolutionCost(0, 0);

            int totalSoulCoins = 0;
            int totalSoulFragments = 0;

            for (int level = currentEvolutionLevel; level < targetEvolutionLevel; level++)
            {
                EvolutionCost stepCost = GetEvolutionCost(level, defaultRarity);
                totalSoulCoins += stepCost.SoulCoins;
                totalSoulFragments += stepCost.SoulFragments;
            }

            return new EvolutionCost(totalSoulCoins, totalSoulFragments);
        }

        public int GetCurrentStarCount(int defaultRarity, int evolutionLevel)
        {
            return GetStarDisplay(defaultRarity, evolutionLevel).StarCount;
        }

        public string GetCurrentStarDisplay(int defaultRarity, int evolutionLevel)
        {
            return GetStarDisplay(defaultRarity, evolutionLevel).DisplayText;
        }

        public EvolutionStarDisplay GetStarDisplay(int defaultRarity, int evolutionLevel)
        {
            defaultRarity = ClampDefaultRarity(defaultRarity);
            evolutionLevel = ClampEvolutionLevel(evolutionLevel);

            DefaultRarityStarRule rule = FindStarRule(defaultRarity);
            if (rule != null)
                return rule.GetDisplay(evolutionLevel);

            return GetFallbackStarDisplay(defaultRarity, evolutionLevel);
        }

        public void ResetToDefaults()
        {
            defaultRaritySettings = CreateDefaultRaritySettings();
            evolutionLevelMultipliers = CreateDefaultEvolutionMultipliers();
            evolutionCosts = CreateDefaultEvolutionCosts();
            starRules = CreateDefaultStarRules();
            ValidateData();
        }

        private void Reset()
        {
            ResetToDefaults();
        }

        private void OnEnable()
        {
            if (defaultRaritySettings == null || defaultRaritySettings.Length == 0 ||
                evolutionLevelMultipliers == null || evolutionLevelMultipliers.Length == 0 ||
                evolutionCosts == null || evolutionCosts.Length == 0 ||
                starRules == null || starRules.Length == 0)
            {
                ResetToDefaults();
            }
            else
            {
                ValidateData();
            }
        }

        private void OnValidate()
        {
            ValidateData();
        }

        private void ValidateData()
        {
            if (defaultRaritySettings != null)
            {
                foreach (DefaultRarityEvolutionSettings settings in defaultRaritySettings)
                    settings?.Clamp();
            }

            if (evolutionLevelMultipliers != null)
            {
                foreach (EvolutionLevelMultiplierSettings settings in evolutionLevelMultipliers)
                    settings?.Clamp();
            }

            if (evolutionCosts != null)
            {
                foreach (EvolutionCostSettings cost in evolutionCosts)
                    cost?.Clamp();
            }

            if (starRules != null)
            {
                foreach (DefaultRarityStarRule rule in starRules)
                    rule?.Clamp();
            }
        }

        private DefaultRarityEvolutionSettings FindRaritySettings(int defaultRarity)
        {
            if (defaultRaritySettings == null)
                return null;

            foreach (DefaultRarityEvolutionSettings settings in defaultRaritySettings)
            {
                if (settings != null && settings.DefaultRarity == defaultRarity)
                    return settings;
            }

            return null;
        }

        private EvolutionLevelMultiplierSettings FindEvolutionMultiplier(int evolutionLevel)
        {
            if (evolutionLevelMultipliers == null)
                return null;

            foreach (EvolutionLevelMultiplierSettings settings in evolutionLevelMultipliers)
            {
                if (settings != null && settings.EvolutionLevel == evolutionLevel)
                    return settings;
            }

            return null;
        }

        private EvolutionCostSettings FindEvolutionCost(int currentEvolutionLevel)
        {
            if (evolutionCosts == null)
                return null;

            foreach (EvolutionCostSettings cost in evolutionCosts)
            {
                if (cost != null && cost.CurrentEvolutionLevel == currentEvolutionLevel)
                    return cost;
            }

            return null;
        }

        private DefaultRarityStarRule FindStarRule(int defaultRarity)
        {
            if (starRules == null)
                return null;

            foreach (DefaultRarityStarRule rule in starRules)
            {
                if (rule != null && rule.DefaultRarity == defaultRarity)
                    return rule;
            }

            return null;
        }

        private static DefaultRarityEvolutionSettings[] CreateDefaultRaritySettings()
        {
            return new[]
            {
                new DefaultRarityEvolutionSettings(1, 1.00f, 1.00f),
                new DefaultRarityEvolutionSettings(2, 1.15f, 1.20f),
                new DefaultRarityEvolutionSettings(3, 1.35f, 1.50f),
                new DefaultRarityEvolutionSettings(4, 1.65f, 2.00f),
                new DefaultRarityEvolutionSettings(5, 2.00f, 3.00f),
            };
        }

        private static EvolutionLevelMultiplierSettings[] CreateDefaultEvolutionMultipliers()
        {
            return new[]
            {
                new EvolutionLevelMultiplierSettings(0, 1.00f),
                new EvolutionLevelMultiplierSettings(1, 1.12f),
                new EvolutionLevelMultiplierSettings(2, 1.27f),
                new EvolutionLevelMultiplierSettings(3, 1.45f),
                new EvolutionLevelMultiplierSettings(4, 1.68f),
                new EvolutionLevelMultiplierSettings(5, 2.00f),
            };
        }

        private static EvolutionCostSettings[] CreateDefaultEvolutionCosts()
        {
            return new[]
            {
                new EvolutionCostSettings(0, 5000, 40),
                new EvolutionCostSettings(1, 15000, 80),
                new EvolutionCostSettings(2, 40000, 160),
                new EvolutionCostSettings(3, 100000, 320),
                new EvolutionCostSettings(4, 250000, 640),
            };
        }

        private static DefaultRarityStarRule[] CreateDefaultStarRules()
        {
            return new[]
            {
                new DefaultRarityStarRule(1, new[]
                {
                    new EvolutionStarDisplay(1),
                    new EvolutionStarDisplay(2),
                    new EvolutionStarDisplay(3),
                    new EvolutionStarDisplay(4),
                    new EvolutionStarDisplay(5),
                    new EvolutionStarDisplay(6),
                }),
                new DefaultRarityStarRule(2, new[]
                {
                    new EvolutionStarDisplay(2),
                    new EvolutionStarDisplay(2, 1),
                    new EvolutionStarDisplay(3),
                    new EvolutionStarDisplay(4),
                    new EvolutionStarDisplay(5),
                    new EvolutionStarDisplay(6),
                }),
                new DefaultRarityStarRule(3, new[]
                {
                    new EvolutionStarDisplay(3),
                    new EvolutionStarDisplay(3, 1),
                    new EvolutionStarDisplay(4),
                    new EvolutionStarDisplay(4, 1),
                    new EvolutionStarDisplay(5),
                    new EvolutionStarDisplay(6),
                }),
                new DefaultRarityStarRule(4, new[]
                {
                    new EvolutionStarDisplay(4),
                    new EvolutionStarDisplay(4, 1),
                    new EvolutionStarDisplay(4, 2),
                    new EvolutionStarDisplay(5),
                    new EvolutionStarDisplay(5, 1),
                    new EvolutionStarDisplay(6),
                }),
                new DefaultRarityStarRule(5, new[]
                {
                    new EvolutionStarDisplay(5),
                    new EvolutionStarDisplay(5, 1),
                    new EvolutionStarDisplay(5, 2),
                    new EvolutionStarDisplay(5, 3),
                    new EvolutionStarDisplay(5, 4),
                    new EvolutionStarDisplay(6),
                }),
            };
        }

        private static float GetFallbackRarityStatMultiplier(int defaultRarity)
        {
            return defaultRarity switch
            {
                1 => 1.00f,
                2 => 1.15f,
                3 => 1.35f,
                4 => 1.65f,
                5 => 2.00f,
                _ => 1.00f,
            };
        }

        private static float GetFallbackFragmentCostMultiplier(int defaultRarity)
        {
            return defaultRarity switch
            {
                1 => 1.00f,
                2 => 1.20f,
                3 => 1.50f,
                4 => 2.00f,
                5 => 3.00f,
                _ => 1.00f,
            };
        }

        private static float GetFallbackEvolutionStatMultiplier(int evolutionLevel)
        {
            return evolutionLevel switch
            {
                0 => 1.00f,
                1 => 1.12f,
                2 => 1.27f,
                3 => 1.45f,
                4 => 1.68f,
                5 => 2.00f,
                _ => 1.00f,
            };
        }

        private static int GetFallbackSoulCoinCost(int currentEvolutionLevel)
        {
            return currentEvolutionLevel switch
            {
                0 => 5000,
                1 => 15000,
                2 => 40000,
                3 => 100000,
                4 => 250000,
                _ => 0,
            };
        }

        private static int GetFallbackSoulFragmentCost(int currentEvolutionLevel)
        {
            return currentEvolutionLevel switch
            {
                0 => 40,
                1 => 80,
                2 => 160,
                3 => 320,
                4 => 640,
                _ => 0,
            };
        }

        private static EvolutionStarDisplay GetFallbackStarDisplay(int defaultRarity, int evolutionLevel)
        {
            if (evolutionLevel >= MaxEvolutionLevel)
                return new EvolutionStarDisplay(6);

            switch (defaultRarity)
            {
                case 1:
                    return new EvolutionStarDisplay(Mathf.Clamp(1 + evolutionLevel, 1, 5));
                case 2:
                    return evolutionLevel == 1
                        ? new EvolutionStarDisplay(2, 1)
                        : new EvolutionStarDisplay(Mathf.Clamp(defaultRarity + Mathf.Max(0, evolutionLevel - 1), 2, 5));
                case 3:
                    return evolutionLevel switch
                    {
                        1 => new EvolutionStarDisplay(3, 1),
                        2 => new EvolutionStarDisplay(4),
                        3 => new EvolutionStarDisplay(4, 1),
                        4 => new EvolutionStarDisplay(5),
                        _ => new EvolutionStarDisplay(3),
                    };
                case 4:
                    return evolutionLevel switch
                    {
                        1 => new EvolutionStarDisplay(4, 1),
                        2 => new EvolutionStarDisplay(4, 2),
                        3 => new EvolutionStarDisplay(5),
                        4 => new EvolutionStarDisplay(5, 1),
                        _ => new EvolutionStarDisplay(4),
                    };
                case 5:
                    return new EvolutionStarDisplay(5, evolutionLevel);
                default:
                    return new EvolutionStarDisplay(defaultRarity);
            }
        }
    }
}
