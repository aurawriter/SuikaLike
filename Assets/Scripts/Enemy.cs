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
        private BattleManager battleManager;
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

        [Header("Feedback")]
        [SerializeField] private float attackPulseAmount = 1.12f;
        [SerializeField] private float attackPulseDuration = 0.16f;
        [SerializeField] private float damageFlashDuration = 0.12f;
        [SerializeField] private int attackFlashCount = 2;
        [SerializeField] private float attackFlashDuration = 0.08f;
        private Coroutine spriteFlashCoroutine;

        [Header("Rewards")]
        public int minGoldReward;
        public int maxGoldReward;
        public int goldReward;



        // Start is called before the first frame update
        void Start()
        {
            goldReward = Random.Range(minGoldReward, maxGoldReward);
            player = FindAnyObjectByType<PlayerManager>();
            battleManager = FindAnyObjectByType<BattleManager>();
            if (conditions == null)
                conditions = new List<Conditions>();
            currentHealth = enemyHealth;
            if (healthBar != null)
            {
                healthBar.SetMaxHealth(enemyHealth);
                healthBar.SetHealth(currentHealth);
            }
            if (enemyAction == EnemyAction.JunkObject)
            {
                junkObjectSpawner = GameObject.FindWithTag("JunkObjectSpawner");
            }

        }

        // Update is called once per frame
        void Update()
        {
            if (attackCounter != null)
                attackCounter.text = Mathf.Max(0, attackTurn - turnsTaken).ToString();
            if (damageCounter != null)
                damageCounter.text = startingDamage.ToString();
            if (actionCounter != null)
                actionCounter.text = Mathf.Max(0, actionTurn - actionTurnsTaken).ToString();
        }

        public void TakeDamage(int damage, bool crit)
        {
            if (damage > 0)
            {
                ShowDamage(damage.ToString(), crit);
                FlashDamage();
            }
            currentHealth -= damage;
            if (healthBar != null)
            {
                healthBar.SetHealth(currentHealth);
                if (damage > 0)
                    healthBar.FlashDamage();
            }
            if (currentHealth <= 0 && !isDead)
            {
                isDead = true;
                StartCoroutine(PlayDeathAnimation());
            }
        }

        private IEnumerator PlayDeathAnimation()
        {
            if (attack != null)
                attack.SetActive(false);
            if (healthBar != null)
                healthBar.gameObject.SetActive(false);
            if (enemydamage != null)
                enemydamage.SetActive(false);

            foreach (Collider2D collider in GetComponentsInChildren<Collider2D>())
                collider.enabled = false;

            Vector3 originalScale = transform.localScale;
            const float animationDuration = 0.25f;
            float elapsed = 0f;

            while (elapsed < animationDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / animationDuration);
                float easedProgress = progress * progress * (3f - 2f * progress);
                transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, easedProgress);
                yield return null;
            }

            transform.localScale = Vector3.zero;
            gameObject.SetActive(false);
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
                StartCoroutine(PlayAttackFlash());
                StartCoroutine(PlayAttackPulse());
                if (player != null)
                    player.TakeDamage(Mathf.Max(0, startingDamage - shockAmount));
                TutorialManager tutorialManager = FindAnyObjectByType<TutorialManager>();

                if (tutorialManager != null)
                    tutorialManager.NotifyEnemyAttacked();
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
            if (conditions.Contains(Conditions.Freeze))
            {
                ConditionHandler.RemoveConditions(Conditions.Freeze, null, this);
                return;
            }
            turnsTaken++;
            actionTurnsTaken++;
            AttackCheck();
            SpecialActionCheck();
        }

        private IEnumerator PlayAttackPulse()
        {
            Vector3 finalScale = transform.localScale;
            Vector3 enlargedScale = finalScale * attackPulseAmount;
            float halfDuration = Mathf.Max(0.01f, attackPulseDuration * 0.5f);
            float elapsed = 0f;

            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / halfDuration);
                transform.localScale = Vector3.Lerp(finalScale, enlargedScale, progress);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < halfDuration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / halfDuration);
                transform.localScale = Vector3.Lerp(enlargedScale, finalScale, progress);
                yield return null;
            }

            transform.localScale = finalScale;
        }

        void ShowDamage(string text, bool crit)
        {
            if (floatingTextPrefab)
            {
                GameObject prefab = Instantiate(floatingTextPrefab, transform.position, Quaternion.identity);
                prefab.GetComponentInChildren<TextMesh>().text = text;
                if (crit)
                {
                    prefab.GetComponentInChildren<TextMesh>().color = new Color32(255, 107, 0, 255);
                    prefab.GetComponentInChildren<TextMesh>().text = text + "!";
                }
            }
        }

        private void FlashDamage()
        {
            if (spriteFlashCoroutine != null)
                StopCoroutine(spriteFlashCoroutine);

            spriteFlashCoroutine = StartCoroutine(FlashSprite(Color.white, 1, damageFlashDuration));
        }

        private IEnumerator PlayAttackFlash()
        {
            if (spriteFlashCoroutine != null)
                StopCoroutine(spriteFlashCoroutine);

            spriteFlashCoroutine = StartCoroutine(FlashSprite(Color.white, attackFlashCount, attackFlashDuration));
            yield return spriteFlashCoroutine;
        }

        private IEnumerator FlashSprite(Color flashColor, int flashes, float duration)
        {
            if (enemySprite == null)
                yield break;

            Color originalColor = enemySprite.color;
            int safeFlashCount = Mathf.Max(1, flashes);

            for (int i = 0; i < safeFlashCount; i++)
            {
                enemySprite.color = flashColor;
                yield return new WaitForSecondsRealtime(duration);
                enemySprite.color = originalColor;
                yield return new WaitForSecondsRealtime(duration);
            }

            enemySprite.color = originalColor;
            spriteFlashCoroutine = null;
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
