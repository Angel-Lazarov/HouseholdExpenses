using System;
using System.Collections.Generic;
using System.Text;

namespace HouseholdExpenses.Models
{
    public class Expense
    {
		public int Id { get; set; }

		public int ProductId { get; set; }
		public Product Product { get; set; } = null!;

		public DateOnly PurchaseDate { get; set; }

		public decimal Price { get; set; }
		public decimal Quantity { get; set; }

		public decimal TotalAmount => Price * Quantity;
	}
}
