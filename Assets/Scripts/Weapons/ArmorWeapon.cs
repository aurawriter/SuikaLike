using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArmorWeapon : MergeWeapon
{

    public int normalArmor;
    public int criticalArmor;
    public int temporaryNormalArmor;
    public int temporaryCriticalArmor;
    // Start is called before the first frame update

    public override void Merge(MergeWeapon otherObject)
    {
        hasMerged = true;

        battleMan.normalArmor += normalArmor * level;
        battleMan.criticalArmor += criticalArmor * level;
        battleMan.temporaryNormalArmor += temporaryNormalArmor * level;
        battleMan.temporaryCriticalArmor += temporaryCriticalArmor * level;
        int newLevel = level + 1;
        GameObject mergedObject = Instantiate(gameObject, transform.position, transform.rotation);
        mergedObject.GetComponent<MergeWeapon>().level = newLevel;
        mergedObject.gameObject.transform.localScale = new Vector3(newLevel,newLevel, newLevel);
        mergedObject.GetComponent<MergeWeapon>().created = true;
        /* if(newLevel >= 2)
          {
              mergedObject.GetComponent<SpriteRenderer>().color = colors[newLevel - 2];
          }*/
        Destroy(otherObject.gameObject);
        Destroy(gameObject);
        battleMan.merges++;
        handMan.ResetCooldown();
    }
}
