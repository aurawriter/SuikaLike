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
        new Color(1f, 0.5f, 1f),
        new Color(1f, 0.5f, 0f),
        Color.cyan,
        Color.magenta,
        Color.gray,
        new Color(0.65f, 0.45f, 0.40f),
        new Color(0f, 0.5f, 1f),
        new Color(0f, 1f, 0.5f),
        Color.yellow
    };

    public Sprite[] typeSymbols;

    public void UpdateCardDisplay()
    {
        if (cardData == null)
        {
            Debug.LogError("CardDisplay has no card data.", this);
            return;
        }

        if (cardData.cardType == null ||
            cardData.cardType.Count == 0)
        {
            Debug.LogError(
                $"Card '{cardData.cardName}' has no card type.",
                cardData
            );

            return;
        }

        ResetEffectDisplay();

        nameText.text = cardData.cardName;
        levelText.text = cardData.level.ToString();
        cardEffect.text = cardData.effect;

        Color cardColor =
            typeColors[(int)cardData.cardType[0]];

        cardImage.color = cardColor;

        for (int i = 0; i < typeImages.Length; i++)
        {
            if (i < cardData.cardType.Count)
            {
                typeImages[i].gameObject.SetActive(true);
                typeImages[i].color =
                    typeColors[(int)cardData.cardType[i]];

                typeImages[i].sprite =
                    typeSymbols[(int)cardData.cardType[i]];
            }
            else
            {
                typeImages[i].gameObject.SetActive(false);
            }
        }

        int normalDamage = 0;
        int criticalDamage = 0;

        int normalArmor = 0;
        int criticalArmor = 0;

        int temporaryNormalArmor = 0;
        int temporaryCriticalArmor = 0;

        int normalHealing = 0;
        int criticalHealing = 0;

        if (cardData.effects != null)
        {
            foreach (CardEffect effect in cardData.effects)
            {
                if (effect is DealDamageEffect damageEffect)
                {
                    normalDamage +=
                        GetDamagePreview(damageEffect, false);

                    criticalDamage +=
                        GetDamagePreview(damageEffect, true);
                }
                else if (effect is GainArmorEffect armorEffect)
                {
                    normalArmor += armorEffect.normalArmor;
                    criticalArmor += armorEffect.criticalArmor;

                    temporaryNormalArmor +=
                        armorEffect.temporaryNormalArmor;

                    temporaryCriticalArmor +=
                        armorEffect.temporaryCriticalArmor;
                }
                else if (effect is HealEffect healEffect)
                {
                    normalHealing += healEffect.normalHealing;
                    criticalHealing += healEffect.criticalHealing;
                }
            }
        }

        if (normalDamage != 0 || criticalDamage != 0)
        {
            ShowDamage(
                normalDamage,
                criticalDamage,
                cardColor
            );
        }

        if (normalArmor != 0 ||
            criticalArmor != 0 ||
            temporaryNormalArmor != 0 ||
            temporaryCriticalArmor != 0)
        {
            ShowArmor(
                normalArmor,
                criticalArmor,
                temporaryNormalArmor,
                temporaryCriticalArmor,
                cardColor
            );
        }

        if (normalHealing != 0 || criticalHealing != 0)
        {
            ShowHealing(
                normalHealing,
                criticalHealing,
                cardColor
            );
        }
    }

    private void ResetEffectDisplay()
    {
        damageImage.gameObject.SetActive(false);
        critDamageImage.gameObject.SetActive(false);
        damageText.gameObject.SetActive(false);
        critDamageText.gameObject.SetActive(false);

        armorImage.gameObject.SetActive(false);
        critArmorImage.gameObject.SetActive(false);
        armorText.gameObject.SetActive(false);
        critArmorText.gameObject.SetActive(false);

        healingImage.gameObject.SetActive(false);
        critHealingImage.gameObject.SetActive(false);
        healingText.gameObject.SetActive(false);
        critHealingText.gameObject.SetActive(false);

        damageText.text = "";
        critDamageText.text = "";
        armorText.text = "";
        critArmorText.text = "";
        healingText.text = "";
        critHealingText.text = "";

        armorText.color = Color.white;
        critArmorText.color = Color.white;
    }

    private void ShowDamage(
        int normalDamage,
        int criticalDamage,
        Color color)
    {
        damageImage.gameObject.SetActive(true);
        critDamageImage.gameObject.SetActive(true);
        damageText.gameObject.SetActive(true);
        critDamageText.gameObject.SetActive(true);

        damageImage.color = color;
        critDamageImage.color = color;

        damageText.text = normalDamage.ToString();
        critDamageText.text = criticalDamage.ToString();
    }

    private void ShowArmor(
        int normalArmor,
        int criticalArmor,
        int temporaryNormalArmor,
        int temporaryCriticalArmor,
        Color color)
    {
        armorImage.gameObject.SetActive(true);
        critArmorImage.gameObject.SetActive(true);
        armorText.gameObject.SetActive(true);
        critArmorText.gameObject.SetActive(true);

        armorImage.color = color;
        critArmorImage.color = color;

        armorText.text =
            (normalArmor + temporaryNormalArmor).ToString();

        critArmorText.text =
            (criticalArmor + temporaryCriticalArmor).ToString();

        if (temporaryNormalArmor > 0 ||
            temporaryCriticalArmor > 0)
        {
            armorText.color = Color.cyan;
            critArmorText.color = Color.cyan;
        }
    }

    private void ShowHealing(
        int normalHealing,
        int criticalHealing,
        Color color)
    {
        healingImage.gameObject.SetActive(true);
        critHealingImage.gameObject.SetActive(true);
        healingText.gameObject.SetActive(true);
        critHealingText.gameObject.SetActive(true);

        healingImage.color = color;
        critHealingImage.color = color;

        healingText.text = normalHealing.ToString();
        critHealingText.text = criticalHealing.ToString();
    }

    private int GetDamagePreview(
        DealDamageEffect effect,
        bool critical)
    {
        int baseDamage = critical
            ? effect.criticalDamage
            : effect.normalDamage;

        float scaling = critical
            ? effect.criticalScaling
            : effect.normalScaling;

        int sourceValue = 0;

        PlayerManager player =
            FindAnyObjectByType<PlayerManager>();

        HandManager hand =
            FindAnyObjectByType<HandManager>();

        switch (effect.valueSource)
        {
            case DamageValueSource.CurrentArmor:
                if (player != null)
                    sourceValue = player.currentArmor;
                break;

            case DamageValueSource.CurrentHealth:
                if (player != null)
                    sourceValue = player.currentHealth;
                break;

            case DamageValueSource.MissingHealth:
                if (player != null)
                {
                    sourceValue =
                        player.playerHealth -
                        player.currentHealth;
                }
                break;

            case DamageValueSource.HandSize:
                if (hand != null)
                    sourceValue = hand.cardsInHand.Count;
                break;
        }

        int result = Mathf.RoundToInt(
            baseDamage + sourceValue * scaling
        );

        return result * cardData.level;
    }
}