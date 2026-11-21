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
    private float timeInTrigger = 0f;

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
        gameObject.transform.localScale = new Vector3(.5f * level,.5f * level,.5f * level);
        audioSource = GameObject.FindWithTag("AudioManager").GetComponent<AudioSource>();
        enemy = FindAnyObjectByType<Enemy>();
        player = FindAnyObjectByType<PlayerManager>();
        handMan = FindAnyObjectByType<HandManager>();
        battleMan = FindAnyObjectByType<BattleManager>();
        drawPileMan = FindAnyObjectByType<DrawPileManager>();
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.tag == "OverchargeLine")
        {
            timeInTrigger += Time.deltaTime;
            if (timeInTrigger >= requiredTime)
            {
                GameObject[] allSpells = GameObject.FindGameObjectsWithTag("Spell");
                foreach (GameObject spell in allSpells)
                {

                    player.TakeDamage(spell.GetComponent<MergeWeapon>().level);
                    Destroy(spell);
                }
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Box" || other.gameObject.tag == "Grid")
        {
            return;
        }
        if (hasMerged || other.gameObject.GetComponent<MergeWeapon>().hasMerged)
        {
            return;
        }
        MergeWeapon otherObject = other.gameObject.GetComponent<MergeWeapon>();
        if (otherObject && Utility.checkTypes<CardType>(otherObject.weaponType, weaponType) && otherObject.level == level)
        {
                print("Same object and level");
                if (level == 11)
                {
                    Destroy(gameObject);
                    Destroy(other.gameObject);
                }
                Merge(otherObject);
                PlayAudio();
        }
    }

    

   public virtual void Merge(MergeWeapon otherObject)
    {
        hasMerged = true;

        ExecuteCardEffects();

        int newLevel = level + 1;

        GameObject mergedObject =
            Instantiate(
                gameObject,
                transform.position,
                transform.rotation
            );

        MergeWeapon newWeapon =
            mergedObject.GetComponent<MergeWeapon>();

        newWeapon.level = newLevel;
        newWeapon.cardData = cardData;
        newWeapon.created = true;

        mergedObject.transform.localScale =
            new Vector3(newLevel * 0.5f, newLevel * 0.5f, newLevel * 0.5f);

        Destroy(otherObject.gameObject);
        Destroy(gameObject);

        battleMan.merges++;
        handMan.ResetCooldown();
    }
    private void PlayAudio()
    {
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

