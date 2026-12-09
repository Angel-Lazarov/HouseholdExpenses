
using HouseholdExpenses.Commands;
using HouseholdExpenses.Models;
using HouseholdExpenses.Services;
using HouseholdExpenses.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace HouseholdExpenses.ViewModels
{
	public class HomeViewModel : ViewModelBase
	{
		private readonly ExpenseService _expenseService;
		private readonly IServiceProvider _serviceProvider;

		private decimal _monthlyExpensesTotal;

		public string CurrentMonth =>
			DateTime.Now.ToString(
				"MMMM yyyy",
				new CultureInfo("bg-BG"));

		public decimal MonthlyExpensesTotal
		{
			get => _monthlyExpensesTotal;
			set
			{
				if (_monthlyExpensesTotal == value)
					return;

				_monthlyExpensesTotal = value;
				OnPropertyChanged();
			}
		}

		public RelayCommand AddExpenseCommand { get; }

		public HomeViewModel(
			ExpenseService expenseService,
			IServiceProvider serviceProvider)
		{
			_expenseService = expenseService;
			_serviceProvider = serviceProvider;

			AddExpenseCommand = new RelayCommand(
				async () => await AddExpenseAsync());
		}

		private async Task AddExpenseAsync()
		{
			var window = _serviceProvider
				.GetRequiredService<AddExpenseWindow>();

			window.Owner = Application.Current.MainWindow;

			if (window.ShowDialog() == true)
				await LoadDataAsync();
		}

		public async Task LoadDataAsync()
		{
			DateOnly today = DateOnly.FromDateTime(DateTime.Today);

			List<Expense> expenses =
				await _expenseService.GetByMonthAsync(
					today.Year,
					today.Month);

			MonthlyExpensesTotal =
				expenses.Sum(e => e.TotalAmount);
		}
	}
}
