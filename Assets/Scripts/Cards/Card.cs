using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    public enum CardType
    {
        Arcane, // Basic Spells
        Fire, // Weaken, more dmg done
        Frost, // Slow(give turns)
        Shock, // Dmg Reduction
        Shadow, // Double edge Sword
        Earth, // Armor 
        Water, // Shuffle Enemies
        Wind, // Shuffle orbs?
        Light // Healing
    }
    [CreateAssetMenu(fileName = "New Card", menuName = "Card")]
   
    public class Card : ScriptableObject
    {
        public GameObject spellPrefab;
        public string cardName;
        public List<CardType> cardType;
        public int level;
        public string effect;

       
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
        public virtual void Awake()
        {
           
        }
    }
}
