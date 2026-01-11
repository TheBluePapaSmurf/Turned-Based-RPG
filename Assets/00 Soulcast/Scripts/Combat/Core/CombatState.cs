namespace Soulcast.Combat.Core
{
    public enum CombatState
    {
        Idle,
        Initializing,
        TurnStart,
        SelectingAction,
        ExecutingAction,
        TurnEnd,
        Victory,
        Defeat
    }

    public enum CombatTeam
    {
        Player,
        Enemy
    }
}
