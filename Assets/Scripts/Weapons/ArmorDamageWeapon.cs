using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class ArmorDamageWeapon : DamageWeapon
{
  
 
   public override void Merge(MergeWeapon otherObject)
    {
        hasMerged = true;
        PlayerManager playerManager = FindObjectOfType<PlayerManager>();
        normalDamage = playerManager.currentArmor;
        criticalDamage = (int)(playerManager.currentArmor * 1.5);

        battleMan.QueueDamage(
            normalDamage * level,
            criticalDamage * level,
            conditions,
            damageTargeting,
            damageDistribution);
        int newLevel = level + 1;
        GameObject mergedObject = Instantiate(gameObject, transform.position, transform.rotation);
        mergedObject.GetComponent<MergeWeapon>().level = newLevel;
        mergedObject.gameObject.transform.localScale = new Vector3(newLevel, newLevel, newLevel);
        mergedObject.GetComponent<MergeWeapon>().created = true;
        Destroy(otherObject.gameObject);
        Destroy(gameObject);
        battleMan.merges++;
        handMan.ResetCooldown();
    }
   

}
