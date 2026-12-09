using System;
using System.Collections.Generic;
using System.Text;

namespace HouseholdExpenses.Models
{
    public class Category
    {
		public int Id { get; set; }

		//„Храни“, „Транспорт“ или „Здраве“
		public string Name { get; set; } = string.Empty;
	}
}
