using System;
using System.Collections.Generic;
using InventorySystem.Exceptions;
using InventorySystem.Generics;
using InventorySystem.Models;
using InventorySystem.Services;
using InventorySystem.Validation;

namespace InventorySystem
{
    //MEMBER 5: old console menu (the Windows Form in the UI folder is now the main program)
    internal class ConsoleMenu
    {
        static PharmacyItemService Inventory = new PharmacyItemService();
        static TransactionLog Log = new TransactionLog();
        static StockService Stock = new StockService(Inventory, Log);

        public static void Run()
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==================================================");
                Console.WriteLine("||     PHARMACY INVENTORY MANAGEMENT SYSTEM     ||");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Add item");
                Console.WriteLine("2. View items (edit / delete from here)");
                Console.WriteLine("3. Search item");
                Console.WriteLine("4. Sort items");
                Console.WriteLine("5. Add stock");
                Console.WriteLine("6. Deduct stock");
                Console.WriteLine("7. Low-stock / out-of-stock report");
                Console.WriteLine("8. Total items and inventory value");
                Console.WriteLine("9. Transaction history");
                Console.WriteLine("10. View categories");
                Console.WriteLine("0. Exit");

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddItem();
                            break;
                        case "2":
                            ShowItemList();
                            break;
                        case "3":
                            SearchItem();
                            break;
                        case "4":
                            SortItems();
                            break;
                        case "5":
                            StockIn();
                            break;
                        case "6":
                            StockOut();
                            break;
                        case "7":
                            Console.WriteLine("\nLow stock:");
                            PrintItems(Inventory.LowStock());
                            Console.WriteLine("\nOut of stock:");
                            PrintItems(Inventory.OutOfStock());
                            break;
                        case "8":
                            Console.WriteLine("Total items: " + Inventory.TotalItems());
                            Console.WriteLine("Total value: PHP " + Inventory.TotalInventoryValue().ToString("N2"));
                            break;
                        case "9":
                            Console.WriteLine("\nTransaction history:");
                            GenericHelpers.ShowAll(Log.GetHistory());
                            break;
                        case "10":
                            Console.WriteLine("\nCategories:");
                            GenericHelpers.PrintList(Inventory.GetCategories());
                            break;
                        case "0":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (InventoryException ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        //Add a new item
        static void AddItem()
        {
            Console.WriteLine("Item ID format: " + Validator.ItemIdFormat);
            string id = Validator.NormalizeItemId(Ask("Enter item ID: "));

            //Check for a duplicate right away
            if (Inventory.Items.Exists(id))
            {
                throw new DuplicateItemException(id);
            }

            string name = Ask("Enter item name (brand/generic): ");
            decimal price = AskDecimal("Enter price: ");
            int qty = AskInt("Enter initial quantity: ");
            string categoryId = ChooseCategory(null);

            Inventory.AddItem(new PharmacyItem(id, name, price, qty, categoryId));
            Console.WriteLine("Item " + id + " added.");
        }

        //Shows the item list, edit and delete can be done from here
        static void ShowItemList()
        {
            bool inList = true;

            while (inList)
            {
                List<PharmacyItem> list = Inventory.SortByName();
                Console.WriteLine("\n----- PHARMACY ITEM LIST -----");
                PrintItems(list);

                if (list.Count == 0)
                {
                    return;
                }

                Console.Write("\n[E] Edit   [D] Delete   [B] Back : ");
                string action = Ask("").Trim().ToUpper();

                try
                {
                    if (action == "E")
                    {
                        EditItem();
                    }
                    else if (action == "D")
                    {
                        DeleteItem();
                    }
                    else if (action == "B")
                    {
                        inList = false;
                    }
                    else
                    {
                        Console.WriteLine("Please enter E, D, or B.");
                    }
                }
                catch (InventoryException ex)
                {
                    //Stay in the list so the user can try again
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        static void EditItem()
        {
            PharmacyItem item = Inventory.Items.GetById(AskId("Item ID to edit: "));
            Console.WriteLine("Editing " + item.Id + ". Press Enter to keep the current value.");

            string name = AskKeep("Item name [" + item.Name + "]: ", item.Name);
            decimal price = AskDecimalKeep("Price [" + item.Price.ToString("N2") + "]: ", item.Price);
            string categoryId = ChooseCategory(item.CategoryId);

            Inventory.UpdateItem(item.Id, name, price, categoryId);
            Console.WriteLine("Item updated.");
        }

        static void DeleteItem()
        {
            PharmacyItem item = Inventory.Items.GetById(AskId("Item ID to delete: "));
            string answer = Ask("Delete '" + item.Name + "' (" + item.Id + ")? (Y/N): ").Trim().ToUpper();

            if (answer == "Y")
            {
                Inventory.DeleteItem(item.Id);
                Console.WriteLine("Item deleted.");
            }
            else
            {
                Console.WriteLine("Delete cancelled.");
            }
        }

        static void StockIn()
        {
            string id = AskId("Item ID: ");
            int qty = AskInt("Quantity to add: ");
            Stock.AddStock(id, qty);
            Console.WriteLine("Stock added.");
        }

        static void StockOut()
        {
            string id = AskId("Item ID: ");
            int qty = AskInt("Quantity to deduct: ");
            Stock.DeductStock(id, qty);
            Console.WriteLine("Stock deducted.");
        }

        //Search items by ID or name
        static void SearchItem()
        {
            string keyword = Ask("Enter item ID or name to search: ");
            List<PharmacyItem> results = Inventory.SearchByIdOrName(keyword);

            Console.WriteLine("\n----- SEARCH RESULTS -----");

            if (results.Count == 0)
            {
                Console.WriteLine("No items found for '" + keyword.Trim() + "'.");
            }
            else
            {
                Console.WriteLine(results.Count + " item(s) found:");
                PrintItems(results);
            }
        }

        //Sort items by name, price, or stock quantity
        static void SortItems()
        {
            Console.WriteLine("\nSort items by:");
            Console.WriteLine("1. Name");
            Console.WriteLine("2. Price");
            Console.WriteLine("3. Stock quantity");
            string sortChoice = Ask("Choose: ").Trim();

            List<PharmacyItem> list = null;

            if (sortChoice == "1")
            {
                list = Inventory.SortByName();
            }
            else if (sortChoice == "2")
            {
                list = Inventory.SortByPrice();
            }
            else if (sortChoice == "3")
            {
                list = Inventory.SortByStock();
            }
            else
            {
                throw new InvalidInputException("Please choose 1, 2, or 3.");
            }

            //The sorted list is ascending (A-Z, lowest first), so reverse it for descending
            string order = Ask("[A] Ascending   [D] Descending (Enter = Ascending): ").Trim().ToUpper();

            if (order == "D")
            {
                list.Reverse();
            }
            else if (order != "A" && order != "")
            {
                throw new InvalidInputException("Please enter A or D.");
            }

            Console.WriteLine("\n----- SORTED ITEMS -----");
            PrintItems(list);
        }

        //The user picks a category number from the list
        //currentId is only used when editing (Enter keeps the old category)
        static string ChooseCategory(string currentId)
        {
            List<Category> categories = Inventory.GetCategories();

            while (true)
            {
                Console.WriteLine("Select a category:");

                for (int i = 0; i < categories.Count; i++)
                {
                    Console.WriteLine("  " + (i + 1) + ". " + categories[i].Name);
                }

                string input;

                if (currentId == null)
                {
                    input = Ask("Category number: ").Trim();
                }
                else
                {
                    input = Ask("Category number (Enter to keep '" + Inventory.GetCategoryName(currentId) + "'): ").Trim();
                }

                if (input == "" && currentId != null)
                {
                    return currentId;
                }

                int number = 0;
                bool valid = true;

                try
                {
                    number = Convert.ToInt32(input);
                }
                catch (FormatException)
                {
                    valid = false;
                }
                catch (OverflowException)
                {
                    valid = false;
                }

                if (valid && number >= 1 && number <= categories.Count)
                {
                    return categories[number - 1].Id;
                }

                Console.WriteLine("Invalid choice. Please pick a number from the list.");
            }
        }

        //Prints the items as a table
        static void PrintItems(List<PharmacyItem> items)
        {
            Console.WriteLine("ID".PadRight(10) + " " + "Item Name".PadRight(20) + " " + "Price".PadLeft(12) + " " + "Qty".PadLeft(5) + "  Category");

            if (items.Count == 0)
            {
                Console.WriteLine("  (no items)");
            }

            foreach (PharmacyItem item in items)
            {
                Console.WriteLine(item.Id.PadRight(10) + " " + item.Name.PadRight(20) + " " + item.Price.ToString("N2").PadLeft(12)
                    + " " + item.Quantity.ToString().PadLeft(5) + "  " + Inventory.GetCategoryName(item.CategoryId));
            }
        }

        //Input helpers
        static string Ask(string prompt)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (input == null)
            {
                input = "";
            }

            return input;
        }

        //For searching an existing item: trims and changes to uppercase (med-001 finds MED-001)
        static string AskId(string prompt)
        {
            return Ask(prompt).Trim().ToUpper();
        }

        static string AskKeep(string prompt, string current)
        {
            string input = Ask(prompt);

            if (input.Trim() == "")
            {
                return current;
            }

            return input;
        }

        static int AskInt(string prompt)
        {
            try
            {
                return Convert.ToInt32(Ask(prompt));
            }
            catch (FormatException)
            {
                throw new InvalidInputException("Please enter a whole number.");
            }
            catch (OverflowException)
            {
                throw new InvalidInputException("That number is too big.");
            }
        }

        static decimal AskDecimal(string prompt)
        {
            try
            {
                return Convert.ToDecimal(Ask(prompt));
            }
            catch (FormatException)
            {
                throw new InvalidInputException("Please enter a valid number.");
            }
            catch (OverflowException)
            {
                throw new InvalidInputException("That number is too big.");
            }
        }

        static decimal AskDecimalKeep(string prompt, decimal current)
        {
            string input = Ask(prompt);

            if (input.Trim() == "")
            {
                return current;
            }

            try
            {
                return Convert.ToDecimal(input);
            }
            catch (FormatException)
            {
                throw new InvalidInputException("Please enter a valid number.");
            }
            catch (OverflowException)
            {
                throw new InvalidInputException("That number is too big.");
            }
        }
    }
}
