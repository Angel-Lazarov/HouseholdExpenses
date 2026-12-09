using HouseholdExpenses.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace HouseholdExpenses.Models
{
    public class Product
    {
		public int Id { get; set; }
		public string Name { get; set; } = string.Empty;

		public int CategoryId { get; set; }
		public Category Category { get; set; } = null!;

		public ExpenseType ExpenseType { get; set; }
		public PricingType PricingType { get; set; }
	}
}
