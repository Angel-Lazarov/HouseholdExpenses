
using HouseholdExpenses.Commands;
using HouseholdExpenses.Services;
using HouseholdExpenses.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace HouseholdExpenses.ViewModels
{
	public class ExpensesViewModel : ViewModelBase
	{
		private readonly IServiceProvider _serviceProvider;
		private readonly ExpenseService _expenseService;

		private decimal _todayTotal;
		private bool _isLoading;
		private bool _reloadRequested;
		private string? _errorMessage;
		private string _statusMessage = string.Empty;

		public ExpensesViewModel(
			IServiceProvider serviceProvider,
			ExpenseService expenseService)
		{
			_serviceProvider = serviceProvider;
			_expenseService = expenseService;

			TodayExpenses = new ObservableCollection<ExpenseRowViewModel>();

			AddExpenseCommand = new RelayCommand(OpenAddExpenseWindow);

			EditExpenseCommand = new RelayCommand(
				async (id) => await EditExpenseAsync(Convert.ToInt32(id)),
				(id) => id != null);

			DeleteExpenseCommand = new RelayCommand(
				async (id) => await DeleteExpenseAsync(Convert.ToInt32(id)),
				(id) => id != null);
		}

		public string Title { get; } = "Разходи";

		public ObservableCollection<ExpenseRowViewModel> TodayExpenses { get; }

		public RelayCommand AddExpenseCommand { get; }
		public RelayCommand EditExpenseCommand { get; }
		public RelayCommand DeleteExpenseCommand { get; }

		public decimal TodayTotal
		{
			get => _todayTotal;
			private set
			{
				if (_todayTotal == value)
					return;

				_todayTotal = value;
				OnPropertyChanged();
			}
		}

		public bool IsLoading
		{
			get => _isLoading;
			private set
			{
				if (_isLoading == value)
					return;

				_isLoading = value;
				OnPropertyChanged();
			}
		}

		public string? ErrorMessage
		{
			get => _errorMessage;
			private set
			{
				if (_errorMessage == value)
					return;

				_errorMessage = value;
				OnPropertyChanged();
			}
		}

		public string StatusMessage
		{
			get => _statusMessage;
			private set
			{
				if (_statusMessage == value)
					return;

				_statusMessage = value;
				OnPropertyChanged();
			}
		}

		private void OpenAddExpenseWindow()
		{
			var window = _serviceProvider
				.GetRequiredService<AddExpenseWindow>();

			window.Owner = Application.Current.MainWindow;

			if (window.ShowDialog() == true)
				_ = LoadTodayExpensesAsync();
		}

		public async Task LoadTodayExpensesAsync()
		{
			if (IsLoading)
			{
				_reloadRequested = true;
				return;
			}

			do
			{
				_reloadRequested = false;
				IsLoading = true;
				ErrorMessage = null;
				StatusMessage = "Зареждане на разходите...";

				try
				{
					var expenses = await _expenseService.GetAllAsync();
					var today = DateOnly.FromDateTime(DateTime.Today);

					var todayExpenses = expenses
						.Where(e => e.PurchaseDate == today)
						.OrderByDescending(e => e.Id)
						.ToList();

					TodayExpenses.Clear();

					foreach (var expense in todayExpenses)
					{
						TodayExpenses.Add(new ExpenseRowViewModel
						{
							Id = expense.Id,
							ProductName = expense.Product?.Name ?? string.Empty,
							CategoryName = expense.Product?.Category?.Name ?? string.Empty,
							Price = expense.Price,
							Quantity = expense.Quantity,
							TotalAmount = expense.Price * expense.Quantity,
							PurchaseDate = expense.PurchaseDate
						});
					}

					TodayTotal = TodayExpenses.Sum(e => e.TotalAmount);

					StatusMessage = "Разходите са заредени.";
				}
				catch (Exception ex)
				{
					ErrorMessage = $"Грешка при зареждане: {ex.Message}";
					StatusMessage = ErrorMessage;
				}
				finally
				{
					IsLoading = false;
				}

			} while (_reloadRequested);
		}

		private async Task EditExpenseAsync(int expenseId)
		{
			try
			{
				var window = _serviceProvider
					.GetRequiredService<AddExpenseWindow>();

				if (window.DataContext is not AddExpenseViewModel viewModel)
					throw new InvalidOperationException(
						"Не може да бъде зареден прозорецът за редактиране.");

				await viewModel.InitializeForEditAsync(expenseId);

				window.Owner = Application.Current.MainWindow;

				if (window.ShowDialog() == true)
				{
					await LoadTodayExpensesAsync();

					if (ErrorMessage == null)
						StatusMessage = "Разходът е редактиран успешно.";
				}
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Грешка при редактиране: {ex.Message}";
				StatusMessage = ErrorMessage;
			}
		}

		private async Task DeleteExpenseAsync(int expenseId)
		{
			var expense = TodayExpenses
				.FirstOrDefault(e => e.Id == expenseId);

			if (expense == null)
				return;

			var result = MessageBox.Show(
				$"Сигурен ли си, че искаш да изтриеш разхода за „{expense.ProductName}“?",
				"Изтриване на разход",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning);

			if (result != MessageBoxResult.Yes)
				return;

			try
			{
				await _expenseService.DeleteAsync(expenseId);

				await LoadTodayExpensesAsync();

				if (ErrorMessage == null)
					StatusMessage = "Разходът е изтрит успешно.";
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Грешка при изтриване: {ex.Message}";
				StatusMessage = ErrorMessage;
			}
		}
	}

	public class ExpenseRowViewModel
	{
		public int Id { get; set; }
		public string ProductName { get; set; } = string.Empty;
		public string CategoryName { get; set; } = string.Empty;
		public decimal Price { get; set; }
		public decimal Quantity { get; set; }
		public decimal TotalAmount { get; set; }
		public DateOnly PurchaseDate { get; set; }
	}
}
