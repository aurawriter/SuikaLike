using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    public enum DamageValueSource
    {
        Fixed,
        CurrentArmor,
        CurrentHealth,
        MissingHealth,
        HandSize,
        TargetCondition
    }

    [Serializable]
    public class DealDamageEffect : CardEffect
    {
        public DamageValueSource valueSource =
            DamageValueSource.Fixed;

        public Conditions targetCondition =
            Conditions.Burn;

        public int normalDamage;
        public int criticalDamage;

        public float normalScaling = 0f;
        public float criticalScaling = 0f;

        public DamageTargeting targeting =
            DamageTargeting.AllEnemies;

        public DamageDistribution distribution =
            DamageDistribution.PerTarget;

        public override void Execute(MergeWeapon weapon)
        {
            if (valueSource == DamageValueSource.TargetCondition)
            {
                weapon.battleMan.QueueTargetScaledDamage(
                    normalDamage,
                    criticalDamage,
                    targetCondition,
                    normalScaling,
                    criticalScaling,
                    weapon.level,
                    targeting,
                    distribution
                );

                return;
            }

            int sourceValue =
                GetSourceValue(weapon);

            int calculatedNormalDamage =
                Mathf.RoundToInt(
                    normalDamage +
                    sourceValue * normalScaling
                );

            int calculatedCriticalDamage =
                Mathf.RoundToInt(
                    criticalDamage +
                    sourceValue * criticalScaling
                );

            weapon.battleMan.QueueDamage(
                calculatedNormalDamage * weapon.level,
                calculatedCriticalDamage * weapon.level,
                new List<Conditions>(),
                targeting,
                distribution
            );
        }

        private int GetSourceValue(MergeWeapon weapon)
        {
            switch (valueSource)
            {
                case DamageValueSource.CurrentArmor:
                    return weapon.battleMan
                        .playerManager.currentArmor;

                case DamageValueSource.CurrentHealth:
                    return weapon.battleMan
                        .playerManager.currentHealth;

                case DamageValueSource.MissingHealth:
                    return weapon.battleMan
                        .playerManager.playerHealth -
                           weapon.battleMan
                        .playerManager.currentHealth;

                case DamageValueSource.HandSize:
                    return weapon.handMan.cardsInHand.Count;

                default:
                    return 0;
            }
        }
    }
}