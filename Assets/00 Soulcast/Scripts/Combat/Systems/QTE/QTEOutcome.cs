using UnityEngine;

namespace Soulcast.Combat.QTE
{
    public class QTEOutcome
    {
        public QTEResult Result { get; private set; }
        public float DamageMultiplier { get; private set; }
        public float HealMultiplier { get; private set; }
        public float BuffChanceMultiplier { get; private set; }
        public float DebuffChanceMultiplier { get; private set; }
        public int EnergyRefund { get; private set; }
        public float PerformanceScore { get; private set; }

        public QTEOutcome(
            QTEResult result,
            float damageMultiplier = 1f,
            float healMultiplier = 1f,
            float buffChanceMultiplier = 1f,
            float debuffChanceMultiplier = 1f,
            int energyRefund = 0,
            float performanceScore = 0f)
        {
            Result = result;
            DamageMultiplier = damageMultiplier;
            HealMultiplier = healMultiplier;
            BuffChanceMultiplier = buffChanceMultiplier;
            DebuffChanceMultiplier = debuffChanceMultiplier;
            EnergyRefund = energyRefund;
            PerformanceScore = performanceScore;
        }

        public static QTEOutcome Success(float performanceScore)
        {
            float damageBonus = 1f + (performanceScore * 0.5f);
            float healBonus = 1f + (performanceScore * 0.3f);
            float buffChance = 1f + (performanceScore * 0.2f);
            float debuffChance = 1f + (performanceScore * 0.2f);
            
            return new QTEOutcome(
                QTEResult.Success,
                damageBonus,
                healBonus,
                buffChance,
                debuffChance,
                0,
                performanceScore
            );
        }

        public static QTEOutcome Fail()
        {
            return new QTEOutcome(
                QTEResult.Fail,
                0.5f,
                0.5f,
                0.5f,
                0.5f,
                0,
                0f
            );
        }

        public static QTEOutcome Timeout(int energyRefund)
        {
            return new QTEOutcome(
                QTEResult.Timeout,
                0.7f,
                0.7f,
                0.7f,
                0.7f,
                energyRefund,
                0f
            );
        }
    }
}
