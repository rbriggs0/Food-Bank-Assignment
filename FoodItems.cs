using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Food_Bank_Assignment
{

    public class FoodItems
	{
        public string Name { get; set; }
		public string Category { get; set; }
		public int Quantity { get; set; }
		public DateTime ExpirationDate { get; set; }

		// Constructor
		public FoodItems(string name, string category, int quantity, DateTime expirationDate)
		{
			Name = name;
			Category = category;
			Quantity = quantity;
			ExpirationDate = expirationDate;
		}

		// Optional: Override ToString for easy printing
		public override string ToString()
		{
			return $"{Name} | Category: {Category} | Quantity: {Quantity} | Expires: {ExpirationDate.ToShortDateString()}";
		}
	}
}
