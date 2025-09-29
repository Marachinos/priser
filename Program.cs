using System;
using System.Globalization;

namespace prices
{
    internal class Program
    {
        static double CalculateTotal(string product, double price, int quantity, double tax = 0.25)
        {
            double total = (price * quantity) * (1 + tax);
            return total;
        }
        static void Main(string[] args)
        {
            //Fråga om vilken vara som köpts
            Console.WriteLine("Vad har du köpt för vara?");
            string product = Console.ReadLine();
            //Fråga om antal som köpts
            Console.WriteLine("Hur många köpte du?");
            int quantity = Convert.ToInt32(Console.ReadLine());
            //Fråga vad kostade varan per styck
            Console.WriteLine("Vad kostade varan per styck?");
            double price = Convert.ToDouble(Console.ReadLine());
                double total = CalculateTotal(product, price, quantity);
                double totalExcl = price * quantity;
            //Skriv ut kvitto
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("--------------------- Kvitto --------------------");
            Console.ResetColor();
            Console.WriteLine($"Du har köpt {quantity} st {product} för {total.ToString("C", CultureInfo.GetCultureInfo("sv-SE"))} inkl. moms.");
            Console.WriteLine($"Du har köpt {quantity} st {product} för {totalExcl.ToString("C", CultureInfo.GetCultureInfo("sv-SE"))} exkl. moms.");
            Console.WriteLine($"Moms: {(total - totalExcl).ToString("C", CultureInfo.GetCultureInfo("sv-SE"))}");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("----------------- Slut på kvittot ---------------");
            Console.ResetColor();
        }    
    }
}
