using System.Collections.Generic;
using InventorySystem.Exceptions;
using InventorySystem.Generics;
using InventorySystem.Models;
using InventorySystem.Validation;

namespace InventorySystem.Services
{
    //MEMBER 3: item CRUD, search, sorting, monitoring reports
    public class PharmacyItemService
    {
        public DataManager<PharmacyItem> Items = new DataManager<PharmacyItem>();
        public DataManager<Category> Categories = new DataManager<Category>();

        public PharmacyItemService()
        {
            SeedCategories();
        }

        //The categories the user can choose from
        private void SeedCategories()
        {
            string[] names = { "Pain Relievers & Fever", "Antibiotics", "Cough, Cold & Allergy", "Vitamins & Supplements",
                               "Digestive Health", "First Aid & Medical Supplies", "Personal Care", "Others" };

            for (int i = 0; i < names.Length; i++)
            {
                Categories.Add(new Category("CAT-" + (i + 1).ToString("00"), names[i]));
            }
        }

        public List<Category> GetCategories()
        {
            return Categories.GetAll();
        }

        public string GetCategoryName(string categoryId)
        {
            if (categoryId != null && Categories.Exists(categoryId))
            {
                return Categories.GetById(categoryId).Name;
            }

            return "-";
        }

        public void AddItem(PharmacyItem item)
        {
            RequireValidCategory(item.CategoryId);
            Items.Add(item);
        }

        //Edit name, price, and category (everything is checked first before changing)
        public void UpdateItem(string id, string name, decimal price, string categoryId)
        {
            PharmacyItem item = Items.GetById(id);
            Validator.RequireText(name, "Item name");
            Validator.NonNegative(price, "Price");
            RequireValidCategory(categoryId);

            item.Name = name;
            item.Price = price;
            item.CategoryId = categoryId;
        }

        public void DeleteItem(string id)
        {
            Items.Delete(id);
        }

        private void RequireValidCategory(string categoryId)
        {
            if (categoryId == null || !Categories.Exists(categoryId))
            {
                throw new InvalidInputException("Please select a valid category.");
            }
        }

        //Search by item ID or name (whole or part of it, upper or lower case)
        public List<PharmacyItem> SearchByIdOrName(string keyword)
        {
            Validator.RequireText(keyword, "Search keyword");
            string search = keyword.Trim().ToUpper();
            List<PharmacyItem> result = new List<PharmacyItem>();

            foreach (PharmacyItem item in Items.GetAll())
            {
                if (item.Id.ToUpper().Contains(search) || item.Name.ToUpper().Contains(search))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        //Sorting
        public List<PharmacyItem> SortById()
        {
            List<PharmacyItem> list = Items.GetAll();
            GenericHelpers.SortList<PharmacyItem>(list, new IdComparer());
            return list;
        }

        public List<PharmacyItem> SortByName()
        {
            List<PharmacyItem> list = Items.GetAll();
            GenericHelpers.SortList(list, new NameComparer());
            return list;
        }

        public List<PharmacyItem> SortByPrice()
        {
            List<PharmacyItem> list = Items.GetAll();
            GenericHelpers.SortList(list, new PriceComparer());
            return list;
        }

        public List<PharmacyItem> SortByStock()
        {
            List<PharmacyItem> list = Items.GetAll();
            GenericHelpers.SortList(list, new QuantityComparer());
            return list;
        }

        //Monitoring
        public List<PharmacyItem> InStock()
        {
            List<PharmacyItem> result = new List<PharmacyItem>();

            foreach (PharmacyItem item in Items.GetAll())
            {
                if (item.Quantity > 0)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public List<PharmacyItem> OutOfStock()
        {
            List<PharmacyItem> result = new List<PharmacyItem>();

            foreach (PharmacyItem item in Items.GetAll())
            {
                if (item.IsOutOfStock)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public List<PharmacyItem> LowStock()
        {
            List<PharmacyItem> result = new List<PharmacyItem>();

            foreach (PharmacyItem item in Items.GetAll())
            {
                if (item.IsLowStock)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public int TotalItems()
        {
            return Items.Count;
        }

        public decimal TotalInventoryValue()
        {
            decimal total = 0;

            foreach (PharmacyItem item in Items.GetAll())
            {
                total += item.TotalValue;
            }

            return total;
        }
    }
}
