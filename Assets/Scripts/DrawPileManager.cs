using System.Collections;
using System.Collections.Generic;
using MergeMage;
using TMPro;
using UnityEngine;

public class DrawPileManager : MonoBehaviour
{
    public List<Card> drawPile = new List<Card>();


    public int startingHandSize = 3;

    private int currentIndex = 0;
    public int maxHandSize;
    public int currentHandSize;
    private HandManager handManager;
    private DiscardManager discardManager;
    public TextMeshProUGUI drawPileCounter;

    void Start()
    {
        handManager = FindObjectOfType<HandManager>();
    }

    


    void Update()
    {
        if (handManager != null)
        {
            currentHandSize = handManager.cardsInHand.Count;
        }
    }

    public void MakeDrawPile(List<Card> cardsToAdd)
    {
        Debug.Log("adding cards");
        drawPile.Clear();
        currentIndex = 0;
        drawPile.AddRange(cardsToAdd);
        Utility.Shuffle(drawPile);
        UpdateDrawPileCount();
        
    }

    public void BattleSetup(int numberOfCardsToDraw, int setMaxHandSize)
    {
        Debug.Log("Battle setup");
        maxHandSize = setMaxHandSize;
        for (int i = 0; i < numberOfCardsToDraw; i++)
        {
            DrawCard(handManager);
        }
    }

    public void DrawCard(HandManager handManager)
    {
        Debug.Log("Trying to draw cards");
        if (drawPile.Count == 0)
        {
            Debug.Log("Refill from discard");
            RefillDeckFromDiscard();
            if (drawPile.Count == 0)
            {
                return;
            }
        }

        if (currentHandSize < maxHandSize)
        {
            Debug.Log("Current handsize is less than max HandSize");
            Card nextCard = drawPile[currentIndex];
            handManager.AddCardToHand(nextCard);
            drawPile.RemoveAt(currentIndex);
            UpdateDrawPileCount();
            if (drawPile.Count > 0 ) currentIndex = (currentIndex + 1) % drawPile.Count;
        }
    }

    public void DrawCardButton(HandManager handManager)
    {
        if (handManager == null || handManager.locked)
        {
            return;
        }
        if (drawPile.Count == 0)
        {
            RefillDeckFromDiscard();
            if (drawPile.Count == 0)
            {
                return;
            }
        }

        if (currentHandSize < maxHandSize)
        {
            Card nextCard = drawPile[currentIndex];
            handManager.AddCardToHand(nextCard);
            drawPile.RemoveAt(currentIndex);
            UpdateDrawPileCount();
            if (drawPile.Count > 0) currentIndex = (currentIndex + 1) % drawPile.Count;
            BattleManager battleManager = FindAnyObjectByType<BattleManager>();
            foreach(Enemy enemy in battleManager.enemies)
            {
                enemy.AdvanceTurn();
            }
        }

    }

    private void RefillDeckFromDiscard()
    {
        if(discardManager == null)
        {
            discardManager = FindObjectOfType<DiscardManager>();
        }
        if(discardManager != null && discardManager.discardCardsCount > 0)
        {
            drawPile = discardManager.PullAllFromDiscard();
            Utility.Shuffle(drawPile);
            currentIndex = 0;
        }
    }

    private void UpdateDrawPileCount()
    {
        Debug.Log("Draw pile count updated!");
        drawPileCounter.text = drawPile.Count.ToString();
    }
}
