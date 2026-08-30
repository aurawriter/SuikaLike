using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class PlayerManager : MonoBehaviour
{
    [Header("Health")]
    public HealthBar healthbar;
    public int playerHealth = 100;
    public int currentHealth;

    public GameObject loseScreen;

    [Header("Gold")]
    public int startingGold;
    public int currentGold;
    public TextMeshProUGUI goldCounter;
    // Start is called before the first frame update
    void Awake()
    {
        currentHealth = playerHealth;
        currentGold = startingGold;
        healthbar = GameObject.FindWithTag("PlayerHealthBar").GetComponent<HealthBar>();
        healthbar.SetMaxHealth(playerHealth);
        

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

    public void TakeDamage(int damage)
    {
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

    public void AddGold(int gold)
    {
        currentGold += gold;
        goldCounter.text = currentGold.ToString();
    }
   
}
