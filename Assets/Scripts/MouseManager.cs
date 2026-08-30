using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseManager : MonoBehaviour
{
    [Header("Bounds")]
    public float minX;
    public float maxX;
    [Header("Spell Array")]
    public List<GameObject> weapons;
    //public GameObject weapon;

    private MergeWeapon weaponMerge;
    private  GameObject currentWeapon;

    [Header("Audio Handling")]
    public AudioClip audioClip;
    public AudioSource audioManager;
    [Header("Turn Manager")]
    public Enemy currentEnemy;
    public int merges;
    public int damage;
    public bool isCrit = false;
    // Start is called before the first frame update
    void Start()
    {
        //chooseNewWeapon();

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);

        float boundedX = Mathf.Clamp(mousePosition.x, minX, maxX);
        Vector2 newPosition = new Vector3(boundedX, transform.position.y, 1f);
        transform.position = newPosition;
        if (currentWeapon)
        {
            currentWeapon.transform.position = newPosition;
        }
        if(currentWeapon && Input.GetMouseButtonDown(0))
        {
            weaponMerge.StartCoroutine("WeaponCooldown");
            currentWeapon.GetComponent<Rigidbody2D>().gravityScale = 1.0f;
            audioManager.PlayOneShot(audioClip);
            currentWeapon = null;
            currentEnemy.turnsTaken++;
            currentEnemy.AttackCheck();
            StartCoroutine("WeaponCooldown");

        }
    }
    public void chooseNewWeapon()
    {
        GameObject chosenWeapon = weapons[Random.Range(0, weapons.Count)];
        currentWeapon = Instantiate(chosenWeapon, transform.position, transform.rotation);
        weaponMerge = currentWeapon.GetComponent<MergeWeapon>();
        weaponMerge.created = false;
        weaponMerge.level = Random.Range(1, 5);
        /* if (weaponMerge.level >= 2)
         {
             currentWeapon.GetComponent<SpriteRenderer>().color = weaponMerge.colors[weaponMerge.level - 2];
         }*/
        currentWeapon.gameObject.transform.localScale = new Vector3(.5f * weaponMerge.level, .5f * weaponMerge.level, .5f * weaponMerge.level);
        currentWeapon.GetComponent<Rigidbody2D>().gravityScale = 0.0f;
        merges = 0;
        damage = 0;
        
    }
    private void DealDamage()
    {
        Debug.Log("Deal Damage!");
        if (isCrit)
        {
            Debug.Log("It was a critical, multiplying the damage dealt by 2");
            damage *= 2;
        }
        currentEnemy.TakeDamage(damage,isCrit);
        isCrit = false;
    }
    public void ResetCooldown()
    {
        if (!currentWeapon)
        {
            StopCoroutine("WeaponCooldown");
            StartCoroutine("WeaponCooldown");
        }
    }
    public IEnumerator WeaponCooldown()
    {
        yield return new WaitForSeconds(3);
        DealDamage();
        chooseNewWeapon();
    }
}
