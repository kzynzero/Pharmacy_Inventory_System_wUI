using InventorySystem.Exceptions;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    //MEMBER 4: add and deduct stock, no negative stock
    public class StockService
    {
        private PharmacyItemService inventory;
        private TransactionLog log;

        public StockService(PharmacyItemService inventory, TransactionLog log)
        {
            this.inventory = inventory;
            this.log = log;
        }

        public void AddStock(string itemId, int qty)
        {
            if (qty <= 0)
            {
                throw new InvalidInputException("Quantity must be greater than zero.");
            }

            PharmacyItem item = inventory.Items.GetById(itemId);
            item.Quantity = item.Quantity + qty;
            log.Record(new StockInTransaction(log.NextId(), itemId, qty));
        }

        public void DeductStock(string itemId, int qty)
        {
            if (qty <= 0)
            {
                throw new InvalidInputException("Quantity must be greater than zero.");
            }

            PharmacyItem item = inventory.Items.GetById(itemId);

            if (qty > item.Quantity)
            {
                throw new InsufficientStockException(item.Name, item.Quantity, qty);
            }

            item.Quantity = item.Quantity - qty;
            log.Record(new StockOutTransaction(log.NextId(), itemId, qty));
        }
    }
}
