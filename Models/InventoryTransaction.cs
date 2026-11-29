using System;

namespace InventorySystem.Models
{
    //Parent class of stock-in and stock-out
    public abstract class InventoryTransaction : BaseEntity
    {
        private string itemId;
        private int quantity;
        private DateTime date;

        public string ItemId
        {
            get { return itemId; }
        }

        public int Quantity
        {
            get { return quantity; }
        }

        public DateTime Date
        {
            get { return date; }
        }

        protected InventoryTransaction(string id, string itemId, int quantity) : base(id)
        {
            this.itemId = itemId;
            this.quantity = quantity;
            this.date = DateTime.Now;
        }

        //Child classes will override this
        public abstract string GetTransactionType();

        public override string GetSummary()
        {
            return date.ToString("yyyy-MM-dd HH:mm") + " | " + GetTransactionType() + " | Item: " + itemId + " | Qty: " + quantity;
        }
    }

    public class StockInTransaction : InventoryTransaction
    {
        public StockInTransaction(string id, string itemId, int quantity) : base(id, itemId, quantity)
        {
        }

        public override string GetTransactionType()
        {
            return "STOCK-IN";
        }
    }

    public class StockOutTransaction : InventoryTransaction
    {
        public StockOutTransaction(string id, string itemId, int quantity) : base(id, itemId, quantity)
        {
        }

        public override string GetTransactionType()
        {
            return "STOCK-OUT";
        }
    }
}
