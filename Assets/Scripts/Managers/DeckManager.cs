using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MergeMage;
public class DeckManager : MonoBehaviour
{
    public List<Card> allCards = new List<Card>();

    public int startingHandSize = 3;

    public int maxHandSize = 6;
    public int currentHandSize;
    private HandManager handManager;
    private DrawPileManager drawPileManager;
    public bool startBattleRun = true;
    void Start()
    {
        int selectedCharacter = PlayerPrefs.GetInt("selectedCharacter");
        Deck[] decks = Resources.LoadAll<Deck>("Decks");
        //Load all card assets from the Resources folder
        
        //Add the loaded cards to the allCards list
        allCards.AddRange(decks[selectedCharacter].cards);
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
        if (startBattleRun)
        {
            Debug.Log("start battle run");
            BattleSetup();
        }
    }

    public void BattleSetup()
    {
        Debug.Log("Starting Battle Setup");
        handManager.BattleSetup(maxHandSize);
        drawPileManager.MakeDrawPile(allCards);
        drawPileManager.BattleSetup(startingHandSize, maxHandSize);
        startBattleRun = false;
        Debug.Log("DeckManager battle set up over");    
    }
}