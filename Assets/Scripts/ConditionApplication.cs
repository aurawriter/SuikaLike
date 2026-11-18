using System;

namespace MergeMage
{
    [Serializable]
    public class ConditionApplication
    {
        public Conditions condition;

        public int amount = 1;

        public bool scalesWithLevel = true;

        public int GetAmount(int level)
        {
            if (scalesWithLevel)
            {
                return amount * level;
            }

            return amount;
        }
    }
}