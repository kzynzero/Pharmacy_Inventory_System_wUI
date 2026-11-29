using InventorySystem.Validation;

namespace InventorySystem.Models
{
    public class Category : BaseEntity
    {
        private string name;

        public string Name
        {
            get { return name; }
            set { name = Validator.RequireText(value, "Category name"); }
        }

        public Category(string id, string name) : base(id)
        {
            this.Name = name;
        }

        public override string GetSummary()
        {
            return "[" + Id + "] " + Name;
        }
    }
}
