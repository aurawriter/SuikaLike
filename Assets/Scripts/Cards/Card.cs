using System;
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
        Light,
        Junk
    }
    public enum PriorityTarget
    {
        Close,
        Far,
        All,
        Random,
        RandomMultiple,
        LeastCurrentHealth,
        MostCurrentHealth,
        MostMaxHealth,
        MostDamage
    }
    public enum DamageTargeting
    {
        AllEnemies,
        OneEnemy
    }
    public enum DamageDistribution
    {
        PerTarget,
        SplitEvenly,
        SplitRandomly,
    }
    [CreateAssetMenu(fileName = "New Card", menuName = "Card")]
   
    public class Card : ScriptableObject
    {
        [Header ("Basic Card Information")]
        public GameObject spellPrefab;
        public string cardName;
        public List<CardType> cardType;
        public CardRarity rarity;
        public int level;
        [TextArea]
        public string effect;
        // May be useful if I want to make cards appear not in the reward pool but somewhere else
        public bool isRewardCard = true;
       [Header("Effect System")]
       [SerializeReference] public List<CardEffect> effects = new List<CardEffect>();
       
       
        public virtual void Awake()
        {
           
        }
    }

    
}