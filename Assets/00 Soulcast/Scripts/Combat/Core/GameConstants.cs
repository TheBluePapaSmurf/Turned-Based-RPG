namespace Soulcast.Combat
{
    public static class GameConstants
    {
        public static class Energy
        {
            public const int MinEnergy = 0;
            public const int MaxEnergy = 100;
            public const int DefaultMaxEnergy = 100;
            public const int DefaultRegenPerTurn = 20;
        }

        public static class Stats
        {
            public const int MinCriticalRate = 0;
            public const int MaxCriticalRate = 100;
            public const int DefaultCriticalRate = 15;
            
            public const int MinCriticalDamage = 50;
            public const int MaxCriticalDamage = 300;
            public const int DefaultCriticalDamage = 50;
            
            public const int MinAccuracy = 0;
            public const int MaxAccuracy = 100;
            public const int DefaultAccuracy = 0;
            
            public const int MinResistance = 0;
            public const int MaxResistance = 100;
            public const int DefaultResistance = 0;
        }

        public static class Stars
        {
            public const int MinStars = 1;
            public const int MaxStars = 6;
            
            public const int Level1StarCap = 15;
            public const int Level2StarCap = 20;
            public const int Level3StarCap = 25;
            public const int Level4StarCap = 30;
            public const int Level5StarCap = 35;
            public const int Level6StarCap = 40;
        }

        public static class Leveling
        {
            public const int MinLevel = 1;
            public const int BaseExperiencePerLevel = 100;
            
            public static int GetMaxLevel(int stars)
            {
                return stars switch
                {
                    1 => Stars.Level1StarCap,
                    2 => Stars.Level2StarCap,
                    3 => Stars.Level3StarCap,
                    4 => Stars.Level4StarCap,
                    5 => Stars.Level5StarCap,
                    6 => Stars.Level6StarCap,
                    _ => Stars.Level1StarCap
                };
            }
            
            public static int GetExperienceRequired(int level)
            {
                return level * BaseExperiencePerLevel;
            }
        }

        public static class Scaling
        {
            public const float DefaultLevelScalingFactor = 1.05f;
            public const float DefaultStarScalingFactor = 1.15f;
            
            public const float MinLevelScaling = 1.0f;
            public const float MaxLevelScaling = 1.2f;
            
            public const float MinStarScaling = 1.0f;
            public const float MaxStarScaling = 1.5f;
        }

        public static class Elements
        {
            public const float AdvantageMultiplier = 1.5f;
            public const float DisadvantageMultiplier = 0.5f;
            public const float NeutralMultiplier = 1.0f;
        }

        public static class Runes
        {
            public const int TotalRuneSlots = 6;
            public const int MaxRuneLevel = 15;
            
            public const int Set2PieceRequirement = 2;
            public const int Set4PieceRequirement = 4;
        }

        public static class Combat
        {
            public const int MaxTeamSize = 4;
            public const int DefaultSkillTargets = 1;
        }
    }
}
