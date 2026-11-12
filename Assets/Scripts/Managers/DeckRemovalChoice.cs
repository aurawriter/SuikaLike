using UnityEngine;
using UnityEngine.UI;
using MergeMage;

public class DeckRemovalChoice : MonoBehaviour
{
    [SerializeField] private CardDisplay cardDisplay;
    [SerializeField] private Button chooseButton;

    private int deckIndex;
    private RewardManager rewardManager;
    
    public void Setup(Card card, int index, RewardManager manager)
    {
        deckIndex = index;
        rewardManager = manager;

        cardDisplay.cardData = card;
        cardDisplay.UpdateCardDisplay();

        chooseButton.onClick.RemoveAllListeners();
        chooseButton.onClick.AddListener(ChooseCard);
    }

    private void ChooseCard()
    {
        rewardManager.RemoveCardAt(deckIndex);
    }
}
