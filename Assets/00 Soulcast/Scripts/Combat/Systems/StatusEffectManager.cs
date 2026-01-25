using System;
using System.Collections.Generic;
using System.Linq;
using Soulcast.Combat.Core;
using Soulcast.Combat.Monsters;
using UnityEngine;

namespace Soulcast.Combat.Systems
{
    public class StatusEffectManager
    {
        private readonly MonsterInstance owner;
        private readonly List<StatusEffect> activeEffects = new List<StatusEffect>();

        public IReadOnlyList<StatusEffect> ActiveEffects => activeEffects.AsReadOnly();
        public int EffectCount => activeEffects.Count;

        public event Action<StatusEffect> OnEffectAdded;
        public event Action<StatusEffect> OnEffectRemoved;
        public event Action<StatusEffect> OnEffectExpired;
        public event Action OnEffectsChanged;

        public StatusEffectManager(MonsterInstance owner)
        {
            this.owner = owner;
        }

        public bool AddStatusEffect(
            StatusEffectType type,
            int duration,
            float value,
            MonsterInstance caster = null,
            int maxStacks = 1)
        {
            if (owner.IsImmune(type))
            {
                Debug.Log($"{owner.MonsterName} is immune to {type}");
                return false;
            }

            var existingEffect = activeEffects.FirstOrDefault(e => e.Type == type);

            if (existingEffect != null)
            {
                return HandleExistingEffect(existingEffect, duration, value);
            }

            var newEffect = new StatusEffect(type, duration, value, caster, maxStacks);
            activeEffects.Add(newEffect);

            OnEffectAdded?.Invoke(newEffect);
            OnEffectsChanged?.Invoke();

            Debug.Log($"{owner.MonsterName} gained {type} for {duration} turns");
            return true;
        }

        private bool HandleExistingEffect(StatusEffect existingEffect, int duration, float value)
        {
            if (existingEffect.Type.CanStack())
            {
                bool stacked = existingEffect.TryStack();
                existingEffect.RefreshDuration(duration);
                OnEffectsChanged?.Invoke();
                
                if (stacked)
                {
                    Debug.Log($"{owner.MonsterName} stacked {existingEffect.Type} (x{existingEffect.StackCount})");
                }
                else
                {
                    Debug.Log($"{owner.MonsterName} reached max stacks for {existingEffect.Type} (x{existingEffect.MaxStacks})");
                }
                return stacked;
            }
            else
            {
                existingEffect.RefreshDuration(duration);
                OnEffectsChanged?.Invoke();
                Debug.Log($"{owner.MonsterName} refreshed {existingEffect.Type} duration");
                return true;
            }
        }

        public void RemoveStatusEffect(StatusEffectType type)
        {
            var effect = activeEffects.FirstOrDefault(e => e.Type == type);
            if (effect != null)
            {
                activeEffects.Remove(effect);
                OnEffectRemoved?.Invoke(effect);
                OnEffectsChanged?.Invoke();
                Debug.Log($"{owner.MonsterName} lost {type}");
            }
        }

        public void UpdateEffects()
        {
            var expiredEffects = new List<StatusEffect>();

            foreach (var effect in activeEffects)
            {
                if (effect.Type.IsDamageOverTime() || effect.Type == StatusEffectType.Regeneration)
                {
                    effect.ApplyEffect(owner.Stats);
                }

                if (!effect.PreventsAction())
                {
                    effect.DecrementDuration();
                }

                if (!effect.IsActive)
                {
                    expiredEffects.Add(effect);
                }
            }

            foreach (var expiredEffect in expiredEffects)
            {
                activeEffects.Remove(expiredEffect);
                OnEffectExpired?.Invoke(expiredEffect);
                Debug.Log($"{owner.MonsterName}'s {expiredEffect.Type} expired");
            }

            if (expiredEffects.Count > 0)
            {
                OnEffectsChanged?.Invoke();
            }
        }

