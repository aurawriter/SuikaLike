using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    [CreateAssetMenu(fileName = "New Damage Card", menuName = "Damage Card")]
    public class DamageCard : Card
    {
        public int normalDamage;
        public int criticalDamage;
        public override void Awake()
        {
            DamageWeapon mergeSpell = spellPrefab.GetComponent<DamageWeapon>();
            mergeSpell.level = level;
            mergeSpell.weaponType = cardType;
            mergeSpell.normalDamage = normalDamage;
            mergeSpell.criticalDamage = criticalDamage;
        }
    }
}

