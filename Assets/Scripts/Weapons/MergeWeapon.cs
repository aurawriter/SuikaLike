using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using MergeMage;

public class MergeWeapon : MonoBehaviour
{

    public Card cardData;

    public List<CardType> weaponType;
    public int level;
   // public List<Color> colors;

    protected bool hasMerged = false;
    public float requiredTime = 5f;

    public AudioSource audioSource;
    public AudioClip audioClip;
    public Enemy enemy;
    public PlayerManager player;

    public bool isCoroutineRunning;
    public HandManager handMan;
    public BattleManager battleMan;
    public bool created = false;

    public DrawPileManager drawPileMan;

    private void Awake()
    {
        gameObject.transform.localScale = new Vector3(.33f * level,.33f * level,.33f * level);
        GameObject audioObject = GameObject.FindWithTag("AudioManager");
        if (audioObject != null)
            audioSource = audioObject.GetComponent<AudioSource>();
        enemy = FindAnyObjectByType<Enemy>();
        player = FindAnyObjectByType<PlayerManager>();
        handMan = FindAnyObjectByType<HandManager>();
        battleMan = FindAnyObjectByType<BattleManager>();
        drawPileMan = FindAnyObjectByType<DrawPileManager>();
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!other.CompareTag("OverchargeLine") || battleMan == null || battleMan.overchargeTriggered)
            return;

        if (battleMan.overchargeStartTime < 0f || Time.time - battleMan.overchargeStartTime < requiredTime)
            return;

        battleMan.overchargeTriggered = true;

        foreach (GameObject spell in GameObject.FindGameObjectsWithTag("Spell"))
        {
            if (!spell.TryGetComponent<MergeWeapon>(out MergeWeapon spellWeapon))
                continue;

            if (player != null)
                player.TakeDamage(spellWeapon.level);

            Destroy(spell);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("OverchargeLine"))
            battleMan?.RegisterOverchargeSpell(this);

        if (other.CompareTag("Box") || other.CompareTag("Grid"))
            return;

        if (!other.TryGetComponent<MergeWeapon>(out MergeWeapon otherObject))
            return;

        if (hasMerged || otherObject.hasMerged)
            return;

        if (Utility.checkTypes<CardType>(otherObject.weaponType, weaponType) && otherObject.level == level)
        {
            print("Same object and level");

            if (level >= 11)
            {
                hasMerged = true;
                Destroy(gameObject);
                Destroy(other.gameObject);
                PlayAudio();
                return;
            }

            Merge(otherObject);
            PlayAudio();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("OverchargeLine"))
            battleMan?.UnregisterOverchargeSpell(this);
    }

    

   public virtual void Merge(MergeWeapon otherObject)
    {

        hasMerged = true;

        ExecuteCardEffects();

        TutorialManager tutorialManager =
            FindAnyObjectByType<TutorialManager>();

        if (tutorialManager != null)
            tutorialManager.NotifySpellCast();

        int newLevel = level + 1;

        GameObject mergedObject =
            Instantiate(
                gameObject,
                transform.position,
                transform.rotation
            );

        MergeWeapon newWeapon =
            mergedObject.GetComponent<MergeWeapon>();

        newWeapon.hasMerged = false;
        newWeapon.level = newLevel;
        newWeapon.cardData = cardData;
        newWeapon.created = true;

        Vector3 finalScale =
            new Vector3(newLevel * 0.33f, newLevel * 0.33f, newLevel * 0.33f);

        mergedObject.transform.localScale = Vector3.zero;
        newWeapon.StartCoroutine(
            newWeapon.ScaleMergedObject(
                mergedObject.transform,
                finalScale
            )
        );

        Destroy(otherObject.gameObject);
        Destroy(gameObject);

        if (battleMan != null)
        {
            battleMan.merges++;

            string message = battleMan.merges > 1
                ? "CRITICAL!"
                : "SPELL CAST!";

            Color color = battleMan.merges > 1
                ? new Color(1f, 0.5f, 0.1f)
                : Color.cyan;

            battleMan.ShowTurnStatus(message, color, 0.6f);
        }
        if (tutorialManager != null)
            tutorialManager.NotifyMergeOccurred();
        handMan?.ResetCooldown();
    }

    private IEnumerator ScaleMergedObject(
        Transform mergedTransform,
        Vector3 finalScale)
    {
        const float animationDuration = 0.16f;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / animationDuration);
            float easedProgress = Mathf.Sin(progress * Mathf.PI * 0.5f);

            mergedTransform.localScale = Vector3.LerpUnclamped(
                Vector3.zero,
                finalScale,
                easedProgress
            );

            yield return null;
        }

        mergedTransform.localScale = finalScale;
    }
    private void PlayAudio()
    {
        if (audioSource != null && audioClip != null)
            audioSource.PlayOneShot(audioClip);
    }
   protected void ExecuteCardEffects()
    {
        if (cardData == null)
        {
            Debug.LogError(
                $"{gameObject.name} has no Card data."
            );

            return;
        }

        if (cardData.effects == null ||
            cardData.effects.Count == 0)
        {
            Debug.LogWarning(
                $"{cardData.cardName} has no effects."
            );

            return;
        }

        foreach (CardEffect effect in cardData.effects)
        {
            if (effect == null)
                continue;

            Debug.Log(
                $"Executing {effect.GetType().Name} " +
                $"for {cardData.cardName}"
            );

            effect.Execute(this);
        }
    }
   }

