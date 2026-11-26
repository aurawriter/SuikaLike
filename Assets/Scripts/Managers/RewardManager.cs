using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MergeMage;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UI;

public class RewardManager : MonoBehaviour
{

    [Header("Reward Pools")]
    //New Copy of a card already in the player's deck
    public List<Card> CopyRewardPool;
    //New eligible spell of types present in the player's deck
    public List<Card> RelevantRewardPool;
    //New eligible spell of types not necessarily present in the player's deck
    public List<Card> IrrelevantRewardPool;
    

    [Header("Shared UI")]
    [SerializeField] private GameObject rewardChoicePrefab;
    [SerializeField] private Transform rewardContainer;

    [Header("Mode")]
    [SerializeField] private bool shopMode;
    [SerializeField] private int rewardCount = 3;
    [SerializeField] private int shopCardCount = 5;

    [Header("Shop Layout")]
    [SerializeField] private Transform shopRow1Container;
    [SerializeField] private Transform shopRow2Container;
    [SerializeField] private Button removeCardButton;
    [SerializeField] private TMP_Text removeCardPriceText;

    [Header("Removal screen")]
    [SerializeField] private GameObject removalPanel;
    [SerializeField] private Transform removalContainer;
    [SerializeField] private GameObject removalChoicePrefab;
    [SerializeField] private Button cancelRemovalButton;
    [Header("Shop prices by rarity")]
    [SerializeField] private int basicPrice = 15;
    [SerializeField] private int commonPrice = 20;
    [SerializeField] private int rarePrice = 30;
    [SerializeField] private int epicPrice = 45;
    [SerializeField] private int legendaryPrice = 65;

    [SerializeField] private CanvasGroup shopCanvasGroup;
    private List<Card> allCardsInGame;
    public List<Card> offeredRewards = new List<Card>();
    private readonly Dictionary<Card, int> shopPrices = new Dictionary<Card, int>();
    private readonly HashSet<Card> purchasedShopCards = new HashSet<Card>();

    public DeckManager deckManager;
    public GameManager gameManager;
    private PlayerManager playerManager;
    private bool rewardsGenerated;
    private bool rewardClaimed;

    public bool IsShopMode => shopMode;
    private void Awake()
    {
        allCardsInGame = Resources.LoadAll<Card>("Cards").ToList();
    }
    private void Start()
    {
        ResolveManagers();
    }

    private void OnEnable()
    {
        ResolveManagers();
        if (deckManager == null || rewardsGenerated)
            return;

        ShowRewards();
    }

