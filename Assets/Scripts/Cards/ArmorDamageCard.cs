using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    [CreateAssetMenu(fileName = "New Armor Damage Card", menuName = "Armor Damage Card")]
    public class ArmorDamageCard : DamageCard
    {
        DamageWeapon mergeSpell;
        PlayerManager playerManager;
        public override void Awake()
        {
            mergeSpell = spellPrefab.GetComponent<DamageWeapon>();
            mergeSpell.level = level;
            mergeSpell.weaponType = cardType;
        }
    }
}

