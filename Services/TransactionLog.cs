using System.Collections.Generic;
using InventorySystem.Models;

namespace InventorySystem.Services
{
    //MEMBER 4: history of stock-in and stock-out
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

        //TODO (Member 4): GetHistoryForItem(string itemId)
    }
}
