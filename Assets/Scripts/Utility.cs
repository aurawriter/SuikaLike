using System.Collections.Generic;
using System.Linq;
namespace MergeMage
{
    public static class Utility
    {
        public static void Shuffle<T>(List<T> list)
        {
            System.Random random = new System.Random();
            int n = list.Count;
            for (int i = n -1; i>0;i--)
            {
                int j = random.Next(i + 1);
                (list[j], list[i]) = (list[i], list[j]);
            }
        }

        public static bool checkTypes<T>(List<T> list1, List<T> list2)
        {
            if (list1 == null || list2 == null)
            {
                return list1 == list2;
            }
            if (typeof(T) == typeof(CardType) &&
                (list1.Contains((T)(object)CardType.Junk) || list2.Contains((T)(object)CardType.Junk)))
            {
                return false;
            }
            if (list1.Count != list2.Count)
                return false;
            list1.Sort();
            list2.Sort();
            return list1.SequenceEqual(list2);
        }

    }
}