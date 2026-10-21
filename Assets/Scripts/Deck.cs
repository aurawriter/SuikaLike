using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace MergeMage
{
    [CreateAssetMenu(fileName = "New Deck",menuName = "Deck")]
    public class Deck : ScriptableObject
    {
        public string deckName;
        public List<Card> cards;
        public string deckDescription;
        public List<CardType> starterTypes;
    }

}