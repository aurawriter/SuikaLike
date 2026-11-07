using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MergeMage;
public class DamageWeapon : MergeWeapon
{
    public int normalDamage;
    public int criticalDamage;
    public DamageTargeting damageTargeting = DamageTargeting.AllEnemies;
    public DamageDistribution damageDistribution = DamageDistribution.PerTarget;
    public List<Conditions> conditions;
 
   public override void Merge(MergeWeapon otherObject)
    {
        hasMerged = true;

        battleMan.QueueDamage(
            normalDamage * level,
            criticalDamage * level, 
            conditions,
            damageTargeting,
            damageDistribution);
        int newLevel = level + 1;
        GameObject mergedObject = Instantiate(gameObject, transform.position, transform.rotation);
        mergedObject.GetComponent<MergeWeapon>().level = newLevel;
        mergedObject.gameObject.transform.localScale = new Vector3(newLevel,newLevel, newLevel);
        mergedObject.GetComponent<MergeWeapon>().created = true;
        Destroy(otherObject.gameObject);
        Destroy(gameObject);
        battleMan.merges++;
        handMan.ResetCooldown();
    }
   

}
