using System;

namespace MergeMage
{
    [Serializable]
    public class DamageSelfEffect : CardEffect
    {
        public int normalDamage;
        public int criticalDamage;

        public override void Execute(MergeWeapon weapon)
        {
            weapon.battleMan.QueueSelfDamage(
                normalDamage * weapon.level,
                criticalDamage * weapon.level
            );
        }
    }
}