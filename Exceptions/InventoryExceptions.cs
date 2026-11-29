using System;

namespace InventorySystem.Exceptions
{
    //Parent of all our custom exceptions
    public class InventoryException : Exception
    {
        public InventoryException(string message) : base(message)
        {
        }
    }

    //Thrown when an ID already exists
    public class DuplicateItemException : InventoryException
    {
        public DuplicateItemException(string id) : base("An item with ID " + id + " already exists.")
        {
        }
    }

    //Thrown when a deduction would make the stock negative
    public class InsufficientStockException : InventoryException
    {
        public InsufficientStockException(string name, int available, int requested)
            : base("Not enough stock for " + name + ". Available: " + available + ", requested: " + requested + ".")
        {
        }
    }

    //Thrown for empty fields, negative numbers, or wrong input
    public class InvalidInputException : InventoryException
    {
        public InvalidInputException(string message) : base(message)
        {
        }
    }

    //Thrown when a record cannot be found
    public class RecordNotFoundException : InventoryException
    {
        public RecordNotFoundException(string id) : base("No record found with ID " + id + ".")
        {
        }
    }
}
