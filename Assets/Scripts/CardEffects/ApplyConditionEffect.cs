using System;
using System.Collections.Generic;

namespace MergeMage
{
    public enum ConditionTarget
    {
        Self,
        AllEnemies,
        OneEnemy
    }

    [Serializable]
    public class ApplyConditionEffect : CardEffect
    {
        public List<ConditionApplication> conditions =
            new List<ConditionApplication>();

        public ConditionTarget target =
            ConditionTarget.AllEnemies;

        public override void Execute(MergeWeapon weapon)
        {
            weapon.battleMan.QueueConditions(
                new List<ConditionApplication>(conditions),
                target,
                weapon.level
            );
        }
    }
}