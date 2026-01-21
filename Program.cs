using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Bank_Assignment
{
	internal class Program
	{
		static List<FoodItems> inventory = new List<FoodItems>();

		static void Main(string[] args)
		{
			bool running = true;

			while (running)
			{
				// Display menu
				Console.WriteLine("\n=== Food Bank Inventory System ===");
				Console.WriteLine("1. Add Food Item");
				Console.WriteLine("2. Delete Food Item");
				Console.WriteLine("3. Print List of Current Food Items");
				Console.WriteLine("4. Exit Program");
				Console.Write("Enter your choice: ");

				string choice = Console.ReadLine();

				switch (choice)
				{
					case "1":
						AddFoodItem();
						break;
					case "2":
						DeleteFoodItem();
						break;
					case "3":
						PrintInventory();
						break;
					case "4":
						running = false;
						Console.WriteLine("Exiting program. Goodbye!");
						break;
					default:
						Console.WriteLine("Invalid choice. Please enter 1-4.");
						break;
				}
			}
		}

		static void AddFoodItem()
		{
			Console.WriteLine("\n--- Add Food Item ---");

			// Get name
			Console.Write("Enter food name: ");
			string name = Console.ReadLine();

			// Get category
			Console.Write("Enter category (e.g., Canned Goods, Dairy, Produce): ");
			string category = Console.ReadLine();

			// Get quantity with validation
			int quantity = 0;
			bool validQuantity = false;
			while (!validQuantity)
			{
				Console.Write("Enter quantity: ");
				string quantityInput = Console.ReadLine();

				if (int.TryParse(quantityInput, out quantity) && quantity > 0)
				{
					validQuantity = true;
				}
				else
				{
					Console.WriteLine("Invalid quantity. Please enter a positive number.");
				}
			}

			// Get expiration date with validation
			DateTime expirationDate = DateTime.Now;
			bool validDate = false;
			while (!validDate)
			{
				Console.Write("Enter expiration date (MM/DD/YYYY): ");
				string dateInput = Console.ReadLine();

				if (DateTime.TryParse(dateInput, out expirationDate))
				{
					validDate = true;
				}
				else
				{
					Console.WriteLine("Invalid date format. Please use MM/DD/YYYY.");
				}
			}

			// Create and add the food item
			FoodItems newItem = new FoodItems(name, category, quantity, expirationDate);
			inventory.Add(newItem);

			Console.WriteLine($"\n'{name}' has been added to inventory!");
		}

		static void DeleteFoodItem()
		{
			Console.WriteLine("\n--- Delete Food Item ---");

			if (inventory.Count == 0)
			{
				Console.WriteLine("Inventory is empty. Nothing to delete.");
				return;
			}

			// Display current items with numbers
			Console.WriteLine("\nCurrent Inventory:");
			for (int i = 0; i < inventory.Count; i++)
			{
				Console.WriteLine($"{i + 1}. {inventory[i]}");
			}

			// Get item to delete
			Console.Write("\nEnter the number of the item to delete: ");
			string input = Console.ReadLine();

			if (int.TryParse(input, out int choice) && choice > 0 && choice <= inventory.Count)
			{
				string deletedName = inventory[choice - 1].Name;
				inventory.RemoveAt(choice - 1);
				Console.WriteLine($"\n'{deletedName}' has been removed from inventory.");
			}
			else
			{
				Console.WriteLine("Invalid selection. No item deleted.");
			}
		}

		static void PrintInventory()
		{
			Console.WriteLine("\n--- Current Inventory ---");

			if (inventory.Count == 0)
			{
				Console.WriteLine("Inventory is empty.");
				return;
			}

			Console.WriteLine($"\nTotal Items: {inventory.Count}\n");

			for (int i = 0; i < inventory.Count; i++)
			{
				Console.WriteLine($"{i + 1}. {inventory[i]}");
			}
		}
	}
}
