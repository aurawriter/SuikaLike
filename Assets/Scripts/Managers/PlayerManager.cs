using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MergeMage;
public class PlayerManager : MonoBehaviour
{
    [Header("Health")]
    public HealthBar healthbar;
    public int playerHealth = 100;
    public int currentHealth;

    public HealthBar armorbar;
    public int playerArmor = 0;
    public int currentArmor;
    public int maxArmor = 50;
    public List<Conditions> conditions;

    private Coroutine healthBarFlashCoroutine;
    public GameObject loseScreen;

    [Header("Gold")]
    public int startingGold;
    public int currentGold;
    public TextMeshProUGUI goldCounter;
    // Start is called before the first frame update
    void Awake()
    {
        currentHealth = playerHealth;
        currentArmor = playerArmor;
        currentGold = startingGold;

        GameObject healthObject =
            GameObject.FindWithTag("PlayerHealthBar");

        if (healthObject != null)
        {
            healthbar = healthObject.GetComponent<HealthBar>();
            healthbar.SetMaxHealth(playerHealth);
        }

        GameObject armorObject =
            GameObject.FindWithTag("PlayerArmorBar");

        if (armorObject != null)
        {
            armorbar = armorObject.GetComponent<HealthBar>();
            armorbar.SetMaxHealth(maxArmor);
        }

        GameObject goldObject =
            GameObject.FindWithTag("GoldCounter");

        if (goldObject != null)
        {
            goldCounter =
                goldObject.GetComponent<TextMeshProUGUI>();

            goldCounter.text = currentGold.ToString();
        }
    }

    public void FindGoldCounter()
    {
        goldCounter = GameObject.FindWithTag("GoldCounter").GetComponent<TextMeshProUGUI>();
        goldCounter.text = currentGold.ToString();
    }
    public void FindHealthBar()
    {
        healthbar = GameObject.FindWithTag("PlayerHealthBar").GetComponent<HealthBar>();
        healthbar.SetMaxHealth(playerHealth);
        healthbar.SetHealth(currentHealth);
    }
    public void FindArmorBar()
    {
        armorbar = GameObject.FindWithTag("PlayerArmorBar").GetComponent<HealthBar>();
        armorbar.SetMaxHealth(maxArmor);
        armorbar.SetHealth(currentArmor);
    }

    public void TakeDamage(int damage)
    {
        if(currentArmor>0)
        {
            int newArmor = currentArmor - damage;
            if (newArmor < 0)
            {
                damage = -newArmor;
                currentArmor = 0;
            }
            else
            {
                currentArmor = newArmor;
                damage = 0;
            }
            armorbar.SetHealth(currentArmor);
        }
        currentHealth -= damage;
        healthbar.SetHealth(currentHealth);

        if (damage > 0)
        {
            if (healthBarFlashCoroutine != null)
                StopCoroutine(healthBarFlashCoroutine);

            healthBarFlashCoroutine =
                StartCoroutine(FlashPlayerHealthBar());
        }

        if (currentHealth <= 0)
        {
            FindObjectOfType<BattleManager>().Lose();
            GameObject.FindWithTag("Hand").SetActive(false);
        }
    }

    public void HealHealth(int healing)
    {
        currentHealth += healing;
        healthbar.SetHealth(currentHealth);
    }

    public void GainArmor(int armor)
    {
        currentArmor += armor;
        if(currentArmor> maxArmor)
        {
            currentArmor = maxArmor;
        }
        armorbar.SetHealth(currentArmor);

    }

    public void AddGold(int gold)
    {
        currentGold += gold;
        goldCounter.text = currentGold.ToString();
    }

    public bool TrySpendGold(int amount)
    {
        if (amount < 0 || currentGold < amount)
            return false;
        currentGold -= amount;
        if (goldCounter == null)
            FindGoldCounter();
        else
            goldCounter.text = currentGold.ToString();
        return true;
    }
    private IEnumerator FlashPlayerHealthBar()
    {
        if (healthbar == null ||
            healthbar.slider == null ||
            healthbar.slider.fillRect == null)
        {
            yield break;
        }

        Image fillImage = healthbar.slider.fillRect.GetComponent<Image>();

        if (fillImage == null)
            yield break;

        fillImage.color = Color.white;

        yield return new WaitForSeconds(0.12f);

        fillImage.color = Color.red;
        healthBarFlashCoroutine = null;
    }

}
