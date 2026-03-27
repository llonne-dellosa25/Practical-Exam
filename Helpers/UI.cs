using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace InventoryManagementSystem
{
    public static class UI
    {

        public static void Header(string title)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(title.PadRight(52));
            Console.ResetColor();
        }

        public static void SubHeader(string text)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("\n  -- " + text + " --");
            Console.ResetColor();
        }

        public static void OK(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  [OK]  " + msg);
            Console.ResetColor();
        }

        public static void Err(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("  [ERR] " + msg);
            Console.ResetColor();
        }

        public static void Warn(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  [!!]  " + msg);
            Console.ResetColor();
        }

        public static void Line(string msg = "")
        {
            Console.WriteLine("        " + msg);
        }

        public static void Divider(int width = 62)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  " + new string('-', width));
            Console.ResetColor();
        }

        public static void MenuOpt(string key, string label)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write("  [" + key + "]");
            Console.ResetColor();
            Console.WriteLine("  " + label);
        }

        public static void PressAnyKey()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Press any key to continue...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

        public static string Read(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  " + prompt + ": ");
            Console.ResetColor();
            string val = Console.ReadLine();
            return val != null ? val.Trim() : string.Empty;
        }

        public static string ReadRequired(string prompt)
        {
            while (true)
            {
                string val = Read(prompt);
                if (!string.IsNullOrWhiteSpace(val)) return val;
                Err("This field is required. Please enter a value.");
            }
        }

        public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                string raw = Read(prompt);
                int val;
                if (int.TryParse(raw, out val) && val >= min && val <= max)
                    return val;

                string range = "";
                if (min != int.MinValue || max != int.MaxValue)
                    range = " between " + min + " and " + max;
                Err("Invalid input. Please enter a whole number" + range + ".");
            }
        }

        public static decimal ReadDecimal(string prompt, decimal min = 0m)
        {
            while (true)
            {
                string raw = Read(prompt);
                decimal val;
                if (decimal.TryParse(raw, out val) && val >= min)
                    return val;
                Err("Invalid input. Enter a number >= " + min + ".");
            }
        }

        public static bool Confirm(string question)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("  " + question + " (y/n): ");
            Console.ResetColor();
            string input = Console.ReadLine();
            return input != null && input.Trim().ToLower() == "y";
        }

        public static string ReadPassword(string prompt = "Password")
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("  " + prompt + ": ");
            Console.ResetColor();

            string pass = string.Empty;
            ConsoleKeyInfo key;
            do
            {
                key = Console.ReadKey(true);
                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    pass += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
                {
                    pass = pass.Substring(0, pass.Length - 1);
                    Console.Write("\b \b");
                }
            }
            while (key.Key != ConsoleKey.Enter);
            Console.WriteLine();
            return pass;
        }
    }
}
