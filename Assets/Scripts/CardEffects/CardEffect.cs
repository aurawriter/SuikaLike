using System;
using UnityEngine;

namespace MergeMage
{
    [Serializable]
    public abstract class CardEffect
    {
        public abstract void Execute(MergeWeapon weapon);
    }
}