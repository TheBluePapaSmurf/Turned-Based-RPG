using Soulcast.Combat.Data;
using UnityEngine;

namespace Soulcast.Combat.Monsters
{
    public class MonsterStats
    {
        private BaseStats finalStats;
        private int currentHealth;
        private int currentEnergy;

        public BaseStats FinalStats => finalStats;
        public int CurrentHealth => currentHealth;
        public int CurrentHP => currentHealth;
        public int CurrentEnergy => currentEnergy;
        public int MaxHealth => finalStats.healthPoints;
        public float HPPercent => GetHealthPercentage() * 100f;
        public bool IsAlive => currentHealth > 0;

        public MonsterStats(BaseStats stats, int maxEnergy)
        {
            finalStats = stats;
            currentHealth = stats.healthPoints;
            currentEnergy = maxEnergy;
        }

        public void UpdateStats(BaseStats newStats)
        {
            int healthPercentage = currentHealth * 100 / Mathf.Max(1, finalStats.healthPoints);

            finalStats = newStats;

            currentHealth = finalStats.healthPoints * healthPercentage / 100;
            currentHealth = Mathf.Clamp(currentHealth, 0, finalStats.healthPoints);
        }

        public void TakeDamage(int damage)
        {
            currentHealth = Mathf.Max(0, currentHealth - damage);
        }

        public void Heal(int amount)
        {
            currentHealth = Mathf.Min(finalStats.healthPoints, currentHealth + amount);
        }

        public void ModifyEnergy(int amount)
        {
            currentEnergy = Mathf.Clamp(currentEnergy + amount, 
                GameConstants.Energy.MinEnergy, 
                GameConstants.Energy.MaxEnergy);
        }

        public void SetEnergy(int amount)
        {
            currentEnergy = Mathf.Clamp(amount, 
                GameConstants.Energy.MinEnergy, 
                GameConstants.Energy.MaxEnergy);
        }

        public bool HasEnoughEnergy(int required)
        {
            return currentEnergy >= required;
        }

        public void FullHeal()
        {
            currentHealth = finalStats.healthPoints;
        }

        public void ResetEnergy(int maxEnergy)
        {
            currentEnergy = maxEnergy;
        }

        public float GetHealthPercentage()
        {
            return (float)currentHealth / finalStats.healthPoints;
        }

        public float GetEnergyPercentage()
        {
            return currentEnergy / (float)GameConstants.Energy.MaxEnergy;
        }
    }
}
