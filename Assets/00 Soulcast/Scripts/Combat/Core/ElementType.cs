using UnityEngine;

namespace Soulcast.Combat
{
    public enum ElementType
    {
        Neutral,
        Fire,
        Water,
        Earth,
        Wind,
        Light,
        Dark
    }

    public static class ElementTypeExtensions
    {
        public static float GetMultiplierAgainst(this ElementType attacker, ElementType defender)
        {
            if (attacker == ElementType.Neutral || defender == ElementType.Neutral)
                return 1f;

            return (attacker, defender) switch
            {
                (ElementType.Fire, ElementType.Wind) => 1.5f,
                (ElementType.Fire, ElementType.Water) => 0.5f,
                (ElementType.Water, ElementType.Fire) => 1.5f,
                (ElementType.Water, ElementType.Earth) => 0.5f,
                (ElementType.Earth, ElementType.Water) => 1.5f,
                (ElementType.Earth, ElementType.Wind) => 0.5f,
                (ElementType.Wind, ElementType.Earth) => 1.5f,
                (ElementType.Wind, ElementType.Fire) => 0.5f,
                (ElementType.Light, ElementType.Dark) => 1.5f,
                (ElementType.Dark, ElementType.Light) => 1.5f,
                _ => 1f
            };
        }

        public static Color GetElementColor(this ElementType element)
        {
            return element switch
            {
                ElementType.Fire => new Color(1f, 0.3f, 0f),
                ElementType.Water => new Color(0f, 0.5f, 1f),
                ElementType.Earth => new Color(0.6f, 0.4f, 0.2f),
                ElementType.Wind => new Color(0.5f, 1f, 0.5f),
                ElementType.Light => new Color(1f, 1f, 0.8f),
                ElementType.Dark => new Color(0.3f, 0f, 0.5f),
                _ => Color.white
            };
        }
    }
}
