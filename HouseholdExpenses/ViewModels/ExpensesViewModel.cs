
using HouseholdExpenses.Commands;
using HouseholdExpenses.Services;
using HouseholdExpenses.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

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
		private ExpenseRowViewModel? _selectedExpense;

		public ExpensesViewModel(
			IServiceProvider serviceProvider,
			ExpenseService expenseService)
		{
			_serviceProvider = serviceProvider;
			_expenseService = expenseService;

			TodayExpenses = new ObservableCollection<ExpenseRowViewModel>();

			AddExpenseCommand = new RelayCommand(OpenAddExpenseWindow);

			RefreshCommand = new RelayCommand(
				async () => await LoadTodayExpensesAsync());

			EditExpenseCommand = new RelayCommand(
				async () => await EditSelectedExpenseAsync(),
				() => SelectedExpense != null);

			DeleteExpenseCommand = new RelayCommand(
				async () => await DeleteSelectedExpenseAsync(),
				() => SelectedExpense != null);
		}

		public string Title { get; } = "Разходи";

		public ObservableCollection<ExpenseRowViewModel> TodayExpenses { get; }

		public ICommand AddExpenseCommand { get; }
		public ICommand RefreshCommand { get; }
		public ICommand EditExpenseCommand { get; }
		public ICommand DeleteExpenseCommand { get; }

		public ExpenseRowViewModel? SelectedExpense
		{
			get => _selectedExpense;
			set
			{
				if (_selectedExpense == value)
					return;

				_selectedExpense = value;
				OnPropertyChanged();

				((RelayCommand)EditExpenseCommand).RaiseCanExecuteChanged();
				((RelayCommand)DeleteExpenseCommand).RaiseCanExecuteChanged();
			}
		}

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

		private async Task EditSelectedExpenseAsync()
		{
			if (SelectedExpense == null)
				return;

			var selectedId = SelectedExpense.Id;

			try
			{
				var window = _serviceProvider
					.GetRequiredService<AddExpenseWindow>();

				if (window.DataContext is not AddExpenseViewModel viewModel)
					throw new InvalidOperationException(
						"Не може да бъде зареден прозорецът за редактиране.");

				await viewModel.InitializeForEditAsync(selectedId);

				window.Owner = Application.Current.MainWindow;

				if (window.ShowDialog() == true)
				{
					SelectedExpense = null;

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

		private async Task DeleteSelectedExpenseAsync()
		{
			if (SelectedExpense == null)
				return;

			var selectedId = SelectedExpense.Id;
			var productName = SelectedExpense.ProductName;

			var result = MessageBox.Show(
				$"Сигурен ли си, че искаш да изтриеш разхода за „{productName}“?",
				"Изтриване на разход",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning);

			if (result != MessageBoxResult.Yes)
				return;

			try
			{
				await _expenseService.DeleteAsync(selectedId);

				SelectedExpense = null;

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
		public int Quantity { get; set; }
		public decimal TotalAmount { get; set; }
		public DateOnly PurchaseDate { get; set; }
	}
}
