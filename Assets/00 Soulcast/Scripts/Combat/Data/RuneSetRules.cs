using Soulcast.Combat;

namespace Soulcast.Combat.Data
{
    public static class RuneSetRules
    {
        public static int GetSetRequirement(RuneSetType setType)
        {
            return setType switch
            {
                RuneSetType.None => 0,
                RuneSetType.Fatal or RuneSetType.Swift or RuneSetType.Rage or
                RuneSetType.Violent or RuneSetType.Vampire or RuneSetType.Despair or
                RuneSetType.Will => GameConstants.Runes.Set4PieceRequirement,
                _ => GameConstants.Runes.Set2PieceRequirement
            };
        }
    }
}
