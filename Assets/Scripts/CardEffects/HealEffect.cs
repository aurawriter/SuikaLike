using System;

namespace MergeMage
{
    [Serializable]
    public class HealEffect : CardEffect
    {
        public int normalHealing;
        public int criticalHealing;

        public override void Execute(MergeWeapon weapon)
        {
            weapon.battleMan.normalHealing +=
                normalHealing * weapon.level;

            weapon.battleMan.criticalHealing +=
                criticalHealing * weapon.level;
        }
    }
}