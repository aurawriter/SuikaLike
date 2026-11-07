using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using MergeMage;

namespace MergeMage
{
    public enum EnemyAction
    {
        JunkObject,
        Buff,
        Debuff,
        SpellframeModifier,
    }

public class Enemy : MonoBehaviour
{
    public SpriteRenderer enemySprite;

    [Header("Health")]
    public HealthBar healthBar;
    public int enemyHealth;
    public int currentHealth;
    public bool isDead;
    public GameObject floatingTextPrefab;

    public List<Conditions> conditions;

    [Header("Attacks")]
    public int attackTurn;
    public int startingDamage;
    public int turnsTaken;
    private int actionTurnsTaken;

    public PlayerManager player;
    public GameObject winScreen;

    public GameObject attack;
    public GameObject enemydamage;
    public TextMeshPro attackCounter;
    public TextMeshPro damageCounter;



    [Header("Special Actions")]
    public EnemyAction enemyAction;
    public TextMeshPro actionCounter;
    public int actionTurn;

    public GameObject specialActionPrefab;
    public GameObject junkObjectSpawner;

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
        if (enemyAction ==EnemyAction.JunkObject)
        {
            junkObjectSpawner = GameObject.FindWithTag("JunkObjectSpawner");
        }
    }

    // Update is called once per frame
    void Update()
    {
        attackCounter.text = (attackTurn - turnsTaken).ToString();
        damageCounter.text = startingDamage.ToString();
        if (actionCounter != null)
        {
            actionCounter.text = (actionTurn - actionTurnsTaken).ToString();
        }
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
        int shockAmount = 0;
        foreach (Conditions condition in conditions)
        {
                if (condition == Conditions.Shock)
                {
                    shockAmount++;
                }
        }
        if (turnsTaken >= attackTurn && !isDead)
        {
            turnsTaken = 0;
            player.TakeDamage(Mathf.Max(0,startingDamage - shockAmount));
            startingDamage++;
            ConditionHandler.Burn(this);
        }
    }

    public void SpecialActionCheck()
    {
        if (actionTurnsTaken >= actionTurn && !isDead)
        {
            Debug.Log("Special Action Triggered");
            Debug.Log("Enemy Action: " + enemyAction.ToString());
            actionTurnsTaken = 0;
            switch (enemyAction)
            {
                case EnemyAction.JunkObject:
                    SpecialAction("JunkObject");
                    break;
                case EnemyAction.Buff:
                    SpecialAction("Buff");
                    break;
                case EnemyAction.Debuff:
                    SpecialAction("Debuff");
                    break;
                case EnemyAction.SpellframeModifier:
                    SpecialAction("SpellframeModifier");
                    break;
            }
        }
    }

    public void AdvanceTurn()
    {
        if(conditions.Contains(Conditions.Freeze))
        {
                ConditionHandler.RemoveConditions(Conditions.Freeze, null, this);
                return; 
        }
        turnsTaken++;
        actionTurnsTaken++;
        AttackCheck();
        SpecialActionCheck();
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

    void SpecialAction(string action)
    {
        switch (action)
        {
            case "JunkObject":
                if (specialActionPrefab == null || junkObjectSpawner == null)
                {
                    Debug.LogError("Cannot spawn junk object because the prefab or spawner is missing.", this);
                    break;
                }

                JunkSpawner spawner = junkObjectSpawner.GetComponent<JunkSpawner>();
                if (spawner == null)
                {
                    Debug.LogError("The junk object spawner is missing its JunkSpawner component.", junkObjectSpawner);
                    break;
                }

                spawner.QueueSpawn(specialActionPrefab);
                break;
            case "Buff":
                break;
            case "Debuff":
                break;
            case "SpellframeModifier":
                break;
            
        }
    }

}
}
