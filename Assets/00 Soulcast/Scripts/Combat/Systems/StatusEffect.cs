using UnityEngine;
using Soulcast.Combat.Monsters;

namespace Soulcast.Combat.Systems
{
    public class StatusEffect
    {
        public StatusEffectType Type { get; private set; }
        public int RemainingTurns { get; private set; }
        public float EffectValue { get; private set; }
        public MonsterInstance Caster { get; private set; }
        public int StackCount { get; private set; }
        public int MaxStacks { get; private set; }
        public bool IsActive => RemainingTurns > 0;

        public StatusEffect(
            StatusEffectType type, 
            int duration, 
            float value, 
            MonsterInstance caster = null,
            int maxStacks = 1)
        {
            Type = type;
            RemainingTurns = duration;
            EffectValue = value;
            Caster = caster;
            StackCount = 1;
            MaxStacks = maxStacks;
        }

        public void DecrementDuration()
        {
            if (RemainingTurns > 0)
            {
                RemainingTurns--;
            }
        }

        public void ExtendDuration(int additionalTurns)
        {
            RemainingTurns += additionalTurns;
        }

        public void RefreshDuration(int newDuration)
        {
            RemainingTurns = Mathf.Max(RemainingTurns, newDuration);
        }

        public bool TryStack()
        {
            if (!Type.CanStack())
                return false;

            if (StackCount >= MaxStacks)
                return false;

            StackCount++;
            return true;
        }

        public void ApplyEffect(MonsterStats targetStats)
        {
            switch (Type)
            {
                case StatusEffectType.Burn:
                case StatusEffectType.Poison:
                case StatusEffectType.Bleed:
                case StatusEffectType.ContinuousDamage:
                    int damage = Mathf.RoundToInt(EffectValue * StackCount);
                    targetStats.TakeDamage(damage);
                    break;

                case StatusEffectType.Regeneration:
                    int healing = Mathf.RoundToInt(EffectValue);
                    targetStats.Heal(healing);
                    break;
            }
        }

        public BaseStats GetStatModifier()
        {
            var modifier = new BaseStats(0, 0, 0, 0);
            int stackMultiplier = Type.CanStack() ? StackCount : 1;

            switch (Type)
            {
                case StatusEffectType.AttackBuff:
                    modifier = new BaseStats(0, Mathf.RoundToInt(EffectValue * stackMultiplier), 0, 0);
                    break;

                case StatusEffectType.DefenseBuff:
                    modifier = new BaseStats(0, 0, Mathf.RoundToInt(EffectValue * stackMultiplier), 0);
                    break;

                case StatusEffectType.SpeedBuff:
                    modifier = new BaseStats(0, 0, 0, Mathf.RoundToInt(EffectValue * stackMultiplier));
                    break;

                case StatusEffectType.Weaken:
                    modifier = new BaseStats(0, -Mathf.RoundToInt(EffectValue * stackMultiplier), 0, 0);
                    break;

                case StatusEffectType.DefenseBreak:
                    modifier = new BaseStats(0, 0, -Mathf.RoundToInt(EffectValue * stackMultiplier), 0);
                    break;

                case StatusEffectType.Slow:
                    modifier = new BaseStats(0, 0, 0, -Mathf.RoundToInt(EffectValue * stackMultiplier));
                    break;
            }

            return modifier;
        }

        public bool PreventsAction()
        {
            return Type switch
            {
                StatusEffectType.Stun or
                StatusEffectType.Freeze or
                StatusEffectType.Sleep => true,
                _ => false
            };
        }

        public bool PreventsSkillUse()
        {
            return Type == StatusEffectType.Silence || PreventsAction();
        }

        public bool PreventsHealing()
        {
            return Type == StatusEffectType.Oblivion;
        }

        public bool PreventsBuffs()
        {
            return Type == StatusEffectType.Oblivion;
        }

        public bool ProvidesImmunity()
        {
            return Type == StatusEffectType.Immunity || Type == StatusEffectType.Invincibility;
        }

        public override string ToString()
        {
            string stackInfo = StackCount > 1 ? $" x{StackCount}" : "";
            return $"{Type}{stackInfo} ({RemainingTurns} turns) - {Type.GetDescription()}";
        }
    }
}
