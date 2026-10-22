using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
public class Enemy : MonoBehaviour
{
    public SpriteRenderer enemySprite;

    [Header("Health")]
    public HealthBar healthBar;
    public int enemyHealth;
    public int currentHealth;
    public bool isDead;
    public GameObject floatingTextPrefab;

    [Header("Attacks")]
    public int attackTurn;
    public int startingDamage;
    public int turnsTaken;

    public PlayerManager player;
    public GameObject winScreen;

    public GameObject attack;
    public GameObject enemydamage;
    public TextMeshPro attackCounter;
    public TextMeshPro damageCounter;

    [Header("Rewards")]
    public int minGoldReward;
    public int maxGoldReward;
    public int goldReward;
    


    // Start is called before the first frame update
    void Start()
    {
        goldReward = Random.Range(minGoldReward, maxGoldReward);
        player = FindObjectOfType<PlayerManager>();
        currentHealth = enemyHealth;
        healthBar.SetMaxHealth(enemyHealth);
    }

    // Update is called once per frame
    void Update()
    {
        attackCounter.text = (attackTurn - turnsTaken).ToString();
        damageCounter.text = startingDamage.ToString();
    }

    public void TakeDamage(int damage,bool crit)
    {
        if (damage > 0)
        {
            ShowDamage(damage.ToString(), crit);
        }   
        currentHealth -= damage;
        healthBar.SetHealth(currentHealth);
        if(currentHealth <= 0)
        {
            isDead = true;
            this.gameObject.SetActive(false);
            enemySprite.enabled = false;
            attack.SetActive(false);
            healthBar.gameObject.SetActive(false);
            enemydamage.SetActive(false);
        }
    }

    public void AttackCheck()
    {
        if (turnsTaken == attackTurn && !isDead)
        {
            turnsTaken = 0;
            player.TakeDamage(startingDamage);
            startingDamage++;
        }
    }

    void ShowDamage(string text,bool crit)
    {
        if(floatingTextPrefab)
        {
            GameObject prefab = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);
            prefab.GetComponentInChildren<TextMesh>().text = text;
            if(crit)
            {
                prefab.GetComponentInChildren<TextMesh>().color = new Color(255, 107, 0);
                prefab.GetComponentInChildren<TextMesh>().text = text + "!";
            }
        }
    }
}
