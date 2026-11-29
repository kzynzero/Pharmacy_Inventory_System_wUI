using InventorySystem.Exceptions;

namespace InventorySystem.Validation
{
    public static class Validator
    {
        public const string ItemIdFormat = "LETTERS-NUMBERS, e.g. MED-001 (2-4 letters, hyphen, 3-5 digits)";

        //Checks the item ID format and returns it in uppercase
        public static string NormalizeItemId(string id)
        {
            if (id == null || id.Trim() == "")
            {
                throw new InvalidInputException("Item ID is required.");
            }

            string cleaned = id.Trim().ToUpper();
            string[] parts = cleaned.Split('-');
            bool valid = true;

            if (parts.Length != 2)
            {
                valid = false;
            }
            else
            {
                string letters = parts[0];
                string numbers = parts[1];

                if (letters.Length < 2 || letters.Length > 4)
                {
                    valid = false;
                }

                if (numbers.Length < 3 || numbers.Length > 5)
                {
                    valid = false;
                }

                foreach (char c in letters)
                {
                    if (!char.IsLetter(c))
                    {
                        valid = false;
                    }
                }

                foreach (char c in numbers)
                {
                    if (!char.IsDigit(c))
                    {
                        valid = false;
                    }
                }
            }

            if (!valid)
            {
                throw new InvalidInputException("Invalid item ID '" + id.Trim() + "'. Use the format " + ItemIdFormat + ".");
            }

            return cleaned;
        }

        //Checks that a text field is not empty
        public static string RequireText(string value, string fieldName)
        {
            if (value == null || value.Trim() == "")
            {
                throw new InvalidInputException(fieldName + " is required.");
            }

            return value.Trim();
        }

        //Checks that a decimal is not negative
        public static decimal NonNegative(decimal value, string fieldName)
        {
            if (value < 0)
            {
                throw new InvalidInputException(fieldName + " cannot be negative.");
            }

            return value;
        }

        //Checks that an int is not negative
        public static int NonNegative(int value, string fieldName)
        {
            if (value < 0)
            {
                throw new InvalidInputException(fieldName + " cannot be negative.");
            }

            return value;
        }
    }
}
