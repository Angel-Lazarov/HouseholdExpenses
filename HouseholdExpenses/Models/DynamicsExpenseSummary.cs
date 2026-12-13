
namespace HouseholdExpenses.Models
{
	public class DynamicsExpenseSummary
	{
		public string PeriodLabel { get; set; } = string.Empty;

		public decimal TotalAmount { get; set; }
		public decimal MandatoryAmount { get; set; }
		public decimal AdditionalAmount { get; set; }

		public double TotalBarHeight { get; set; }
		public double MandatoryBarHeight { get; set; }
		public double AdditionalBarHeight { get; set; }
	}
}
