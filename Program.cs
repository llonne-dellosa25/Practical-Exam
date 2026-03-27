using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace InventoryManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                new Application().Run();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n  FATAL: " + ex.Message);
                Console.ResetColor();
                Environment.Exit(1);
            }
        }
    }
}
