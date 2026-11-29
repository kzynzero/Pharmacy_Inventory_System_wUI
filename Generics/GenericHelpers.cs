using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using InventorySystem.Models;

namespace InventorySystem.Generics
{
    /// <summary>
    /// Reusable generic methods. Java-style generic concepts map to C# like this:
    ///   extends (bounded type)  -> where T : BaseEntity
    ///   ? extends T             -> IEnumerable&lt;out T&gt;  (covariance)
    ///   ? super T               -> IComparer&lt;in T&gt; / Action&lt;in T&gt;  (contravariance)
    ///   ?                       -> non-generic IEnumerable
    /// </summary>
    public static class GenericHelpers
    {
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

        // NEW: returns every element that matches the condition
        public static List<T> Filter<T>(IEnumerable<T> source, Predicate<T> condition)
        {
            List<T> result = new List<T>();

            foreach (T item in source)
            {
                if (condition(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        // NEW: bounded type, returns the largest record
        public static T FindMax<T>(IEnumerable<T> source, IComparer<T> comparer) where T : BaseEntity
        {
            T best = null;

            foreach (T item in source)
            {
                if (best == null || comparer.Compare(item, best) > 0)
                {
                    best = item;
                }
            }

            return best;
        }

        // NEW: "? super T" (Action is contravariant)
        public static void ForEach<T>(IEnumerable<T> source, Action<T> action)
        {
            foreach (T item in source)
            {
                action(item);
            }
        }

        // NEW: "? extends BaseEntity" (IEnumerable is covariant), returns text instead of printing
        public static string BuildSummary(IEnumerable<BaseEntity> list)
        {
            StringBuilder text = new StringBuilder();

            foreach (BaseEntity item in list)
            {
                text.AppendLine("  " + item.GetSummary());
            }

            if (text.Length == 0)
            {
                text.AppendLine("  (no records)");
            }

            return text.ToString();
        }

        // NEW: unbounded wildcard "?", counts a collection of ANY type
        public static int CountAll(IEnumerable list)
        {
            int count = 0;

            foreach (object item in list)
            {
                count++;
            }

            return count;
        }

        // CHANGED: these two now just call BuildSummary (ConsoleMenu still uses them)
        public static void PrintList<T>(List<T> list) where T : BaseEntity
        {
            Console.Write(BuildSummary(list));
        }

        public static void ShowAll(IEnumerable<BaseEntity> list)
        {
            Console.Write(BuildSummary(list));
        }
    }
}