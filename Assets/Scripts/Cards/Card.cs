using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    public enum CardRarity
    {
        Basic,
        Common,
        Rare,
        Epic,
        Legendary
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
    [CreateAssetMenu(fileName = "New Card", menuName = "Card")]
   
    public class Card : ScriptableObject
    {
        public GameObject spellPrefab;
        public string cardName;
        public List<CardType> cardType;
        public CardRarity rarity;
        public int level;
        public string effect;
        // May be useful if I want to make cards appear not in the reward pool but somewhere else
        public bool isRewardCard = true;
       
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