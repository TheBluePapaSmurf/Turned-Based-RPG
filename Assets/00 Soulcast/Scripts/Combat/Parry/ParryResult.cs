namespace Soulcast.Combat.Parry
{
    public enum ParryResult
    {
        /// <summary>The player did not tap within the parry window. Full damage applies.</summary>
        Miss,

        /// <summary>The player tapped within the outer 200 ms window. 50 % damage reduction.</summary>
        Good,

        /// <summary>The player tapped within the inner 100 ms perfect window. 0 % damage (fully blocked).</summary>
        Perfect
    }

    public static class ParryResultExtensions
    {
        private const float GoodDamageMultiplier    = 0.5f;
        private const float PerfectDamageMultiplier = 0f;
        private const float MissDamageMultiplier    = 1f;

        /// <summary>Returns the damage multiplier to apply to incoming damage based on the parry result.</summary>
        public static float GetDamageMultiplier(this ParryResult result) => result switch
        {
            ParryResult.Perfect => PerfectDamageMultiplier,
            ParryResult.Good    => GoodDamageMultiplier,
            _                   => MissDamageMultiplier
        };
    }
}
