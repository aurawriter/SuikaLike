using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    [CreateAssetMenu(fileName = "New Card", menuName = "Card")]
   
    public class Card : ScriptableObject
    {
        public GameObject spellPrefab;
        public string cardName;
        public List<CardType> cardType;
        public int level;
        public int normalDamage;
        public int criticalDamage;
        public int normalHealing;
        public int criticalHealing;
        public int normalArmor;
        public int criticalArmor;
        public int selfDamage;
        public List<DamageType> damageType;

        public enum DamageType
        {
            Damage,
            Heal,
            Armor,
            Lifesteal,
            SelfDamage
        }
        public enum CardType
        {
            Arcane,
            Fire,
            Frost,
            Shock,
            Shadow,
            Earth,
            Water,
            Wind,
            Light
        }
        //If I implement more than one enemy on screen at a time, a potential way to do targeting is by card.
        /*public enum PriorityTarget
        {
            Close,
            Far,
            LeastCurrentHealth,
            MostCurrentHealth,
            MostMaxHealth,
            MostDamage,
        }*/
        public void Awake()
        {
            MergeWeapon mergeSpell = spellPrefab.GetComponent<MergeWeapon>();
            mergeSpell.level = level;
            mergeSpell.normalDamage = normalDamage;
            mergeSpell.criticalDamage = criticalDamage;
        }
    }
}