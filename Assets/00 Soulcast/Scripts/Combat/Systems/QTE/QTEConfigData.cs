using System;
using UnityEngine;

namespace Soulcast.Combat.QTE
{
    [Serializable]
    public class QTEMapping
    {
        public QTEType qteType;
        public GameObject qtePrefab;
    }

    [CreateAssetMenu(fileName = "QTE Config", menuName = "Soul Casters/Data/QTE Config")]
    public class QTEConfigData : ScriptableObject
    {
        [Header("QTE Type to Prefab Mapping")]
        [SerializeField] private QTEMapping[] qteMappings;

        [Header("Default Settings")]
        [SerializeField] private float defaultTimeLimit = 2f;
        [SerializeField] private int defaultDifficulty = 1;

        [Header("Success Thresholds")]
        [Range(0f, 1f)] [SerializeField] private float perfectThreshold = 0.95f;
        [Range(0f, 1f)] [SerializeField] private float goodThreshold = 0.75f;
        [Range(0f, 1f)] [SerializeField] private float okThreshold = 0.5f;

        [Header("Multipliers - Perfect")]
        [SerializeField] private float perfectDamageMultiplier = 2f;
        [SerializeField] private float perfectHealMultiplier = 1.5f;
        [SerializeField] private float perfectBuffChanceMultiplier = 1.5f;
        [SerializeField] private float perfectDebuffChanceMultiplier = 1.5f;

        [Header("Multipliers - Good")]
        [SerializeField] private float goodDamageMultiplier = 1.5f;
        [SerializeField] private float goodHealMultiplier = 1.3f;
        [SerializeField] private float goodBuffChanceMultiplier = 1.3f;
        [SerializeField] private float goodDebuffChanceMultiplier = 1.3f;

        [Header("Multipliers - OK")]
        [SerializeField] private float okDamageMultiplier = 1.2f;
        [SerializeField] private float okHealMultiplier = 1.1f;
        [SerializeField] private float okBuffChanceMultiplier = 1.1f;
        [SerializeField] private float okDebuffChanceMultiplier = 1.1f;

        [Header("Failure Penalties")]
        [SerializeField] private float failureDamageMultiplier = 0.5f;
        [SerializeField] private float failureHealMultiplier = 0.5f;
        [SerializeField] private float failureBuffChanceMultiplier = 0.5f;
        [SerializeField] private float failureDebuffChanceMultiplier = 0.5f;

        [Header("Timeout Settings")]
        [SerializeField] private float timeoutDamageMultiplier = 0.7f;
        [SerializeField] private float timeoutHealMultiplier = 0.7f;
        [SerializeField] private float timeoutBuffChanceMultiplier = 0.7f;
        [SerializeField] private float timeoutDebuffChanceMultiplier = 0.7f;
        [SerializeField] private bool refundEnergyOnTimeout = true;
        [Range(0f, 1f)] [SerializeField] private float energyRefundPercentage = 0.5f;

        public float DefaultTimeLimit => defaultTimeLimit;
        public int DefaultDifficulty => defaultDifficulty;
        public float PerfectThreshold => perfectThreshold;
        public float GoodThreshold => goodThreshold;
        public float OkThreshold => okThreshold;

        public GameObject GetQTEPrefab(QTEType qteType)
        {
            foreach (var mapping in qteMappings)
            {
                if (mapping.qteType == qteType)
                {
                    return mapping.qtePrefab;
                }
            }
            return null;
        }

        public QTEOutcome CalculateOutcome(QTEResult result, float performanceScore, int energyCost)
        {
            switch (result)
            {
                case QTEResult.Success:
                    return CalculateSuccessOutcome(performanceScore);
                
                case QTEResult.Fail:
                    return new QTEOutcome(
                        QTEResult.Fail,
                        failureDamageMultiplier,
                        failureHealMultiplier,
                        failureBuffChanceMultiplier,
                        failureDebuffChanceMultiplier,
                        0,
                        performanceScore
                    );
                
                case QTEResult.Timeout:
                    int refund = refundEnergyOnTimeout 
                        ? Mathf.RoundToInt(energyCost * energyRefundPercentage) 
                        : 0;
                    return new QTEOutcome(
                        QTEResult.Timeout,
                        timeoutDamageMultiplier,
                        timeoutHealMultiplier,
                        timeoutBuffChanceMultiplier,
                        timeoutDebuffChanceMultiplier,
                        refund,
                        0f
                    );
                
                default:
                    return new QTEOutcome(QTEResult.Fail, 1f, 1f, 1f, 1f, 0, 0f);
            }
        }

        private QTEOutcome CalculateSuccessOutcome(float performanceScore)
        {
            float damageMultiplier;
            float healMultiplier;
            float buffChanceMultiplier;
            float debuffChanceMultiplier;

            if (performanceScore >= perfectThreshold)
            {
                damageMultiplier = perfectDamageMultiplier;
                healMultiplier = perfectHealMultiplier;
                buffChanceMultiplier = perfectBuffChanceMultiplier;
                debuffChanceMultiplier = perfectDebuffChanceMultiplier;
            }
            else if (performanceScore >= goodThreshold)
            {
                damageMultiplier = goodDamageMultiplier;
                healMultiplier = goodHealMultiplier;
                buffChanceMultiplier = goodBuffChanceMultiplier;
                debuffChanceMultiplier = goodDebuffChanceMultiplier;
            }
            else if (performanceScore >= okThreshold)
            {
                damageMultiplier = okDamageMultiplier;
                healMultiplier = okHealMultiplier;
                buffChanceMultiplier = okBuffChanceMultiplier;
                debuffChanceMultiplier = okDebuffChanceMultiplier;
            }
            else
            {
                damageMultiplier = 1f;
                healMultiplier = 1f;
                buffChanceMultiplier = 1f;
                debuffChanceMultiplier = 1f;
            }

            return new QTEOutcome(
                QTEResult.Success,
                damageMultiplier,
                healMultiplier,
                buffChanceMultiplier,
                debuffChanceMultiplier,
                0,
                performanceScore
            );
        }
    }
}
