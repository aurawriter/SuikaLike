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
    public TMP_Text healingText;
    public TMP_Text critHealingText;
    public TMP_Text levelText;
    public TMP_Text cardEffect;
    public Image[] typeImages;
    public Image damageImage;
    public Image critDamageImage;
    public Image healingImage;
    public Image critHealingImage;
    public TMP_Text armorText;
    public TMP_Text critArmorText;
    public Image armorImage;
    public Image critArmorImage;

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
        if (cardData == null)
        {
            Debug.LogError("CardDisplay has no card data.", this);
            return;
        }

        if (cardData.cardType == null || cardData.cardType.Count == 0)
        {
            Debug.LogError($"Card '{cardData.cardName}' has no card type configured.", cardData);
            return;
        }

        //Update card image and damage images based on first card type
        cardImage.color = typeColors[(int)cardData.cardType[0]];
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
        //Update the level text
        nameText.text = cardData.cardName;
        levelText.text = cardData.level.ToString();
        cardEffect.text = cardData.effect;
        //update the card based on what it does now:
        if (cardData is DamageCard damageCard)
        {
            if(cardData is ArmorDamageCard armorDamageCard)
            {
                UpdateArmorDamageCardDisplay(armorDamageCard);
            }
            else  UpdateDamageCardDisplay(damageCard);
        }
        if (cardData is HealingCard healingCard)
        {
            UpdateHealingCardDisplay(healingCard);
        }
        if (cardData is ArmorCard armorCard)
        {
            UpdateArmorCardDisplay(armorCard); 
        }
    }
    public void UpdateDamageCardDisplay(DamageCard damageCard)
    {

        damageImage.gameObject.SetActive(true);
        critDamageImage.gameObject.SetActive(true);
        damageText.gameObject.SetActive(true);
        critDamageText.gameObject.SetActive(true);

        damageImage.color = typeColors[(int)cardData.cardType[0]];
        critDamageImage.color = typeColors[(int)cardData.cardType[0]];
        damageText.text = damageCard.normalDamage.ToString();
        critDamageText.text = damageCard.criticalDamage.ToString();
    }

    public void UpdateArmorDamageCardDisplay(DamageCard damageCard)
    {

        damageImage.gameObject.SetActive(true);
        critDamageImage.gameObject.SetActive(true);
        damageText.gameObject.SetActive(true);
        critDamageText.gameObject.SetActive(true);

        damageImage.color = typeColors[(int)cardData.cardType[0]];
        critDamageImage.color = typeColors[(int)cardData.cardType[0]];
        PlayerManager playerManager = FindObjectOfType<PlayerManager>();
        damageText.text = playerManager.currentArmor.ToString();
        int criticalDamage = (int)(playerManager.currentArmor * 1.5);
        critDamageText.text = criticalDamage.ToString();
    }

    public void UpdateHealingCardDisplay(HealingCard healingCard)
    {

        healingImage.gameObject.SetActive(true);
        critHealingImage.gameObject.SetActive(true);
        healingText.gameObject.SetActive(true);
        critHealingText.gameObject.SetActive(true);


        healingImage.color = typeColors[(int)cardData.cardType[0]];
        critHealingImage.color = typeColors[(int)cardData.cardType[0]];
        healingText.text = healingCard.normalHealing.ToString();
        critHealingText.text = healingCard.criticalHealing.ToString();
    }

    public void UpdateArmorCardDisplay(ArmorCard armorCard)
    {
        armorImage.gameObject.SetActive(true);
        armorText.gameObject.SetActive(true);
        critArmorText.gameObject.SetActive(true);
        critArmorImage.gameObject.SetActive(true);

        armorImage.color = typeColors[(int)cardData.cardType[0]];
        critArmorImage.color = typeColors[(int)cardData.cardType[0]];
        int totalArmor = armorCard.normalArmor + armorCard.temporaryNormalArmor;
        int totalCritArmor = armorCard.criticalArmor + armorCard.temporaryCriticalArmor;
        if (armorCard.temporaryNormalArmor > 0)
        { 
            armorText.color = Color.cyan;
            critArmorText.color = Color.cyan;
        }
        armorText.text = totalArmor.ToString();
        critArmorText.text = totalCritArmor.ToString();
    }
}
