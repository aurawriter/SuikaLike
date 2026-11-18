using System;
using UnityEngine;
namespace MergeMage
{
    [Serializable]
    public class GainArmorEffect : CardEffect
    {
        public int normalArmor;
        public int criticalArmor;

        public int temporaryNormalArmor;
        public int temporaryCriticalArmor;

       public override void Execute(MergeWeapon weapon)
        {
            Debug.Log(
                $"GainArmorEffect: normal={normalArmor}, " +
                $"critical={criticalArmor}, " +
                $"temporaryNormal={temporaryNormalArmor}, " +
                $"temporaryCritical={temporaryCriticalArmor}, " +
                $"level={weapon.level}"
            );

            weapon.battleMan.normalArmor +=
                normalArmor * weapon.level;

            weapon.battleMan.criticalArmor +=
                criticalArmor * weapon.level;

            weapon.battleMan.temporaryNormalArmor +=
                temporaryNormalArmor * weapon.level;

            weapon.battleMan.temporaryCriticalArmor +=
                temporaryCriticalArmor * weapon.level;
        }
    }
}