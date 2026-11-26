using System.Collections;
using System.Collections.Generic;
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

        public bool usesTargetScaling;
        public Conditions targetCondition;
        public float normalScaling;
        public float criticalScaling;
        public int level;
    }

    private struct PendingCondition
    {
        public List<ConditionApplication> conditions;
        public ConditionTarget target;
        public int level;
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

    public int normalSelfDamage;
    public int criticalSelfDamage;

    public TextMeshProUGUI goldRewardText;

    public bool isCrit;
    public int merges;
    public bool battleEnded { get; private set; }
    public bool overchargeTriggered;
    public float overchargeStartTime = -1f;

    [SerializeField] private TextMeshProUGUI turnStatusText;
    [SerializeField] private float turnStatusFadeDuration = 0.18f;
    [SerializeField] private float resultFadeDuration = 0.35f;
    private Coroutine turnStatusCoroutine;
    private Coroutine resultFadeCoroutine;

    private readonly HashSet<MergeWeapon> overchargeSpells = new HashSet<MergeWeapon>();

    public void RegisterOverchargeSpell(MergeWeapon spell)
    {
        if (overchargeTriggered || !overchargeSpells.Add(spell))
            return;

        if (overchargeSpells.Count == 1)
            overchargeStartTime = Time.time;
    }

    public void UnregisterOverchargeSpell(MergeWeapon spell)
    {
        overchargeSpells.Remove(spell);

        if (overchargeSpells.Count == 0)
            overchargeStartTime = -1f;
    }

    public void ShowTurnStatus(string message)
    {
        ShowTurnStatus(message, Color.white, 1.2f);
    }

    public void ShowTurnStatus(string message, Color color)
    {
        ShowTurnStatus(message, color, 1.2f);
    }

    public void ShowTurnStatus(string message, Color color, float duration)
    {
        if (turnStatusText == null)
            return;

        if (turnStatusCoroutine != null)
            StopCoroutine(turnStatusCoroutine);

        turnStatusCoroutine = StartCoroutine(AnimateTurnStatus(message, color, duration));
    }

    private IEnumerator AnimateTurnStatus(string message, Color color, float duration)
    {
        color.a = 1f;
        turnStatusText.text = message;
        turnStatusText.enabled = true;
        turnStatusText.gameObject.SetActive(true);

        float fadeDuration = Mathf.Min(turnStatusFadeDuration, duration * 0.5f);
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            Color fadeColor = color;
            fadeColor.a = Mathf.Clamp01(elapsed / fadeDuration);
            turnStatusText.color = fadeColor;
            yield return null;
        }

        turnStatusText.color = color;
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, duration - fadeDuration * 2f));

        elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            Color fadeColor = color;
            fadeColor.a = 1f - Mathf.Clamp01(elapsed / fadeDuration);
            turnStatusText.color = fadeColor;
            yield return null;
        }

        if (turnStatusText != null)
        {
            turnStatusText.color = new Color(color.r, color.g, color.b, 0f);
            turnStatusText.gameObject.SetActive(false);
        }

        turnStatusCoroutine = null;
    }

    private readonly List<PendingDamage> pendingDamage = new List<PendingDamage>();

    private readonly List<PendingCondition> pendingConditions = new List<PendingCondition>();

    private void Awake()
    {
        playerManager = FindAnyObjectByType<PlayerManager>();

        if (PlayerPrefs.GetInt("finalBossBattle", 0) == 1)
        {
            PlayerPrefs.SetInt("finalBossBattle", 0);
            PlayerPrefs.Save();
            StartCoroutine(ConfigureFinalBoss());
        }

        GameObject mapManager = GameObject.FindWithTag("MapManager");

        if (mapManager != null)
        {
            mapManager.SetActive(false);
        }

        DeckManager deckManager = FindAnyObjectByType<DeckManager>();

        if (deckManager != null)
        {
            deckManager.FindCardManagers();
            deckManager.startBattleRun = true;
        }

        handManager = FindAnyObjectByType<HandManager>();

        if (handManager != null)
        {
            handManager.locked = false;
        }

        if (playerManager != null)
        {
            playerManager.FindGoldCounter();
            playerManager.FindHealthBar();
            playerManager.FindArmorBar();

            if (deckManager != null && deckManager.hasStartingArmorBuff)
                playerManager.GainArmor(5);
        }
    }

    private IEnumerator ConfigureFinalBoss()
    {
        yield return null;

        foreach (Enemy enemy in enemies)
        {
            if (enemy == null)
                continue;

            enemy.enemyHealth *= 2;
            enemy.currentHealth = enemy.enemyHealth;
            enemy.startingDamage *= 2;

            if (enemy.healthBar != null)
            {
                enemy.healthBar.SetMaxHealth(enemy.enemyHealth);
                enemy.healthBar.SetHealth(enemy.currentHealth);
            }
        }
    }

    public void QueueDamage(
        int normalDamageAmount,
        int criticalDamageAmount,
        List<Conditions> conditions,
        DamageTargeting targeting,
        DamageDistribution distribution)
    {
        int flowAmount = GetPlayerConditionCount(Conditions.Flow);

        int queuedNormalDamage = normalDamageAmount + flowAmount;

        int queuedCriticalDamage = criticalDamageAmount + flowAmount;

        normalDamage += queuedNormalDamage;
        criticalDamage += queuedCriticalDamage;

        pendingDamage.Add(new PendingDamage
        {
            normalDamage = queuedNormalDamage,
            criticalDamage = queuedCriticalDamage,
            conditions = conditions ??
            new List<Conditions>(),
            targeting = targeting,
            distribution = distribution,
            usesTargetScaling = false,
            targetCondition = Conditions.Burn,
            normalScaling = 0f,
            criticalScaling = 0f,
            level = 1
        });
    }

    public void QueueTargetScaledDamage(
        int normalBaseDamage,
        int criticalBaseDamage,
        Conditions targetCondition,
        float normalScaling,
        float criticalScaling,
        int level,
        DamageTargeting targeting,
        DamageDistribution distribution)
    {
        pendingDamage.Add(new PendingDamage
        {
            normalDamage = normalBaseDamage,
            criticalDamage = criticalBaseDamage,
            conditions = new List<Conditions>(),
            targeting = targeting,
            distribution = distribution,
            usesTargetScaling = true,
            targetCondition = targetCondition,
            normalScaling = normalScaling,
            criticalScaling = criticalScaling,
            level = level
        });
    }

    public void QueueSelfDamage(
        int normalDamageAmount,
        int criticalDamageAmount)
    {
        normalSelfDamage += normalDamageAmount;
        criticalSelfDamage += criticalDamageAmount;
    }

    public void QueueConditions(
        List<ConditionApplication> conditions,
        ConditionTarget target,
        int level)
    {
        pendingConditions.Add(new PendingCondition
        {
            conditions = conditions ?? new List<ConditionApplication>(),
            target = target,
            level = level
        });
    }

    public void DoCardEffect(Enemy[] targets)
    {
        isCrit = merges > 1;

        foreach (PendingDamage damage in pendingDamage)
        {
            ApplyDamage(damage, targets, isCrit);
        }

        if (pendingDamage.Count == 0 && (normalDamage != 0 || criticalDamage != 0))
        {
            ApplyDamage(
                new PendingDamage
                {
                    normalDamage = normalDamage,
                    criticalDamage = criticalDamage,
                    conditions = new List<Conditions>(),
                    targeting = DamageTargeting.AllEnemies,
                    distribution = DamageDistribution.PerTarget,
                    usesTargetScaling = false,
                    targetCondition = Conditions.Burn,
                    normalScaling = 0f,
                    criticalScaling = 0f,
                    level = 1
                },
                targets,
                isCrit
            );
        }

        foreach (PendingCondition condition in pendingConditions)
        {
            ApplyPendingConditions(condition, targets);
        }

        int selfDamage = isCrit ? criticalSelfDamage : normalSelfDamage;

        if (selfDamage > 0)
        {
            playerManager.TakeDamage(selfDamage);
        }

        if (isCrit)
        {
            playerManager.HealHealth(criticalHealing);
            playerManager.GainArmor(criticalArmor);
            playerManager.GainArmor(temporaryCriticalArmor);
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

        temporaryNormalArmor = 0;
        temporaryCriticalArmor = 0;

        normalSelfDamage = 0;
        criticalSelfDamage = 0;

        merges = 0;
        isCrit = false;

        pendingDamage.Clear();
        pendingConditions.Clear();
    }

    private void ApplyDamage(PendingDamage damage, Enemy[] targets, bool critical)
    {
        List<Enemy> activeTargets = GetActiveTargets(targets);

        if (activeTargets.Count == 0)
        {
            return;
        }

        if (damage.targeting == DamageTargeting.OneEnemy)
        {
            Enemy target = activeTargets[0];

            int amount = GetDamageAmount(damage, target, critical);

            ApplyAttachedConditions(damage.conditions, target);

            target.TakeDamage(amount, critical);
            return;
        }

        if (damage.distribution == DamageDistribution.PerTarget)
        {
            foreach (Enemy target in activeTargets)
            {
                int amount = GetDamageAmount(damage, target, critical);

                ApplyAttachedConditions(damage.conditions, target);
                target.TakeDamage(amount, critical);
            }

            return;
        }

        int totalDamage;

        if (damage.usesTargetScaling)
        {
            totalDamage = 0;

            foreach (Enemy target in activeTargets)
            {
                totalDamage += GetDamageAmount(damage, target, critical);
            }
        }
        else
        {
            // Fixed damage is one shared pool. Do not calculate it once per target.
            totalDamage = GetDamageAmount(damage, activeTargets[0], critical);
        }

        int damagePerTarget = totalDamage / activeTargets.Count;

        int remainder = totalDamage % activeTargets.Count;

        for (int i = 0; i < activeTargets.Count; i++)
        {
            int amount = damagePerTarget + (i < remainder ? 1 : 0);

            ApplyAttachedConditions(damage.conditions, activeTargets[i]);
            activeTargets[i].TakeDamage(amount, critical);
        }
    }

    private int GetDamageAmount(PendingDamage damage, Enemy target, bool critical)
    {
        int baseDamage = critical ? damage.criticalDamage : damage.normalDamage;
        DeckManager deckManager = GameManager.Instance != null ? GameManager.Instance.DeckManager : null;
        int treasureDamageBonus = deckManager != null && deckManager.hasSpellDamageBuff ? 1 : 0;

        if (!damage.usesTargetScaling)
        {
            return baseDamage + treasureDamageBonus;
        }

        float scaling = critical ? damage.criticalScaling : damage.normalScaling;

        int conditionAmount = GetEnemyConditionCount(target, damage.targetCondition);

        int scaledDamage = Mathf.RoundToInt((baseDamage + conditionAmount * scaling) * damage.level);

        int flowBonus = GetPlayerConditionCount(Conditions.Flow);

        return scaledDamage + flowBonus + treasureDamageBonus;
    }

    private void ApplyAttachedConditions(List<Conditions> conditions, Enemy target)
    {
        if (conditions == null)
        {
            return;
        }

        foreach (Conditions condition in conditions)
        {
            ConditionHandler.AddCondition(condition, null, target);
        }
    }

    private void ApplyPendingConditions(PendingCondition pending, Enemy[] targets)
    {
        if (pending.target == ConditionTarget.Self)
        {
            foreach (ConditionApplication application in pending.conditions)
            {
                ApplyConditionToPlayer(application, pending.level);
            }
            return;
        }

        List<Enemy> activeTargets = GetActiveTargets(targets);

        if (activeTargets.Count == 0)
        {
            return;
        }

        if (pending.target == ConditionTarget.OneEnemy)
        {
            foreach (ConditionApplication application in pending.conditions)
            {
                ApplyConditionToEnemy(application, pending.level, activeTargets[0]);
            }
            return;
        }

        foreach (Enemy enemy in activeTargets)
        {
            foreach (ConditionApplication application in pending.conditions)
            {
                ApplyConditionToEnemy(application, pending.level, enemy);
            }
        }
    }

    private void ApplyConditionToPlayer(ConditionApplication application, int level)
    {
        int amount = application.GetAmount(level);
        for (int i = 0; i < amount; i++)
        {
            ConditionHandler.AddCondition(application.condition, playerManager, null);
        }
    }

    private void ApplyConditionToEnemy(ConditionApplication application, int level, Enemy enemy)
    {
        int amount = application.GetAmount(level);
        for (int i = 0; i < amount; i++)
        {
            ConditionHandler.AddCondition(application.condition, null, enemy);
        }
    }

    private List<Enemy> GetActiveTargets(Enemy[] targets)
    {
        List<Enemy> activeTargets = new List<Enemy>();

        if (targets == null)
        {
            return activeTargets;
        }

        foreach (Enemy target in targets)
        {
            if (target != null && target.gameObject.activeInHierarchy && target.currentHealth > 0)
            {
                activeTargets.Add(target);
            }
        }

        return activeTargets;
    }

    private int GetEnemyConditionCount(
        Enemy target,
        Conditions condition)
    {
        int count = 0;

        foreach (Conditions targetCondition
                 in target.conditions)
        {
            if (targetCondition == condition)
            {
                count++;
            }
        }

        return count;
    }

    private int GetPlayerConditionCount(Conditions condition)
    {
        if (playerManager == null ||
            playerManager.conditions == null)
        {
            return 0;
        }

        int count = 0;

        foreach (Conditions playerCondition in playerManager.conditions)
        {
            if (playerCondition == condition)
            {
                count++;
            }
        }
        return count;
    }

    public void Lose()
    {
        if (battleEnded)
            return;

        battleEnded = true;
        if (handManager != null)
            handManager.locked = true;
        ShowResultScreen(loseScreen);
    }

    public void Win()
    {
        if (battleEnded)
            return;

        battleEnded = true;
        CalculateGoldReward();
        ShowResultScreen(winScreen);
        if (handManager == null)
            handManager = FindAnyObjectByType<HandManager>();
        if (handManager != null)
            handManager.locked = true;
    }

    private void ShowResultScreen(GameObject screen)
    {
        if (screen == null)
            return;

        screen.SetActive(true);
        CanvasGroup canvasGroup = screen.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = screen.GetComponentInChildren<CanvasGroup>(true);
        if (canvasGroup == null)
            return;

        if (resultFadeCoroutine != null)
            StopCoroutine(resultFadeCoroutine);
        resultFadeCoroutine = StartCoroutine(FadeResultScreen(canvasGroup));
    }

    private IEnumerator FadeResultScreen(CanvasGroup canvasGroup)
    {
        canvasGroup.alpha = 0f;
        float elapsed = 0f;

        while (elapsed < resultFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(elapsed / resultFadeDuration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
        resultFadeCoroutine = null;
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

        DeckManager deckManager = GameManager.Instance != null ? GameManager.Instance.DeckManager : null;
        if (deckManager != null && deckManager.hasBattleGoldBuff)
            totalGoldReward += 10;
        if (goldRewardText != null)
            goldRewardText.text = totalGoldReward + " Gold";
    }

    public void ClearTemporaryArmor()
    {
        if (playerManager == null)
            return;

        playerManager.currentArmor -= temporaryNormalArmor;
        playerManager.currentArmor -= temporaryCriticalArmor;
        playerManager.currentArmor = Mathf.Max(0, playerManager.currentArmor);
        if (playerManager.armorbar != null)
            playerManager.armorbar.SetHealth(playerManager.currentArmor);

        temporaryNormalArmor = 0;
        temporaryCriticalArmor = 0;
    }
}
