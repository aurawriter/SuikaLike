using System;
using UnityEngine;

namespace MergeMage
{
    [Serializable]
    public class DrawCardsEffect : CardEffect
    {
        public int amount = 1;
        public override void Execute(MergeWeapon weapon)
        {
            if (weapon.drawPileMan == null)
            {
                Debug.LogError("DrawCardsEffect could not find DrawPileManager.");
                return;
            }
            if (weapon.handMan == null)
            {
                Debug.LogError("DrawCardsEffect could not find HandManager.");
                return;
            }
            int cardsToDraw = amount * weapon.level;

            for (int i = 0; i < cardsToDraw; i++)
            {
                if (weapon.handMan.cardsInHand.Count >= weapon.handMan.maxHandSize)
                {
                    break;
                }

                weapon.drawPileMan.currentHandSize = weapon.handMan.cardsInHand.Count;
                weapon.drawPileMan.DrawCard(weapon.handMan);
            }

        }
    }
}