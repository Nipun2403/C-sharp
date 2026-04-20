using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> items = new List<string>();
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Add Item");
            Console.WriteLine("2. Remove Item");
            Console.WriteLine("3. Display Items");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter item to add: ");
                    string itemToAdd = Console.ReadLine().Trim();

                    if (!string.IsNullOrEmpty(itemToAdd))
                    {
                        items.Add(itemToAdd.ToUpper());
                        Console.WriteLine("Item added!");
                    }
                    else
                    {
                        Console.WriteLine("Invalid input!");
                    }
                    break;

                case "2":
                    Console.Write("Enter item to remove: ");
                    string itemToRemove = Console.ReadLine().Trim().ToUpper();

                    if (items.Remove(itemToRemove))
                    {
                        Console.WriteLine("Item removed!");
                    }
                    else
                    {
                        Console.WriteLine("Item not found!");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n--- ITEMS ---");
                    if (items.Count == 0)
                    {
                        Console.WriteLine("List is empty.");
                    }
                    else
                    {
                        for (int i = 0; i < items.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {items[i]}");
                        }
                    }
                    break;

                case "4":
                    isRunning = false;
                    Console.WriteLine("Exiting...");
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}