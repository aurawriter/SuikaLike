using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public HandManager handManager;
    public PlayerManager playerManager;
    public Enemy currentEnemy;
    public GameObject loseScreen;
    public int normalDamage;
    public int criticalDamage;
    public int normalHealing;
    public int criticalHealing;
    public int normalArmor;
    public int criticalArmor;
    public bool isCrit = false;
    public int merges = 0;
    // Start is called before the first frame update
    void Awake()
    {
        playerManager = FindAnyObjectByType<PlayerManager>();
        GameObject.FindWithTag("MapManager").SetActive(false);
        FindObjectOfType<DeckManager>().FindCardManagers();
        FindObjectOfType<DeckManager>().startBattleRun = true;
        FindObjectOfType<HandManager>().locked = false;
        FindObjectOfType<PlayerManager>().FindGoldCounter();
        FindObjectOfType<PlayerManager>().FindHealthBar();
        FindObjectOfType<PlayerManager>().FindArmorBar();
    }
    public void DoCardEffect()
    {
        Debug.Log(normalHealing);
        Debug.Log(criticalHealing);
        if(merges>1)
        {
            isCrit = true;
        }
        Debug.Log("Deal Damage!");
        if (isCrit)
        {
            currentEnemy.TakeDamage(criticalDamage, isCrit);
            playerManager.HealHealth(criticalHealing);
            playerManager.GainArmor(criticalArmor);
            Debug.Log("It was a critical, using all spells' critical damage!");
        }
        else
        {
            currentEnemy.TakeDamage(normalDamage, isCrit);
            playerManager.HealHealth(normalHealing);
            playerManager.GainArmor(normalArmor);
        }
        normalDamage = 0;
        criticalDamage = 0;
        normalHealing = 0;
        criticalHealing = 0;
        normalArmor = 0;
        criticalArmor = 0;
        merges = 0;
        isCrit = false;
    }

    public void Lose()
    {
        loseScreen.SetActive(true);
    }
}
