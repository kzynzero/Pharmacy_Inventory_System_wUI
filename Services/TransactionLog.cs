using InventorySystem.Generics;
using System.Collections.Generic;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    /// <summary>History of stock-in and stock-out transactions.</summary>
    public class TransactionLog
    {
        //LinkedList keeps the transactions in the order they happened
        private LinkedList<InventoryTransaction> history = new LinkedList<InventoryTransaction>();
        private int counter = 0;

        public string NextId()
        {
            counter++;
            return "T" + counter.ToString("0000");
        }

        public void Record(InventoryTransaction transaction)
        {
            history.AddLast(transaction);
        }

        public LinkedList<InventoryTransaction> GetHistory()
        {
            return history;
        }

        public List<InventoryTransaction> GetHistoryForItem(string itemId)
        {
            return GenericHelpers.Filter(history, t => t.ItemId == itemId);
        }
    }
}