        public void UpdateCrowdControlEffects()
        {
            var expiredEffects = new List<StatusEffect>();

            foreach (var effect in activeEffects.Where(e => e.PreventsAction()))
            {
                effect.DecrementDuration();

                if (!effect.IsActive)
                {
                    expiredEffects.Add(effect);
                }
            }

            foreach (var expiredEffect in expiredEffects)
            {
                activeEffects.Remove(expiredEffect);
                OnEffectExpired?.Invoke(expiredEffect);
                Debug.Log($"{owner.MonsterName}'s {expiredEffect.Type} expired after being prevented from acting");
            }

            if (expiredEffects.Count > 0)
            {
                OnEffectsChanged?.Invoke();
            }
        }

        public BaseStats CalculateStatModifiers()
        {
            var totalModifier = new BaseStats(0, 0, 0, 0);

            foreach (var effect in activeEffects)
            {
                var modifier = effect.GetStatModifier();
                totalModifier = new BaseStats(
                    totalModifier.healthPoints + modifier.healthPoints,
                    totalModifier.attack + modifier.attack,
                    totalModifier.defense + modifier.defense,
                    totalModifier.speed + modifier.speed
                );
            }

            return totalModifier;
        }

        public bool HasEffect(StatusEffectType type)
        {
            return activeEffects.Any(e => e.Type == type);
        }

        public StatusEffect GetEffect(StatusEffectType type)
        {
            return activeEffects.FirstOrDefault(e => e.Type == type);
        }

        public List<StatusEffect> GetEffectsByCategory(bool includeBuffs, bool includeDebuffs)
        {
            return activeEffects
                .Where(e =>
                    (includeBuffs && e.Type.IsBuff()) ||
                    (includeDebuffs && e.Type.IsDebuff()))
                .ToList();
        }

        public bool CanAct()
        {
            return !activeEffects.Any(e => e.PreventsAction());
        }

        public bool CanUseSkills()
        {
            return !activeEffects.Any(e => e.PreventsSkillUse());
        }

        public bool CanReceiveHealing()
        {
            return !activeEffects.Any(e => e.PreventsHealing());
        }

        public bool CanReceiveBuffs()
        {
            return !activeEffects.Any(e => e.PreventsBuffs());
        }

        public bool IsImmune()
        {
            return activeEffects.Any(e => e.ProvidesImmunity());
        }

        public void ClearAllEffects()
        {
            if (activeEffects.Count == 0)
                return;

            activeEffects.Clear();
            OnEffectsChanged?.Invoke();
            Debug.Log($"{owner.MonsterName} cleared all status effects");
        }

        public void ClearDebuffs()
        {
            var debuffs = activeEffects.Where(e => e.Type.IsDebuff()).ToList();
            foreach (var debuff in debuffs)
            {
                activeEffects.Remove(debuff);
                OnEffectRemoved?.Invoke(debuff);
            }

            if (debuffs.Count > 0)
            {
                OnEffectsChanged?.Invoke();
                Debug.Log($"{owner.MonsterName} cleared all debuffs");
            }
        }

        public void ClearBuffs()
        {
            var buffs = activeEffects.Where(e => e.Type.IsBuff()).ToList();
            foreach (var buff in buffs)
            {
                activeEffects.Remove(buff);
                OnEffectRemoved?.Invoke(buff);
            }

            if (buffs.Count > 0)
            {
                OnEffectsChanged?.Invoke();
                Debug.Log($"{owner.MonsterName} cleared all buffs");
            }
        }

        public void RemoveRandomDebuffs(int count)
        {
            var debuffs = activeEffects.Where(e => e.Type.IsDebuff()).ToList();
            
            if (debuffs.Count == 0)
                return;

            int debuffsToRemove = Mathf.Min(count, debuffs.Count);
            
            for (int i = 0; i < debuffsToRemove; i++)
            {
                int randomIndex = UnityEngine.Random.Range(0, debuffs.Count);
                var debuffToRemove = debuffs[randomIndex];
                
                activeEffects.Remove(debuffToRemove);
                OnEffectRemoved?.Invoke(debuffToRemove);
                debuffs.RemoveAt(randomIndex);
                
                Debug.Log($"{owner.MonsterName} had {debuffToRemove.Type} cleansed");
            }

            if (debuffsToRemove > 0)
            {
                OnEffectsChanged?.Invoke();
            }
        }

        public string GetStatusSummary()
        {
            if (activeEffects.Count == 0)
                return "No active effects";

            return string.Join("\n", activeEffects.Select(e => e.ToString()));
        }
    }
}
