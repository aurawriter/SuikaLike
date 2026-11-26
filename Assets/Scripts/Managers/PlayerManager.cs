using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
        if (conditions == null)
            conditions = new List<Conditions>();
        currentGold = startingGold;
        FindHealthBar();
        FindArmorBar();
        FindGoldCounter();
    }

    public void FindGoldCounter()
    {
        GameObject goldObject = GameObject.FindWithTag("GoldCounter");
        if (goldObject == null)
            return;

        goldCounter = goldObject.GetComponent<TextMeshProUGUI>();
        if (goldCounter != null)
            goldCounter.text = currentGold.ToString();
    }
    public void FindHealthBar()
    {
        GameObject healthObject = GameObject.FindWithTag("PlayerHealthBar");
        if (healthObject == null)
            return;

        healthbar = healthObject.GetComponent<HealthBar>();
        if (healthbar != null)
        {
            healthbar.SetMaxHealth(playerHealth);
            healthbar.SetHealth(currentHealth);
        }
    }
    public void FindArmorBar()
    {
        GameObject armorObject = GameObject.FindWithTag("PlayerArmorBar");
        if (armorObject == null)
            return;

        armorbar = armorObject.GetComponent<HealthBar>();
        if (armorbar != null)
        {
            armorbar.SetMaxHealth(maxArmor);
            armorbar.SetHealth(currentArmor);
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
            return;

        int armorDamage = Mathf.Min(currentArmor, damage);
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
            if (armorbar != null)
            {
                armorbar.SetHealth(currentArmor);
                if (armorDamage > 0)
                    armorbar.FlashDamage();
            }
        }
        currentHealth -= damage;
        if (healthbar != null)
        {
            healthbar.SetHealth(currentHealth);
            if (damage > 0)
                healthbar.FlashDamage();
        }
        if (currentHealth <= 0)
        {
            BattleManager battleManager = FindAnyObjectByType<BattleManager>();
            battleManager?.Lose();
            GameObject hand = GameObject.FindWithTag("Hand");
            if (hand != null)
                hand.SetActive(false);
        }
    }

    public void HealHealth(int healing)
    {
        currentHealth = Mathf.Min(playerHealth, currentHealth + healing);
        if (healthbar != null)
            healthbar.SetHealth(currentHealth);
    }

    public void GainArmor(int armor)
    {
        currentArmor += armor;
        if(currentArmor> maxArmor)
        {
            currentArmor = maxArmor;
        }
        if (armorbar != null)
            armorbar.SetHealth(currentArmor);

    }

    public void AddGold(int gold)
    {
        currentGold += gold;
        goldCounter.text = currentGold.ToString();
    }

    public void IncreaseMaxHealth(int amount)
    {
        playerHealth += amount;
        currentHealth += amount;

        if (healthbar != null)
        {
            healthbar.SetMaxHealth(playerHealth);
            healthbar.SetHealth(currentHealth);
        }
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
   
}
