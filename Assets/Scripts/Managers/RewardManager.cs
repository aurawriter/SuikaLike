using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MergeMage;
using Unity.VisualScripting;
using UnityEngine.UI;

public class RewardManager : MonoBehaviour
{
    //New Copy of a card already in the player's deck
    public List<Card> CopyRewardPool;
    //New eligible spell of types present in the player's deck
    public List<Card> RelevantRewardPool;
    //New eligible spell of types not necessarily present in the player's deck
    public List<Card> IrrelevantRewardPool;
    List<Card> allCardsInGame;
    [SerializeField] private GameObject rewardChoicePrefab;
    [SerializeField] private Transform rewardContainer;
    private bool rewardsGenerated = false; 
    

    public List<Card> offeredRewards = new List<Card>();
    [SerializeField] private int rewardCount = 3;
    public DeckManager deckManager;
    public GameManager gameManager;
    private bool rewardClaimed = false;
    private void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("No GameManager instance exists in the battle scene.");
            return;
        }

        deckManager = GameManager.Instance.DeckManager;

        if (deckManager == null)
        {
            Debug.LogError("GameManager exists, but its DeckManager reference is null.");
        }
        else
        {
            Debug.Log("RewardManager found DeckManager.");
        }
    }

    private void Awake()
    {
        allCardsInGame = Resources.LoadAll<Card>("Cards").ToList();
    }
    public List<Card> BuildCopyRewardPool()
    {
        CopyRewardPool = allCardsInGame
            .Where(card => isInDeck(card))
            .ToList();
        return CopyRewardPool;
    }
    public List<Card> BuildRelevantRewardPool()
    {
        RelevantRewardPool = allCardsInGame
            .Where(card => IsEligible(card))
            .Where(card => SharesTypeWithDeck(card))
            .ToList();
        return RelevantRewardPool;
    }
    public List<Card> BuildIrrelevantRewardPool()
    {
        IrrelevantRewardPool = allCardsInGame
            .Where(card => IsEligible(card))
            .ToList();
        return IrrelevantRewardPool;
    }

    private bool isInDeck(Card card)
    {
        //Return true if any cards in the deck match the card
        return deckManager.allCards.Contains(card);
    }

    private bool IsEligible(Card card)
    {
        bool isStarterType = card.cardType.Any(type =>
        deckManager.startingTypes.Contains(type));

        bool isGainedType = card.cardType.Any(type =>
        deckManager.gainedTypes.Contains(type));

        bool isBelowEpic = card.rarity < CardRarity.Epic;
        bool isBelowLegendary = card.rarity < CardRarity.Legendary;

        bool meetsTypeandRarityRules = isStarterType ||
        (isGainedType && isBelowLegendary) ||
        isBelowEpic;

        return meetsTypeandRarityRules;

    }
    private bool SharesTypeWithDeck(Card card)
    {
        return card.cardType.Any(cardType =>
            deckManager.allCards.Any(deckCard =>
                deckCard.cardType.Contains(cardType)
            )
        );
    }

    public void GenerateRewards()
    {
        rewardClaimed = false;
        offeredRewards.Clear();

        BuildCopyRewardPool();
        BuildRelevantRewardPool();
        BuildIrrelevantRewardPool();

        HashSet<Card> alreadyChosen = new HashSet<Card>();

        AddRandomCardFromPool(CopyRewardPool, alreadyChosen);
        AddRandomCardFromPool(RelevantRewardPool, alreadyChosen);
        AddRandomCardFromPool(IrrelevantRewardPool, alreadyChosen);

        List<Card> fallbackPool = new List<Card>();
        fallbackPool.AddRange(CopyRewardPool);
        fallbackPool.AddRange(RelevantRewardPool);
        fallbackPool.AddRange(IrrelevantRewardPool);

        while (offeredRewards.Count < rewardCount)
        {
            List<Card> remainingCards = fallbackPool
                .Where(card => !alreadyChosen.Contains(card))
                .ToList();
            if (remainingCards.Count == 0)
                break;
            AddRandomCardFromPool(remainingCards, alreadyChosen);
        }
    }

    private void AddRandomCardFromPool(List <Card> pool, HashSet<Card> alreadyChosen)
    {
        List<Card> availableCards = pool
            .Where(card => !alreadyChosen.Contains(card))
            .ToList();

        if (availableCards.Count == 0)
            return;
        Card chosenCard =
            availableCards[Random.Range(0, availableCards.Count)];
        offeredRewards.Add(chosenCard);
        alreadyChosen.Add(chosenCard);
    }

    public void SelectReward(Card selectedCard)
    {
        if (rewardClaimed)
            return;

        if (!offeredRewards.Contains(selectedCard))
            return;

        rewardClaimed = true;

        int copiesToAdd = GetRewardCopies(selectedCard);

        for (int i = 0; i < copiesToAdd; i++)
        {
            deckManager.allCards.Add(selectedCard);
        }

        Debug.Log(
            $"Added {copiesToAdd} copy/copies of " + 
            $"{selectedCard.cardName} level {selectedCard.level}."
        );

        foreach (Button button in rewardContainer.GetComponentsInChildren<Button>())
        {
            button.interactable = false;
        }
    }

    private int GetRewardCopies(Card card)
    {
        //Copy rewards one additional copy
        if (isInDeck(card))
        {
            return 1;
        }
        if(card.rarity < CardRarity.Epic)
        {
            return 2;
        }
        return 1;
    }
    private void OnEnable()
    {
        if (deckManager == null && GameManager.Instance != null)
        {
            deckManager = GameManager.Instance.DeckManager;
        }

        if (deckManager == null)
        {
            deckManager = FindObjectOfType<DeckManager>();
        }

        if (deckManager == null)
        {
            Debug.LogError("RewardManager could not find DeckManager.");
            return;
        }

        if (!rewardsGenerated)
        {
            ShowRewards();
            rewardsGenerated = true;
        }
    }

    public void ShowRewards()
    {
        rewardClaimed = false;

        foreach( Transform child in rewardContainer)
        {
            Destroy(child.gameObject);
        }
        GenerateRewards();

        foreach (Card card in offeredRewards)
        {
            GameObject rewardObject =
                Instantiate(rewardChoicePrefab, rewardContainer);

            RewardChoice choice =
                rewardObject.GetComponent<RewardChoice>();
            choice.Setup(card, this);
        }
    }
}
