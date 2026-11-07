using MergeMage;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Health")]
    public HealthBar healthbar;
    public int playerHealth = 100;
    public int currentHealth;

    public List<Conditions> conditions;

    public GameObject loseMessage;
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = playerHealth;
        healthbar.SetMaxHealth(playerHealth);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        healthbar.SetHealth(currentHealth);
        if(currentHealth <= 0)
        {
            loseMessage.SetActive(true);
        }
    }
}
