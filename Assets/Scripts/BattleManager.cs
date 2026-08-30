using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public HandManager handManager;
    public Player player;
    public Enemy currentEnemy;
    public GameObject loseScreen;
    public int normalDamage;
    public int criticalDamage;
    public bool isCrit = false;
    public int merges = 0;
    // Start is called before the first frame update
    void Awake()
    {
        GameObject.FindWithTag("MapManager").SetActive(false);
        FindObjectOfType<DeckManager>().FindCardManagers();
        FindObjectOfType<DeckManager>().startBattleRun = true;
        FindObjectOfType<HandManager>().locked = false;
        FindObjectOfType<PlayerManager>().FindGoldCounter();
        FindObjectOfType<PlayerManager>().FindHealthBar();
    }
    public void DealDamage()
    {
        if(merges>1)
        {
            isCrit = true;
        }
        Debug.Log("Deal Damage!");
        if (isCrit)
        {
            currentEnemy.TakeDamage(criticalDamage,isCrit);
            Debug.Log("It was a critical, using all spells' critical damage!");
        }
        else  currentEnemy.TakeDamage(normalDamage, isCrit);
        normalDamage = 0;
        criticalDamage = 0;
        merges = 0;
        isCrit = false;
    }

    public void Lose()
    {
        loseScreen.SetActive(true);
    }
}
