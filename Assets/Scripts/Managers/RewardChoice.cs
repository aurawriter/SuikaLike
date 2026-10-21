using UnityEngine;
using UnityEngine.UI;
using MergeMage;

public class RewardChoice : MonoBehaviour
{
    [SerializeField] private CardDisplay cardDisplay;
    [SerializeField] private Button chooseButton;

    private Card card;
    private RewardManager rewardManager;

    public void Setup(Card cardData, RewardManager manager)
    {
        card = cardData;
        rewardManager = manager;

        cardDisplay.cardData = card;
        cardDisplay.UpdateCardDisplay();

        chooseButton.onClick.RemoveAllListeners();
        chooseButton.onClick.AddListener(ChooseCard);
    }

    private void ChooseCard()
    {
        rewardManager.SelectReward(card);
        rewardManager.gameObject.SetActive(false);
    }
}
