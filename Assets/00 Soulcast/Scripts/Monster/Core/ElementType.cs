using UnityEngine;

namespace Soulcast.MonsterSystem
{
    [System.Serializable]
    public static class ElementalSystem
    {
        public const float ADVANTAGE_MULTIPLIER = 1.2f;
        public const float DISADVANTAGE_MULTIPLIER = 0.8f;
        public const float NEUTRAL_MULTIPLIER = 1.0f;

        public static float GetElementalAdvantage(ElementType attacker, ElementType defender)
        {
            if (attacker == ElementType.Fire && defender == ElementType.Earth)
                return ADVANTAGE_MULTIPLIER;
            if (attacker == ElementType.Earth && defender == ElementType.Fire)
                return DISADVANTAGE_MULTIPLIER;

            if (attacker == ElementType.Earth && defender == ElementType.Water)
                return ADVANTAGE_MULTIPLIER;
            if (attacker == ElementType.Water && defender == ElementType.Earth)
                return DISADVANTAGE_MULTIPLIER;

            if (attacker == ElementType.Water && defender == ElementType.Fire)
                return ADVANTAGE_MULTIPLIER;
            if (attacker == ElementType.Fire && defender == ElementType.Water)
                return DISADVANTAGE_MULTIPLIER;

            if (attacker == ElementType.Light && defender == ElementType.Dark)
                return ADVANTAGE_MULTIPLIER;
            if (attacker == ElementType.Dark && defender == ElementType.Light)
                return ADVANTAGE_MULTIPLIER;

            return NEUTRAL_MULTIPLIER;
        }

        public static Color GetElementColor(ElementType element)
        {
            return element switch
            {
                ElementType.Fire => new Color(1f, 0.3f, 0.1f),
                ElementType.Water => new Color(0.1f, 0.5f, 1f),
                ElementType.Earth => new Color(0.6f, 0.4f, 0.2f),
                ElementType.Light => new Color(1f, 1f, 0.8f),
                ElementType.Dark => new Color(0.3f, 0.1f, 0.4f),
                _ => Color.white
            };
        }

        public static string GetElementAdvantageText(ElementType attacker, ElementType defender)
        {
            float multiplier = GetElementalAdvantage(attacker, defender);

            if (multiplier > NEUTRAL_MULTIPLIER)
                return "Super Effective!";
            else if (multiplier < NEUTRAL_MULTIPLIER)
                return "Not Very Effective...";
            else
                return "";
        }
    }
}