    private void ResolveManagers()
    {
        if (GameManager.Instance != null)
        {
            deckManager = GameManager.Instance.DeckManager;
            playerManager = GameManager.Instance.PlayerManager;
        }
        if (deckManager == null)
        {
            deckManager = FindAnyObjectByType<DeckManager>();
        }
        if (playerManager == null)
        {
            playerManager = FindAnyObjectByType<PlayerManager>();
        }

        if (playerManager != null)
        {
            playerManager.FindHealthBar();
            playerManager.FindArmorBar();
            playerManager.FindGoldCounter();
        }

        if (deckManager == null)
        {
            Debug.LogError("RewardManager: DeckManager not found in the scene.");
        }
        if (shopMode && playerManager == null)
        {
            Debug.LogError("RewardManager: PlayerManager not found in the scene.");
        }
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
        shopPrices.Clear();
        purchasedShopCards.Clear();

        BuildCopyRewardPool();
        BuildRelevantRewardPool();
        BuildIrrelevantRewardPool();

        int numberToGenerate = shopMode ? shopCardCount : rewardCount;
        HashSet<Card> alreadyChosen = new HashSet<Card>();

        AddRandomCardFromPool(CopyRewardPool, alreadyChosen);
        AddRandomCardFromPool(RelevantRewardPool, alreadyChosen);
        AddRandomCardFromPool(IrrelevantRewardPool, alreadyChosen);

        List<Card> fallbackPool = new List<Card>();
        fallbackPool.AddRange(CopyRewardPool);
        fallbackPool.AddRange(RelevantRewardPool);
        fallbackPool.AddRange(IrrelevantRewardPool);

        while (offeredRewards.Count < numberToGenerate)
        {
            List<Card> remainingCards = fallbackPool
                .Where(card => !alreadyChosen.Contains(card))
                .ToList();
            if (remainingCards.Count == 0)
                break;

            AddRandomCardFromPool(remainingCards, alreadyChosen);
        }

        if (shopMode)
        {
            foreach (Card card in offeredRewards)
                shopPrices[card] = GetCardPrice(card);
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
    public void ShowRewards()
    {
        if (deckManager == null || rewardsGenerated)
            return;

        // Set this before touching the UI. OnEnable can be called again while
        // the result/shop UI is being activated or animated.
        rewardsGenerated = true;

        if (shopMode)
            ClearShopRows();
        else
            ClearContainer(rewardContainer);

        GenerateRewards();

        for (int i = 0; i < offeredRewards.Count(); i++)
        {
            Card card = offeredRewards[i];
            Transform parent;
            if (shopMode)
                parent = i < 3 ? shopRow1Container : shopRow2Container;
            else
                parent = rewardContainer;
            if (parent == null)
            { 
                Debug.LogError("RewardManager: Parent container is null for reward display.");
                continue;
            }
            GameObject rewardObject = Instantiate(rewardChoicePrefab, parent);
            RewardChoice choice = rewardObject.GetComponent<RewardChoice>();
            if (shopMode)
                choice.Setup(card, this, true, shopPrices[card]);
            else
                choice.Setup(card, this, false, 0);
        }
        if (shopMode)
            SetupRemovalButton();
    }
    private Transform GetOfferParent(int index)
    {
        if (!shopMode)
            return rewardContainer;
        return index <3 ? shopRow1Container : shopRow2Container;
    }
    private void ClearShopRows()
    {
        ClearContainer(shopRow1Container);
        if (shopRow2Container == null)
            return;
        foreach (Transform child in shopRow2Container)
        {
            if (removeCardButton != null && child == removeCardButton.transform)
                continue;
            Destroy(child.gameObject);
        }
    }

    private void ClearContainer(Transform container)
    {
        if (container == null)
            return;
        foreach (Transform child in container)
            Destroy(child.gameObject);
    }
    private void SetupRemovalButton()
    {
        if (removeCardButton == null)
            return;
        //The button already exists in Row2, so move it 
        //So its after the other spell offers
        removeCardButton.transform.SetAsLastSibling();
        removeCardButton.onClick.RemoveAllListeners();
        removeCardButton.onClick.AddListener(BeginRemovalSelection);
        removeCardButton.interactable = true;

        if (removeCardPriceText != null)
            removeCardPriceText.text = GetRemovalCost().ToString();
    }
    public int GetCardPrice(Card card)
    {
        switch (card.rarity)
        {
            case CardRarity.Basic:
                return basicPrice;
            case CardRarity.Common:
                return commonPrice;
            case CardRarity.Rare:
                return rarePrice;
            case CardRarity.Epic:
                return epicPrice;
            case CardRarity.Legendary:
                return legendaryPrice;
            default:
                Debug.LogWarning("Unknown card rarity: " + card.rarity);
                return commonPrice;
        }
    }
    public void SelectReward(Card selectedCard)
    {
        if (shopMode || rewardClaimed || !offeredRewards.Contains(selectedCard))
            return;

        rewardClaimed = true;
        AddRewardCopies(selectedCard);
        foreach (Button button in rewardContainer.GetComponentsInChildren<Button>())
        {
            button.interactable = false;
        }
    }
    public void PurchaseCard(Card selectedCard, RewardChoice choice)
    {
        if (!shopMode || purchasedShopCards.Contains(selectedCard))
            return;
        if (!shopPrices.TryGetValue(selectedCard, out int price))
            return;
        if (!playerManager.TrySpendGold(price))
            return;

        AddRewardCopies(selectedCard);
        purchasedShopCards.Add(selectedCard);
        choice.SetPurchased();
    }
    private void AddRewardCopies(Card card)
    {
        int copiesToAdd = GetRewardCopies(card);

        for (int i = 0; i < copiesToAdd; i++)
        {
            deckManager.allCards.Add(card);
        }

        Debug.Log(
            $"Added {copiesToAdd} copy/copies of " +
            $"{card.cardName} level {card.level}."
        );
    }

    private int GetRewardCopies(Card card)
    {
        //Copy rewards one additional copy
        if (isInDeck(card))
        {
            return 1;
        }
        return card.rarity < CardRarity.Epic ? 2 : 1;
    }

    public int GetRemovalCost()
    {
        return deckManager.removalsThisRun * 5 + 15;
    }

    public void BeginRemovalSelection()
    {
        
        if (!shopMode || removalPanel == null || removalContainer == null)
            return;
        if (playerManager.currentGold < GetRemovalCost())
            return;

        ClearContainer(removalContainer);

        for (int i = 0; i < deckManager.allCards.Count; i++)
        {
            GameObject cardObject = Instantiate(removalChoicePrefab, removalContainer);
            DeckRemovalChoice choice = cardObject.GetComponent<DeckRemovalChoice>();
            choice.Setup(deckManager.allCards[i], i, this);
        }

        SetShopVisible(false);
        removalPanel.SetActive(true);

        if (cancelRemovalButton != null)
        {
            cancelRemovalButton.onClick.RemoveAllListeners();
            cancelRemovalButton.onClick.AddListener(CancelRemovalSelection);
        }
    }
    public void RemoveCardAt(int deckIndex)
    {
        if (!shopMode || deckIndex < 0 || deckIndex >= deckManager.allCards.Count)
            return;

        int cost = GetRemovalCost();

        if (!playerManager.TrySpendGold(cost))
            return;

        Card removedCard = deckManager.allCards[deckIndex];
        deckManager.allCards.RemoveAt(deckIndex);
        deckManager.removalsThisRun++;

        Debug.Log($"Removed {removedCard.cardName} from the deck for {cost} gold.");
        CancelRemovalSelection();

        if(removeCardPriceText != null)
            removeCardPriceText.text = GetRemovalCost() + " Gold";
    }

    public void CancelRemovalSelection()
    {
        if (removalPanel != null)
            SetShopVisible(true);
            removalPanel.SetActive(false);
        ClearContainer(removalContainer); 
    }
    private void SetShopVisible(bool visible)
    {
        if (shopCanvasGroup == null)
            return;
        shopCanvasGroup.alpha = visible ? 1f : 0f;
        shopCanvasGroup.interactable = visible;
        shopCanvasGroup.blocksRaycasts = visible;
    }
}
