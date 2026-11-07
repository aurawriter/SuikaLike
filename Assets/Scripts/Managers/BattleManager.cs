using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using UnityEngine;
using MergeMage;

public class BattleManager : MonoBehaviour
{
    private struct PendingDamage
    {
        public int normalDamage;
        public int criticalDamage;
        public List<Conditions> conditions;
        public DamageTargeting targeting;
        public DamageDistribution distribution;
    }

    public HandManager handManager;
    public PlayerManager playerManager;
    public Enemy[] enemies;
    public GameObject loseScreen;
    public GameObject winScreen;
    public int totalGoldReward;
    public int normalDamage;
    public int criticalDamage;
    public int normalHealing;
    public int criticalHealing;
    public int normalArmor;
    public int criticalArmor;
    public int temporaryNormalArmor;
    public int temporaryCriticalArmor;
    public TextMeshProUGUI goldRewardText;
    public bool isCrit = false;
    public int merges = 0;
    private readonly List<PendingDamage> pendingDamage = new List<PendingDamage>();
    // Start is called before the first frame update
    void Awake()
    {
        playerManager = FindAnyObjectByType<PlayerManager>();
        GameObject.FindWithTag("MapManager").SetActive(false);
        FindAnyObjectByType<DeckManager>().FindCardManagers();
        FindAnyObjectByType<DeckManager>().startBattleRun = true;
        FindAnyObjectByType<HandManager>().locked = false;
        FindAnyObjectByType<PlayerManager>().FindGoldCounter();
        FindAnyObjectByType<PlayerManager>().FindHealthBar();
        FindAnyObjectByType<PlayerManager>().FindArmorBar();
    }
    public void QueueDamage(
        int normalDamageAmount,
        int criticalDamageAmount,
        List<Conditions> conditions,
        DamageTargeting targeting,
        DamageDistribution distribution)
    {
        int flowAmount = 0;
        foreach (Conditions condition in playerManager.conditions)
        {
            if (condition == Conditions.Flow)
            {
                flowAmount++;
            }
        }
        normalDamage += normalDamageAmount;
        normalDamage += flowAmount;
        criticalDamage += criticalDamageAmount;
        criticalDamage += flowAmount;
        pendingDamage.Add(new PendingDamage
        {
            normalDamage = normalDamageAmount,
            criticalDamage = criticalDamageAmount,
            conditions = conditions,
            targeting = targeting,
            distribution = distribution
        });
    }

    public void DoCardEffect(Enemy[] targets)
    {
        Debug.Log(normalHealing);
        Debug.Log(criticalHealing);
        if(merges>1)
        {
            isCrit = true;
        }
        Debug.Log("Deal Damage!");
        foreach (PendingDamage damage in pendingDamage)
        {
            ApplyDamage(damage, targets, isCrit);
        }

        if (pendingDamage.Count == 0 && (normalDamage != 0 || criticalDamage != 0))
        {
            ApplyDamage(new PendingDamage
            {
                normalDamage = normalDamage,
                criticalDamage = criticalDamage,
                conditions = new List<Conditions>(),
                targeting = DamageTargeting.AllEnemies,
                distribution = DamageDistribution.PerTarget
            }, targets, isCrit);
        }

        if (isCrit)
        {
            playerManager.HealHealth(criticalHealing);
            playerManager.GainArmor(criticalArmor);
            playerManager.GainArmor(temporaryCriticalArmor);
            Debug.Log("It was a critical, using all spells' critical damage!");
        }
        else
        {
            playerManager.HealHealth(normalHealing);
            playerManager.GainArmor(normalArmor);
            playerManager.GainArmor(temporaryNormalArmor);
        }
        normalDamage = 0;
        criticalDamage = 0;
        normalHealing = 0;
        criticalHealing = 0;
        normalArmor = 0;
        criticalArmor = 0;
        merges = 0;
        isCrit = false;
        pendingDamage.Clear();
    }

    private void ApplyDamage(PendingDamage damage, Enemy[] targets, bool critical)
    {
        List<Enemy> activeTargets = new List<Enemy>();
        foreach (Enemy target in targets)
        {
            if (target != null && target.gameObject.activeInHierarchy && target.currentHealth > 0)
            {
                activeTargets.Add(target);
            }
        }

        if (activeTargets.Count == 0)
        {
            return;
        }

        if (damage.targeting == DamageTargeting.OneEnemy)
        {
            int amount = critical ? damage.criticalDamage : damage.normalDamage;
            if (damage.conditions.Count > 0 )
            {
                foreach (Conditions condition in damage.conditions)
                {
                    ConditionHandler.AddCondition(condition, null, activeTargets[0]);
                }
            }
            activeTargets[0].TakeDamage(amount, critical);
            return;
        }

        int totalDamage = critical ? damage.criticalDamage : damage.normalDamage;
        if (damage.distribution == DamageDistribution.PerTarget)
        {
            foreach (Enemy target in activeTargets)
            {
                if (damage.conditions.Count > 0)
                {
                    foreach (Conditions condition in damage.conditions)
                    {
                        ConditionHandler.AddCondition(condition, null, target);
                    }
                }
                target.TakeDamage(totalDamage, critical);
            }
            return;
        }

        int damagePerTarget = totalDamage / activeTargets.Count;
        int remainder = totalDamage % activeTargets.Count;
        for (int i = 0; i < activeTargets.Count; i++)
        {
            int amount = damagePerTarget + (i < remainder ? 1 : 0);
            if (damage.conditions.Count > 0)
            {
                foreach (Conditions condition in damage.conditions)
                {
                    ConditionHandler.AddCondition(condition, null, activeTargets[i]);
                }
            }
            activeTargets[i].TakeDamage(amount, critical);
        }
    }

    public void Lose()
    {
        loseScreen.SetActive(true);
    }
    public void Win()
    {
         CalculateGoldReward();
         winScreen.SetActive(true);
         FindObjectOfType<HandManager>().locked = true;
    }

    public void CalculateGoldReward()
    {
        totalGoldReward = 0;
        foreach (Enemy enemy in enemies)
        {
            if (enemy != null)
            {
                totalGoldReward += enemy.goldReward;
            }
        }
        goldRewardText.text = totalGoldReward + " Gold";
    }
    public void ClearTemporaryArmor()
    {
        playerManager.currentArmor -= temporaryNormalArmor;
        playerManager.currentArmor -= temporaryCriticalArmor;
        temporaryNormalArmor = 0;
        temporaryCriticalArmor = 0;
    }
}
