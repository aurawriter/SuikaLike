using UnityEngine;
using UnityEngine.UI;
using MergeMage;
using TMPro;

public class RewardChoice : MonoBehaviour
{
    [SerializeField] private CardDisplay cardDisplay;
    [SerializeField] private Button chooseButton;
    [SerializeField] private TMP_Text priceText;

    private Card card;
    private RewardManager rewardManager;
    private bool shopMode;

    public void Setup(Card cardData, RewardManager manager,bool isShop, int price)
    {
        card = cardData;
        rewardManager = manager;
        shopMode = isShop;

        cardDisplay.cardData = card;
        cardDisplay.UpdateCardDisplay();

        if (priceText != null)
            priceText.text = shopMode ? price + "Gold" : "";

        chooseButton.onClick.RemoveAllListeners();
        chooseButton.onClick.AddListener(ChooseCard);
        chooseButton.interactable = true;
    }

    private void ChooseCard()
    {
        if (shopMode)
        {
            rewardManager.PurchaseCard(card, this);
            return;
        }
        rewardManager.SelectReward(card);
        rewardManager.gameObject.SetActive(false);
    }

    public void SetPurchased()
    {
        chooseButton.interactable = false;
        if (priceText != null)
            priceText.text = "Purchased";
    }
}
