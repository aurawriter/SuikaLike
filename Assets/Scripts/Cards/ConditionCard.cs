using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    [CreateAssetMenu(fileName = "New Condition Card", menuName = "Condition Card")]
    public class ConditionCard : DamageCard
    {
        public List<Conditions> conditions;
        DamageWeapon mergeSpell;
        public override void Awake()
        {
            mergeSpell = spellPrefab.GetComponent<DamageWeapon>();
            mergeSpell.level = level;
            mergeSpell.weaponType = cardType;
            mergeSpell.normalDamage = normalDamage;
            mergeSpell.criticalDamage = criticalDamage;
            mergeSpell.conditions = conditions;
        }
    }
}

