using System.Collections.Generic;
using InventorySystem.Models;

namespace InventorySystem.Generics
{
    //Wildcard (? super T) in C#: IComparer<in T> is contravariant,
    //so this comparer for BaseEntity can also sort a List<PharmacyItem>
    public class IdComparer : IComparer<BaseEntity>
    {
        public int Compare(BaseEntity x, BaseEntity y)
        {
            return string.Compare(x.Id, y.Id);
        }
    }

    public class NameComparer : IComparer<PharmacyItem>
    {
        public int Compare(PharmacyItem x, PharmacyItem y)
        {
            return string.Compare(x.Name, y.Name);
        }
    }

    public class PriceComparer : IComparer<PharmacyItem>
    {
        public int Compare(PharmacyItem x, PharmacyItem y)
        {
            return x.Price.CompareTo(y.Price);
        }
    }

    public class QuantityComparer : IComparer<PharmacyItem>
    {
        public int Compare(PharmacyItem x, PharmacyItem y)
        {
            return x.Quantity.CompareTo(y.Quantity);
        }
    }
}
