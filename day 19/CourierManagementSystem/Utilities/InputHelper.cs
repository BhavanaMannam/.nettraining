using System;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        public static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.WriteLine("Input cannot be empty. Please try again.");
            }
        }

        public static double ReadDouble(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    return double.Parse(input ?? string.Empty);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Invalid numeric format. Please enter a valid number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: Number is too large or too small. Please enter a valid number.");
                }
            }
        }

        public static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    return decimal.Parse(input ?? string.Empty);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Invalid currency/decimal format. Please enter a valid amount.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: Amount exceeds valid range.");
                }
            }
        }

        public static int ReadInt(string prompt)
        {
            while (true)
            {
                try
                {
                    Console.Write(prompt);
                    string? input = Console.ReadLine();
                    return int.Parse(input ?? string.Empty);
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a valid integer.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Error: Integer value is out of range.");
                }
            }
        }
    }
}
