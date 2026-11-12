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
        currentGold = startingGold;
        healthbar = GameObject.FindWithTag("PlayerHealthBar").GetComponent<HealthBar>();
        armorbar = GameObject.FindWithTag("PlayerArmorBar").GetComponent<HealthBar>();
        healthbar.SetMaxHealth(playerHealth);
        armorbar.SetMaxHealth(maxArmor);
        

        goldCounter = GameObject.FindWithTag("GoldCounter").GetComponent<TextMeshProUGUI>();
        goldCounter.text = currentGold.ToString();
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
   
}
