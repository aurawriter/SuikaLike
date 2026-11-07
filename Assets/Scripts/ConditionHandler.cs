using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MergeMage
{
    public enum Conditions
    {
        Burn,
        Freeze,
        Shock,
        Flow
    }

    public static class ConditionHandler
    {
        public static void AddCondition(Conditions condition, PlayerManager player, Enemy enemy)
        {
            if (player!=null)
            {
                player.conditions.Add(condition);
            }
            if (enemy!=null)
            {
                enemy.conditions.Add(condition);
            }
        }

        public static void RemoveConditions(Conditions condition, PlayerManager player, Enemy enemy)
        {
            if (player!=null)
            {
                player.conditions.Remove(condition);
            }
            if(enemy!=null)
            {
                enemy.conditions.Remove(condition);
            }
        }

        public static void Burn(PlayerManager target)
        {
            int burnAmount = 0;
            foreach (Conditions condition in target.conditions)
            {
                if(condition == Conditions.Burn)
                {
                    burnAmount++;
                }

            }
            target.TakeDamage(burnAmount);
            RemoveConditions(Conditions.Burn, target, null);
        }
        public static void Burn(Enemy target)
        {
            int burnAmount = 0;
            foreach (Conditions condition in target.conditions)
            {
                if (condition == Conditions.Burn)
                {
                    burnAmount++;
                }
            }
            target.TakeDamage(burnAmount,false);
            RemoveConditions(Conditions.Burn, null, target);
        }
    }
}