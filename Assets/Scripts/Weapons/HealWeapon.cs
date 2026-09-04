using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealWeapon : MergeWeapon
{
 
    public int normalHealing;
    public int criticalHealing;
    // Start is called before the first frame update

    public override void Merge(MergeWeapon otherObject)
    {
        hasMerged = true;

        battleMan.normalHealing += normalHealing * level;
        battleMan.criticalHealing += criticalHealing * level;
        int newLevel = level + 1;
        GameObject mergedObject = Instantiate(gameObject, transform.position, transform.rotation);
        mergedObject.GetComponent<MergeWeapon>().level = newLevel;
        mergedObject.gameObject.transform.localScale = new Vector3(.5f * newLevel, .5f * newLevel, .5f * newLevel);
        mergedObject.GetComponent<MergeWeapon>().created = true;
        
        Destroy(otherObject.gameObject);
        Destroy(gameObject);
        battleMan.merges++;
        handMan.ResetCooldown();
    }
}
