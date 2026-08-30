using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class MergeWeapon : MonoBehaviour
{
    public string weaponType;
    public int level;
    public int normalDamage;
    public int criticalDamage;
    public List<Color> colors;

    private bool hasMerged = false;
    public float requiredTime = 5f;
    private float timeInTrigger = 0f;

    public AudioSource audioSource;
    public AudioClip audioClip;
    public Enemy enemy;
    public Player player;

    public bool isCoroutineRunning;
    public HandManager handMan;
    public BattleManager battleMan;
    public bool created = false;

    private void Awake()
    {
        gameObject.transform.localScale = new Vector3(.5f * level, .5f * level, .5f * level);
        audioSource = GameObject.FindWithTag("AudioManager").GetComponent<AudioSource>();
        enemy = FindAnyObjectByType<Enemy>();
        player = FindAnyObjectByType<Player>();
        handMan = FindAnyObjectByType<HandManager>();
        battleMan = FindAnyObjectByType<BattleManager>();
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
                    Destroy(spell);
                    player.TakeDamage(1);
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
        if (otherObject && otherObject.weaponType == weaponType && otherObject.level == level)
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

    private void Merge(MergeWeapon otherObject)
    {
        hasMerged = true;

        int newLevel = level + 1;
        GameObject mergedObject = Instantiate(gameObject, transform.position, transform.rotation);
        mergedObject.GetComponent<MergeWeapon>().level = newLevel;
        mergedObject.gameObject.transform.localScale = new Vector3(.5f * newLevel, .5f * newLevel, .5f * newLevel);
        mergedObject.GetComponent<MergeWeapon>().created = true;
        /* if(newLevel >= 2)
          {
              mergedObject.GetComponent<SpriteRenderer>().color = colors[newLevel - 2];
          }*/
        battleMan.normalDamage += normalDamage * newLevel;
        battleMan.criticalDamage += criticalDamage * newLevel;
        Destroy(otherObject.gameObject);
        Destroy(gameObject);
        battleMan.merges++;
        handMan.ResetCooldown();
    }
    private void PlayAudio()
    {
        audioSource.PlayOneShot(audioClip);
    }
   

}
