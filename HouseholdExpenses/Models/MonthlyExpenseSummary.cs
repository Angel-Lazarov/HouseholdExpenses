
using System;
using System.ComponentModel;

namespace HouseholdExpenses.Models
{
	public class MonthlyExpenseSummary : INotifyPropertyChanged
	{
		private decimal _totalAmount;
		private double _barHeight;

		public int Year { get; set; }

		public int Month { get; set; }

		public string MonthLabel { get; set; } = string.Empty;

		public decimal TotalAmount
		{
			get => _totalAmount;
			set
			{
				if (_totalAmount != value)
				{
					_totalAmount = value;
					OnPropertyChanged(nameof(TotalAmount));
				}
			}
		}

		public double BarHeight
		{
			get => _barHeight;
			set
			{
				if (Math.Abs(_barHeight - value) > 0.01)
				{
					_barHeight = value;
					OnPropertyChanged(nameof(BarHeight));
				}
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		private void OnPropertyChanged(string propertyName)
		{
			PropertyChanged?.Invoke(
				this,
				new PropertyChangedEventArgs(propertyName));
		}
	}
}
