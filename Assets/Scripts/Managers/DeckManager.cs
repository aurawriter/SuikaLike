using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MergeMage;
public class DeckManager : MonoBehaviour
{
    public List<Card> allCards = new List<Card>();
    public List<CardType> startingTypes = new List<CardType>();
    public List<CardType> gainedTypes = new List<CardType>();
    public int startingHandSize = 3;

    public int maxHandSize = 6;
    public int currentHandSize;
    private HandManager handManager;
    private DrawPileManager drawPileManager;
    public bool startBattleRun = true;
    public int removalsThisRun = 0;
    void Start()
    {
        int selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Deck[] decks = Resources.LoadAll<Deck>("Decks");
        //Load all card assets from the Resources folder

        Deck selectedDeck = decks[selectedCharacter];
        //Add the loaded cards to the allCards list
        allCards.AddRange(selectedDeck.cards);
        startingTypes.AddRange(selectedDeck.starterTypes);

    }
    void Awake()
    {
        if (drawPileManager == null)
        {
            drawPileManager = FindObjectOfType<DrawPileManager>();
        }
        if (handManager == null)
        {
            handManager = FindObjectOfType<HandManager>();
        }
    }
    public void FindCardManagers()
    {
        handManager = FindObjectOfType<HandManager>();
        drawPileManager = FindObjectOfType<DrawPileManager>();
    }
    void Update()
    {
        // Do not start battle setup in shop/camp scenes.
        if (!startBattleRun || FindAnyObjectByType<BattleManager>() == null)
            return;

        if (handManager == null || drawPileManager == null)
            FindCardManagers();

        if (handManager == null || drawPileManager == null)
            return;

        Debug.Log("start battle run");
        BattleSetup();
    }

    public void BattleSetup()
    {
        Debug.Log("Starting Battle Setup");
        handManager.BattleSetup(maxHandSize);
        allCards.RemoveAll(card => card == null);
        drawPileManager.MakeDrawPile(allCards);
        drawPileManager.BattleSetup(startingHandSize, maxHandSize);
        startBattleRun = false;
        Debug.Log("DeckManager battle set up over");    
    }
}