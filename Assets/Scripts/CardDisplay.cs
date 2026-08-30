using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MergeMage;
public class CardDisplay : MonoBehaviour
{
    public Card cardData;
    public Image cardImage;
    public TMP_Text nameText;
    public TMP_Text damageText;
    public TMP_Text critDamageText;
    public TMP_Text levelText;
    public Image[] typeImages;
    public Image damageImage;
    public Image critDamageImage;

    private Color[] typeColors =
    {
        new Color(1f,0.5f,1f), //Arcane
        new Color(1f,0.5f,0f), //Fire
        Color.cyan, //Frost
        Color.magenta, //Shock
        Color.gray, //Shadow
        new Color(0.65f,0.45f,0.40f), //Earth
        new Color(0f,0.5f,1f), //Water
        new Color(0f,1f,.5f), //Wind
        new Color(1f,1f,0f) //Light
    };
    public Sprite[] typeSymbols;
    public void UpdateCardDisplay()
    {
        //Update card image and damage images based on first card type
        cardImage.color = typeColors[(int)cardData.cardType[0]];
        damageImage.color = typeColors[(int)cardData.cardType[0]];
        critDamageImage.color = typeColors[(int)cardData.cardType[0]];
        nameText.text = cardData.cardName;
        levelText.text = cardData.level.ToString();
        damageText.text = cardData.normalDamage.ToString();
        critDamageText.text = cardData.criticalDamage.ToString();
        //update type images
        for (int i = 0; i < typeImages.Length; i++)
        {
            if (i < cardData.cardType.Count)
            {
                typeImages[i].gameObject.SetActive(true);
                typeImages[i].color = typeColors[(int)cardData.cardType[i]];
                typeImages[i].sprite = typeSymbols[(int)cardData.cardType[i]];
            }
            else
            {
                typeImages[i].gameObject.SetActive(false);
            }
        }
    }
}
