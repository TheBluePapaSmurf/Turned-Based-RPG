namespace Soulcast.MonsterSystem
{
    public enum MonsterRole { Tank, DPS, Support, Healer, Assassin, Balanced }

    public enum ElementType { Fire, Water, Earth, Light, Dark }
    public enum ActionCategory
    {
        NormalAttack,
        SpecialAttack,
        Ultimate,
        Passive,
        Buff,
        Debuff,
        Utility
    }

    public enum ActionType
    {
        Attack,
        Heal,
        Buff,
        Debuff,
        Support,
        Utility
    }

    public enum TargetType
    {
        SingleEnemy,
        AllEnemies,
        SingleAlly,
        AllAllies,
        Self,
        RandomEnemy,
        LowestHPAlly
    }

    public enum AttackRange
    {
        None,
        Melee,
        Ranged
    }

    public enum BattlePosition
    {
        Front,
        Middle,
        Back,
        Any
    }

    public enum StatType
    {
        HP,
        Attack,
        Defense,
        Speed,
        Energy
    }
}
