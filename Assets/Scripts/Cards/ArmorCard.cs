using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{


    [CreateAssetMenu(fileName = "New Armor Card", menuName = "Armor Card")]
    public class ArmorCard : Card
    {
        public int normalArmor;
        public int criticalArmor;
        public int temporaryNormalArmor;
        public int temporaryCriticalArmor;
        public override void Awake()
        {
            ArmorWeapon mergeSpell = spellPrefab.GetComponent<ArmorWeapon>();
            mergeSpell.weaponType = cardType;
            mergeSpell.level = level;
            mergeSpell.normalArmor = normalArmor;
            mergeSpell.criticalArmor = criticalArmor;
            mergeSpell.temporaryNormalArmor = temporaryNormalArmor;
            mergeSpell.temporaryCriticalArmor = temporaryCriticalArmor;

        }
    }
}

