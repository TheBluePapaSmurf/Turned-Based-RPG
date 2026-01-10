using System;
using UnityEngine;

namespace Soulcast.Combat
{
    [Serializable]
    public struct BaseStats
    {
        [Header("Core Stats")]
        [Tooltip("Health Points - determines how much damage the monster can take")]
        public int healthPoints;

        [Tooltip("Attack - base physical damage output")]
        public int attack;

        [Tooltip("Defense - reduces incoming physical damage")]
        public int defense;

        [Tooltip("Speed - determines turn order in combat")]
        public int speed;

        [Header("Secondary Stats")]
        [Tooltip("Critical Rate (0-100) - chance to deal critical damage")]
        [Range(GameConstants.Stats.MinCriticalRate, GameConstants.Stats.MaxCriticalRate)]
        public int criticalRate;

        [Tooltip("Critical Damage (50-300) - damage multiplier on critical hits")]
        [Range(GameConstants.Stats.MinCriticalDamage, GameConstants.Stats.MaxCriticalDamage)]
        public int criticalDamage;

        [Tooltip("Accuracy (0-100) - chance to land debuffs")]
        [Range(GameConstants.Stats.MinAccuracy, GameConstants.Stats.MaxAccuracy)]
        public int accuracy;

        [Tooltip("Resistance (0-100) - chance to resist debuffs")]
        [Range(GameConstants.Stats.MinResistance, GameConstants.Stats.MaxResistance)]
        public int resistance;

        public BaseStats(
            int hp,
            int atk,
            int def,
            int spd,
            int critRate = GameConstants.Stats.DefaultCriticalRate,
            int critDmg = GameConstants.Stats.DefaultCriticalDamage,
            int acc = GameConstants.Stats.DefaultAccuracy,
            int res = GameConstants.Stats.DefaultResistance)
        {
            healthPoints = hp;
            attack = atk;
            defense = def;
            speed = spd;
            criticalRate = critRate;
            criticalDamage = critDmg;
            accuracy = acc;
            resistance = res;
        }

        public static BaseStats operator +(BaseStats a, BaseStats b)
        {
            return new BaseStats(
                a.healthPoints + b.healthPoints,
                a.attack + b.attack,
                a.defense + b.defense,
                a.speed + b.speed,
                a.criticalRate + b.criticalRate,
                a.criticalDamage + b.criticalDamage,
                a.accuracy + b.accuracy,
                a.resistance + b.resistance
            );
        }

        public static BaseStats operator *(BaseStats stats, float multiplier)
        {
            return new BaseStats(
                Mathf.RoundToInt(stats.healthPoints * multiplier),
                Mathf.RoundToInt(stats.attack * multiplier),
                Mathf.RoundToInt(stats.defense * multiplier),
                Mathf.RoundToInt(stats.speed * multiplier),
                Mathf.RoundToInt(stats.criticalRate * multiplier),
                Mathf.RoundToInt(stats.criticalDamage * multiplier),
                Mathf.RoundToInt(stats.accuracy * multiplier),
                Mathf.RoundToInt(stats.resistance * multiplier)
            );
        }

        public override string ToString()
        {
            return $"HP: {healthPoints}, ATK: {attack}, DEF: {defense}, SPD: {speed}, " +
                   $"CR: {criticalRate}%, CD: {criticalDamage}%, ACC: {accuracy}%, RES: {resistance}%";
        }
    }
}
