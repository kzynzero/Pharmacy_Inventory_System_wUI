using System;
using System.Collections.Generic;
using InventorySystem.Models;

namespace InventorySystem.Generics
{
    public static class GenericHelpers
    {
        //Generic method 1: sorts any list using a comparer (bubble sort)
        public static void SortList<T>(List<T> list, IComparer<T> comparer)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = 0; j < list.Count - i - 1; j++)
                {
                    if (comparer.Compare(list[j], list[j + 1]) > 0)
                    {
                        T temp = list[j];
                        list[j] = list[j + 1];
                        list[j + 1] = temp;
                    }
                }
            }
        }

        //Generic method 2 with a bounded type: T must be a BaseEntity
        public static void PrintList<T>(List<T> list) where T : BaseEntity
        {
            if (list.Count == 0)
            {
                Console.WriteLine("  (no records)");
            }

            foreach (T item in list)
            {
                Console.WriteLine("  " + item.GetSummary());
            }
        }

        //Wildcard (? extends BaseEntity) in C#: IEnumerable<out T> is covariant,
        //so a List<PharmacyItem> or LinkedList<InventoryTransaction> can be passed here
        public static void ShowAll(IEnumerable<BaseEntity> list)
        {
            bool hasRecords = false;

            foreach (BaseEntity item in list)
            {
                Console.WriteLine("  " + item.GetSummary());
                hasRecords = true;
            }

            if (!hasRecords)
            {
                Console.WriteLine("  (no records)");
            }
        }
    }
}
