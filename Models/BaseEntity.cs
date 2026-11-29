using InventorySystem.Exceptions;

namespace InventorySystem.Models
{
    //Parent class of all records
    public abstract class BaseEntity : IEntity
    {
        private string id;

        public string Id
        {
            get { return id; }
            protected set
            {
                if (value == null || value.Trim() == "")
                {
                    throw new InvalidInputException("ID is required.");
                }

                id = value.Trim();
            }
        }

        protected BaseEntity(string id)
        {
            this.Id = id;
        }

        //Each child class will write its own summary
        public abstract string GetSummary();

        public override string ToString()
        {
            return GetSummary();
        }
    }
}
