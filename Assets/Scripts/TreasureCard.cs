using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TreasureCard : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private Button chooseButton;

    public void Setup(DeckManager.TreasureBuff buff, TreasureManager manager, string title, string description)
    {
        titleText.text = title;
        descriptionText.text = description;
        chooseButton.onClick.RemoveAllListeners();
        chooseButton.onClick.AddListener(() => manager.ChooseBuff(buff));
    }
}
