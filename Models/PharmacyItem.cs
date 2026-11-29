using InventorySystem.Validation;

namespace InventorySystem.Models
{
    public class PharmacyItem : BaseEntity
    {
        private string name;
        private decimal price;
        private int quantity;
        private string categoryId;

        //Items with this quantity or lower are low stock
        public const int LowStockThreshold = 5;

        public string Name
        {
            get { return name; }
            set { name = Validator.RequireText(value, "Item name"); }
        }

        public decimal Price
        {
            get { return price; }
            set { price = Validator.NonNegative(value, "Price"); }
        }

        public int Quantity
        {
            get { return quantity; }
            set { quantity = Validator.NonNegative(value, "Quantity"); }
        }

        public string CategoryId
        {
            get { return categoryId; }
            set { categoryId = value; }
        }

        public bool IsOutOfStock
        {
            get { return Quantity == 0; }
        }

        public bool IsLowStock
        {
            get { return Quantity > 0 && Quantity <= LowStockThreshold; }
        }

        public decimal TotalValue
        {
            get { return Price * Quantity; }
        }

        //The ID is checked and changed to uppercase before saving (med-001 becomes MED-001)
        public PharmacyItem(string id, string name, decimal price, int quantity, string categoryId)
            : base(Validator.NormalizeItemId(id))
        {
            this.Name = name;
            this.Price = price;
            this.Quantity = quantity;
            this.CategoryId = categoryId;
        }

        public override string GetSummary()
        {
            return "[" + Id + "] " + Name + " | PHP " + Price + " | Qty: " + Quantity;
        }
    }
}
