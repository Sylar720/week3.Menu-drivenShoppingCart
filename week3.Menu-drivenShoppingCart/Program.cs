using System;
using System.Collections.Generic;

namespace week3.Menu_drivenShoppingCart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Map item codes to item names and prices
            var items = new Dictionary<string, (string Name, double Price)>
            {
                { "a", ("Bread", 5.99) },
                { "b", ("Lemon", 0.99) },
                { "c", ("Root Beer", 4.99) },
                { "d", ("Ravioli", 10.99) },
                { "e", ("Lime", 0.99) }
            };

            // Store quantities for each item
            var cart = new Dictionary<string, int>
            {
                { "a", 0 },
                { "b", 0 },
                { "c", 0 },
                { "d", 0 },
                { "e", 0 }
            };

            bool shopping = true;
            Console.WriteLine("Menu:\na. Bread - 5.99\nb. Lemon - 0.99\nc. Root Beer - 4.99\nd. Ravioli - 10.99\ne. Lime - 0.99\nf. Check cart\ng. Done shopping");
            Console.WriteLine("Please select an item by entering the corresponding letter:");

            while (shopping)
            {
                string input = Console.ReadLine().ToLower();
                if (items.ContainsKey(input))
                {
                    cart[input]++;
                    Console.WriteLine($"You have selected {items[input].Name}. Price: ${items[input].Price}");
                }
                else
                {
                    switch (input)
                    {
                        case "f":
                            Console.WriteLine("Cart Summary:");
                            foreach (var code in items.Keys)
                            {
                                Console.WriteLine($"{items[code].Name}: {cart[code]}");
                            }
                            break;
                        case "g":
                            Console.WriteLine("Thank you for shopping!");
                            shopping = false;
                            break;
                        default:
                            Console.WriteLine("Invalid selection.");
                            break;
                    }
                }
            }

            // Calculate the total
            double total = 0;
            foreach (var code in items.Keys)
            {
                total += cart[code] * items[code].Price;
            }
            Console.WriteLine("Your total is: $" + total + ". With tax, your total is: $" + (total * 1.08625) + ".");
        }
    }
}
