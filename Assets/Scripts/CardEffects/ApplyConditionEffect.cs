using System;
using System.Collections.Generic;

namespace MergeMage
{
    [Serializable]
    public class ApplyConditionEffect : CardEffect
    {
        public List<Conditions> conditions =
            new List<Conditions>();

        public DamageTargeting targeting =
            DamageTargeting.AllEnemies;

        public override void Execute(MergeWeapon weapon)
        {
            weapon.battleMan.QueueDamage(
                0,
                0,
                new List<Conditions>(conditions),
                targeting,
                DamageDistribution.PerTarget
            );
        }
    }
}