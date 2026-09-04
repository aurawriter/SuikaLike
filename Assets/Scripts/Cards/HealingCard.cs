using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    [CreateAssetMenu(fileName = "New Heal Card", menuName = "Heal Card")]
    public class HealingCard : Card
    {
        public int normalHealing;
        public int criticalHealing;

        public override void Awake()
        {
            HealWeapon mergeSpell = spellPrefab.GetComponent<HealWeapon>();
            mergeSpell.weaponType = cardType;
            mergeSpell.level = level;
            mergeSpell.normalHealing = normalHealing;
            mergeSpell.criticalHealing = criticalHealing;
           
        }
    }
}

