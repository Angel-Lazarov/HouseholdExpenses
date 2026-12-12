
using HouseholdExpenses.Commands;
using HouseholdExpenses.Enums;
using HouseholdExpenses.Models;
using HouseholdExpenses.Services;
using HouseholdExpenses.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
		private decimal _mandatoryExpenses;
		private decimal _additionalExpenses;

		private string _comparisonText = string.Empty;
		private string _comparisonColor = "#718096";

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

		public decimal MandatoryExpenses
		{
			get => _mandatoryExpenses;
			set
			{
				if (_mandatoryExpenses == value)
					return;

				_mandatoryExpenses = value;
				OnPropertyChanged();
			}
		}

		public decimal AdditionalExpenses
		{
			get => _additionalExpenses;
			set
			{
				if (_additionalExpenses == value)
					return;

				_additionalExpenses = value;
				OnPropertyChanged();
			}
		}

		public string ComparisonText
		{
			get => _comparisonText;
			set
			{
				if (_comparisonText == value)
					return;

				_comparisonText = value;
				OnPropertyChanged();
			}
		}

		public string ComparisonColor
		{
			get => _comparisonColor;
			set
			{
				if (_comparisonColor == value)
					return;

				_comparisonColor = value;
				OnPropertyChanged();
			}
		}

		public ObservableCollection<CategoryExpenseSummary>
			CategorySummaries
		{ get; } = new();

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

			OnPropertyChanged(nameof(CurrentMonth));

			// Разходи за текущия месец
			List<Expense> currentMonthExpenses =
				await _expenseService.GetByMonthAsync(
					today.Year,
					today.Month);

			MonthlyExpensesTotal =
				currentMonthExpenses.Sum(e => e.TotalAmount);

			MandatoryExpenses =
				currentMonthExpenses
					.Where(e => e.Product.ExpenseType == ExpenseType.Mandatory)
					.Sum(e => e.TotalAmount);

			AdditionalExpenses =
				currentMonthExpenses
					.Where(e => e.Product.ExpenseType == ExpenseType.Additional)
					.Sum(e => e.TotalAmount);

			UpdateCategorySummaries(currentMonthExpenses);

			// Сравнение с предходния месец
			await UpdateMonthlyComparisonAsync(
				currentMonthExpenses,
				today);
		}

		private void UpdateCategorySummaries(
			List<Expense> expenses)
		{
			CategorySummaries.Clear();

			var categories = expenses
				.GroupBy(e => e.Product.Category.Name)
				.Select(g => new
				{
					CategoryName = g.Key,
					TotalAmount = g.Sum(e => e.TotalAmount)
				})
				.OrderByDescending(g => g.TotalAmount)
				.ToList();

			foreach (var category in categories)
			{
				double percentage = MonthlyExpensesTotal > 0
					? (double)(category.TotalAmount / MonthlyExpensesTotal * 100)
					: 0;

				CategorySummaries.Add(
					new CategoryExpenseSummary
					{
						CategoryName = category.CategoryName,
						TotalAmount = category.TotalAmount,
						Percentage = percentage
					});
			}
		}

		private async Task UpdateMonthlyComparisonAsync(
			List<Expense> currentMonthExpenses,
			DateOnly today)
		{
			// Разходи за текущия месец от първо число до днес
			DateOnly currentMonthStart =
				new DateOnly(today.Year, today.Month, 1);

			decimal currentPeriodTotal = currentMonthExpenses
				.Where(e =>
					e.PurchaseDate >= currentMonthStart &&
					e.PurchaseDate <= today)
				.Sum(e => e.TotalAmount);

			// Начало на предходния месец
			DateOnly previousMonthStart =
				currentMonthStart.AddMonths(-1);

			// Всички разходи за целия предходен месец
			List<Expense> previousMonthExpenses =
				await _expenseService.GetByMonthAsync(
					previousMonthStart.Year,
					previousMonthStart.Month);

			decimal previousMonthTotal =
				previousMonthExpenses.Sum(e => e.TotalAmount);

			// Няма база за сравнение
			if (previousMonthTotal == 0)
			{
				ComparisonColor = "#718096";

				ComparisonText = currentPeriodTotal == 0
					? "Няма разходи за сравнение."
					: "Няма база за сравнение с предходния месец.";

				return;
			}

			// Процентна разлика спрямо целия предходен месец
			decimal changePercentage =
				((currentPeriodTotal - previousMonthTotal)
				 / previousMonthTotal) * 100;

			if (changePercentage > 0)
			{
				ComparisonColor = "#D97757";

				ComparisonText =
					$"↑ {changePercentage:N1}% повече спрямо предходния месец";
			}
			else if (changePercentage < 0)
			{
				ComparisonColor = "#26966B";

				ComparisonText =
					$"↓ {Math.Abs(changePercentage):N1}% по-малко спрямо предходния месец";
			}
			else
			{
				ComparisonColor = "#718096";

				ComparisonText =
					"Без промяна спрямо предходния месец.";
			}
		}
	}

	public class CategoryExpenseSummary
	{
		public string CategoryName { get; set; } = string.Empty;

		public decimal TotalAmount { get; set; }

		public double Percentage { get; set; }
	}
}
