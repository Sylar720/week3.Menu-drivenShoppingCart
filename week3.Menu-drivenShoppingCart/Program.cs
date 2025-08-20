using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week3.Menu_drivenShoppingCart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numOfBread = 0;
            int numOfLemon = 0;
            int numOfRootBeer = 0;  
            int numOfRavioli = 0;
            int numOfLime = 0;
            bool shopping = true;
            int totalItems = 0;
            //display the menu
            Console.WriteLine("Menu:\na. Bread - 5.99\nb. Lemon - 0.99\nc. Root Beer - 4.99\nd. Ravioli - 10.99\ne. Lime - 0.99\nf. Check cart\ng. Done shopping");
            Console.WriteLine("Please select an item by entering the corresponding letter:");
            //Allow the user to select items
            while (shopping)
            {
                switch (Console.ReadLine().ToLower())
                {
                    case "a":
                        totalItems++;
                        Console.WriteLine("You have selected Bread. Price: $5.99. Total items: " + totalItems + ".");
                        numOfBread++;
                        break;
                    case "b":
                        totalItems++;
                        Console.WriteLine("You have selected Lemon. Price: $0.99 Total items: " + totalItems + ".");
                        numOfLemon++;
                        break;
                    case "c":
                        totalItems++;
                        Console.WriteLine("You have selected Root Beer. Price: $4.99 Total items: " + totalItems + ".");
                        numOfRootBeer++;
                        break;
                    case "d":
                        totalItems++;
                        Console.WriteLine("You have selected Ravioli. Price: $10.99 Total items: " + totalItems + ".");
                        numOfRavioli++;
                        break;
                    case "e":
                        totalItems++;
                        Console.WriteLine("You have selected Lime. Price: $0.99 Total items: " + totalItems + ".");
                        numOfLime++;
                        break;
                    case "f":
                        Console.WriteLine($"Cart Summary:\nBread: {numOfBread}\nLemon: {numOfLemon}\nRoot Beer: {numOfRootBeer}\nRavioli: {numOfRavioli}\nLime: {numOfLime}");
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
            //calculate the total
            double total = (numOfBread * 5.99) + (numOfLemon * 0.99) + (numOfRootBeer * 4.99) + (numOfRavioli * 10.99) + (numOfLime * 0.99);
            Console.WriteLine("Your total is: $" + total + ". With tax, your total is: $" + (total * 1.08625) + ".");
        }
    }
}
