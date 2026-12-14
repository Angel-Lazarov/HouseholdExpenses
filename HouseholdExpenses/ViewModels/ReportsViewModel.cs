
using HouseholdExpenses.Commands;
using HouseholdExpenses.Enums;
using HouseholdExpenses.Models;
using HouseholdExpenses.Services;
using HouseholdExpenses.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;

namespace HouseholdExpenses.ViewModels
{
	public class ReportsViewModel : ViewModelBase
	{
		private readonly ExpenseService _expenseService;
		private readonly IServiceProvider _serviceProvider;

		private List<Expense> _allExpenses = new();
		private List<Expense> _filteredExpenses = new();

		private DateTime? _fromDate;
		private DateTime? _toDate;

		private decimal _totalExpenses;
		private decimal _mandatoryExpenses;
		private decimal _additionalExpenses;
		private decimal _mandatoryPercentage;
		private decimal _additionalPercentage;

		private string _statusMessage = string.Empty;

		private Product? _selectedProduct;
		private decimal _productTotalAmount;
		private decimal _productTotalQuantity;

		private string _productSearchText = string.Empty;
		private string _selectedExpenseCategory = "Всички категории";

		private decimal _allExpensesFilteredTotalAmount;
		private int _allExpensesFilteredCount;
		private bool _isProductFilterActive;

		private bool _isDynamicsSingleDay;
		private string _dynamicsPeriodLabel = string.Empty;
		private int _dynamicsColumnCount = 1;

		private const string AllCategories = "Всички категории";

		public string Title { get; } = "Справки";

		public ObservableCollection<Expense> FilteredExpenses { get; }
			= new();

		public ObservableCollection<Expense> AllExpensesFiltered { get; }
			= new();

		public ObservableCollection<string> ExpenseCategoryOptions { get; }
			= new();

		public ObservableCollection<CategoryExpenseSummary> CategorySummaries { get; }
			= new();

		public ObservableCollection<MonthlyExpenseSummary> MonthlySummaries { get; }
			= new();

		public ObservableCollection<DynamicsExpenseSummary> DynamicsSummaries { get; }
			= new();

		public bool IsDynamicsSingleDay
		{
			get => _isDynamicsSingleDay;
			private set
			{
				if (_isDynamicsSingleDay != value)
				{
					_isDynamicsSingleDay = value;
					OnPropertyChanged();
				}
			}
		}

		public string DynamicsPeriodLabel
		{
			get => _dynamicsPeriodLabel;
			private set
			{
				if (_dynamicsPeriodLabel != value)
				{
					_dynamicsPeriodLabel = value;
					OnPropertyChanged();
				}
			}
		}

		public int DynamicsColumnCount
		{
			get => _dynamicsColumnCount;
			private set
			{
				if (_dynamicsColumnCount != value)
				{
					_dynamicsColumnCount = value;
					OnPropertyChanged();
				}
			}
		}

		// Справка по продукт
		public ObservableCollection<Product> ProductOptions { get; }
			= new();

		public ObservableCollection<Expense> ProductExpenses { get; }
			= new();

		public RelayCommand TodayCommand { get; }
		public RelayCommand ThisWeekCommand { get; }
		public RelayCommand ThisMonthCommand { get; }
		public RelayCommand ThisYearCommand { get; }
		public RelayCommand EntirePeriodCommand { get; }
		public RelayCommand ApplyCommand { get; }

		public RelayCommand EditCommand { get; }
		public RelayCommand DeleteCommand { get; }

		public RelayCommand ClearExpenseFiltersCommand { get; }

		public DateTime? FromDate
		{
			get => _fromDate;
			set
			{
				if (_fromDate != value)
				{
					_fromDate = value;
					OnPropertyChanged();
				}
			}
		}

		public DateTime? ToDate
		{
			get => _toDate;
			set
			{
				if (_toDate != value)
				{
					_toDate = value;
					OnPropertyChanged();
				}
			}
		}

		public decimal TotalExpenses
		{
			get => _totalExpenses;
			private set
			{
				if (_totalExpenses != value)
				{
					_totalExpenses = value;
					OnPropertyChanged();
				}
			}
		}

		public decimal MandatoryExpenses
		{
			get => _mandatoryExpenses;
			private set
			{
				if (_mandatoryExpenses != value)
				{
					_mandatoryExpenses = value;
					OnPropertyChanged();
				}
			}
		}

		public decimal AdditionalExpenses
		{
			get => _additionalExpenses;
			private set
			{
				if (_additionalExpenses != value)
				{
					_additionalExpenses = value;
					OnPropertyChanged();
				}
			}
		}

		public decimal MandatoryPercentage
		{
			get => _mandatoryPercentage;
			private set
			{
				if (_mandatoryPercentage != value)
				{
					_mandatoryPercentage = value;
					OnPropertyChanged();
				}
			}
		}

		public decimal AdditionalPercentage
		{
			get => _additionalPercentage;
			private set
			{
				if (_additionalPercentage != value)
				{
					_additionalPercentage = value;
					OnPropertyChanged();
				}
			}
		}

		public string StatusMessage
		{
			get => _statusMessage;
			private set
			{
				if (_statusMessage != value)
				{
					_statusMessage = value;
					OnPropertyChanged();
				}
			}
		}

		public string ProductSearchText
		{
			get => _productSearchText;
			set
			{
				if (_productSearchText != value)
				{
					_productSearchText = value;
					OnPropertyChanged();

					ApplyExpenseFilters();
				}
			}
		}

		public string SelectedExpenseCategory
		{
			get => _selectedExpenseCategory;
			set
			{
				if (_selectedExpenseCategory != value)
				{
					_selectedExpenseCategory = value;
					OnPropertyChanged();

					ApplyExpenseFilters();
				}
			}
		}

		// Обобщение на филтрираните разходи
		public decimal AllExpensesFilteredTotalAmount
		{
			get => _allExpensesFilteredTotalAmount;
			private set
			{
				if (_allExpensesFilteredTotalAmount != value)
				{
					_allExpensesFilteredTotalAmount = value;
					OnPropertyChanged();
				}
			}
		}

		public int AllExpensesFilteredCount
		{
			get => _allExpensesFilteredCount;
			private set
			{
				if (_allExpensesFilteredCount != value)
				{
					_allExpensesFilteredCount = value;
					OnPropertyChanged();
					OnPropertyChanged(nameof(AllExpensesFilteredCountText));
				}
			}
		}

		public string AllExpensesFilteredCountText =>
			AllExpensesFilteredCount == 1
				? "1 покупка"
				: $"{AllExpensesFilteredCount} покупки";

		public bool IsProductFilterActive
		{
			get => _isProductFilterActive;
			private set
			{
				if (_isProductFilterActive != value)
				{
					_isProductFilterActive = value;
					OnPropertyChanged();
				}
			}
		}

		public Product? SelectedProduct
		{
			get => _selectedProduct;
			set
			{
				if (_selectedProduct?.Id != value?.Id)
				{
					_selectedProduct = value;
					OnPropertyChanged();

					UpdateProductReport();
				}
			}
		}

		public decimal ProductTotalAmount
		{
			get => _productTotalAmount;
			private set
			{
				if (_productTotalAmount != value)
				{
					_productTotalAmount = value;
					OnPropertyChanged();
				}
			}
		}

		public decimal ProductTotalQuantity
		{
			get => _productTotalQuantity;
			private set
			{
				if (_productTotalQuantity != value)
				{
					_productTotalQuantity = value;
					OnPropertyChanged();
				}
			}
		}

		public ReportsViewModel(
			ExpenseService expenseService,
			IServiceProvider serviceProvider)
		{
			_expenseService = expenseService;
			_serviceProvider = serviceProvider;

			TodayCommand = new RelayCommand(SetToday);
			ThisWeekCommand = new RelayCommand(SetThisWeek);
			ThisMonthCommand = new RelayCommand(SetThisMonth);
			ThisYearCommand = new RelayCommand(SetThisYear);
			EntirePeriodCommand = new RelayCommand(SetEntirePeriod);
			ApplyCommand = new RelayCommand(ApplyFilter);

			EditCommand = new RelayCommand(
				async parameter => await EditExpenseAsync(parameter),
				parameter => parameter is Expense);

			DeleteCommand = new RelayCommand(
				async parameter => await DeleteExpenseAsync(parameter),
				parameter => parameter is Expense);

			ClearExpenseFiltersCommand =
				new RelayCommand(ClearExpenseFilters);

			ExpenseCategoryOptions.Add(AllCategories);

			SetThisMonth();
		}

		public async Task RefreshAsync()
		{
			await LoadExpensesAsync();

			if (string.IsNullOrEmpty(StatusMessage))
				StatusMessage = "Справките са заредени.";
		}

		private async Task LoadExpensesAsync()
		{
			try
			{
				_allExpenses = await _expenseService.GetAllAsync();

				UpdateProductOptions();

				ApplyFilter();
			}
			catch (Exception ex)
			{
				StatusMessage =
					$"Грешка при зареждане на справките: {ex.Message}";
			}
		}

		private void UpdateProductOptions()
		{
			int? selectedProductId = SelectedProduct?.Id;

			var products = _allExpenses
				.Where(e => e.Product != null)
				.GroupBy(e => e.ProductId)
				.Select(group => group.First().Product)
				.OrderBy(p => p.Name)
				.ToList();

			ProductOptions.Clear();

			foreach (var product in products)
				ProductOptions.Add(product);

			if (selectedProductId.HasValue)
			{
				SelectedProduct = ProductOptions
					.FirstOrDefault(p => p.Id == selectedProductId.Value);
			}
		}

		private void UpdateProductReport()
		{
			ProductExpenses.Clear();

			if (SelectedProduct == null)
			{
				ProductTotalAmount = 0;
				ProductTotalQuantity = 0;
				return;
			}

			var expenses = _filteredExpenses
				.Where(e => e.ProductId == SelectedProduct.Id)
				.OrderByDescending(e => e.PurchaseDate)
				.ToList();

			ProductTotalAmount =
				expenses.Sum(e => e.TotalAmount);

			ProductTotalQuantity =
				expenses.Sum(e => e.Quantity);

			foreach (var expense in expenses)
				ProductExpenses.Add(expense);
		}

		private void UpdateExpenseCategoryOptions()
		{
			string previousCategory = SelectedExpenseCategory;

			var categories = _filteredExpenses
				.Where(e => e.Product?.Category != null)
				.Select(e => e.Product.Category.Name)
				.Distinct()
				.OrderBy(name => name)
				.ToList();

			ExpenseCategoryOptions.Clear();
			ExpenseCategoryOptions.Add(AllCategories);

			foreach (var category in categories)
				ExpenseCategoryOptions.Add(category);

			if (categories.Contains(previousCategory))
			{
				_selectedExpenseCategory = previousCategory;
			}
			else
			{
				_selectedExpenseCategory = AllCategories;
			}

			OnPropertyChanged(nameof(SelectedExpenseCategory));
		}

		private void ApplyExpenseFilters()
		{
			AllExpensesFiltered.Clear();

			IEnumerable<Expense> expenses = _filteredExpenses;

			if (!string.IsNullOrWhiteSpace(ProductSearchText))
			{
				string searchText = ProductSearchText.Trim();

				expenses = expenses.Where(e =>
					e.Product.Name.Contains(
						searchText,
						StringComparison.OrdinalIgnoreCase));
			}

			if (!string.IsNullOrWhiteSpace(SelectedExpenseCategory) &&
				SelectedExpenseCategory != AllCategories)
			{
				expenses = expenses.Where(e =>
					e.Product.Category.Name == SelectedExpenseCategory);
			}

			var visibleExpenses = expenses.ToList();

			foreach (var expense in visibleExpenses)
				AllExpensesFiltered.Add(expense);

			// Обобщението използва точно същите разходи,
			// които се показват в таблицата.
			AllExpensesFilteredCount = visibleExpenses.Count;

			AllExpensesFilteredTotalAmount =
				visibleExpenses.Sum(e => e.TotalAmount);

			IsProductFilterActive =
				!string.IsNullOrWhiteSpace(ProductSearchText);
		}

		private void ClearExpenseFilters()
		{
			ProductSearchText = string.Empty;
			SelectedExpenseCategory = AllCategories;
		}

		private void SetToday()
		{
			DateTime today = DateTime.Today;

			FromDate = today;
			ToDate = today;

			ApplyFilter();
		}

		private void SetThisWeek()
		{
			DateTime today = DateTime.Today;

			int daysSinceMonday =
				((int)today.DayOfWeek + 6) % 7;

			DateTime monday = today.AddDays(-daysSinceMonday);

			FromDate = monday;
			ToDate = monday.AddDays(6);

			ApplyFilter();
		}

		private void SetThisMonth()
		{
			DateTime today = DateTime.Today;

			FromDate = new DateTime(today.Year, today.Month, 1);

			ToDate = FromDate.Value
				.AddMonths(1)
				.AddDays(-1);

			ApplyFilter();
		}

		private void SetThisYear()
		{
			int year = DateTime.Today.Year;

			FromDate = new DateTime(year, 1, 1);
			ToDate = new DateTime(year, 12, 31);

			ApplyFilter();
		}

		private void SetEntirePeriod()
		{
			if (_allExpenses.Count == 0)
			{
				FromDate = DateTime.Today;
				ToDate = DateTime.Today;

				ApplyFilter();
				return;
			}

			DateOnly earliestDate =
				_allExpenses.Min(e => e.PurchaseDate);

			DateOnly latestDate =
				_allExpenses.Max(e => e.PurchaseDate);

			FromDate = earliestDate.ToDateTime(TimeOnly.MinValue);
			ToDate = latestDate.ToDateTime(TimeOnly.MinValue);

			ApplyFilter();
		}

		private void ApplyFilter()
		{
			if (!FromDate.HasValue || !ToDate.HasValue)
				return;

			if (FromDate.Value.Date > ToDate.Value.Date)
			{
				StatusMessage =
					"Началната дата не може да бъде след крайната дата.";
				return;
			}

			DateOnly startDate =
				DateOnly.FromDateTime(FromDate.Value.Date);

			DateOnly endDate =
				DateOnly.FromDateTime(ToDate.Value.Date);

			var filtered = _allExpenses
				.Where(e =>
					e.PurchaseDate >= startDate &&
					e.PurchaseDate <= endDate)
				.ToList();

			_filteredExpenses = filtered;

			FilteredExpenses.Clear();

			foreach (var expense in filtered)
				FilteredExpenses.Add(expense);

			UpdateExpenseCategoryOptions();
			ApplyExpenseFilters();

			TotalExpenses =
				filtered.Sum(e => e.TotalAmount);

			MandatoryExpenses = filtered
				.Where(e => e.Product.ExpenseType == ExpenseType.Mandatory)
				.Sum(e => e.TotalAmount);

			AdditionalExpenses = filtered
				.Where(e => e.Product.ExpenseType == ExpenseType.Additional)
				.Sum(e => e.TotalAmount);

			if (TotalExpenses > 0)
			{
				MandatoryPercentage =
					MandatoryExpenses / TotalExpenses * 100;

				AdditionalPercentage =
					AdditionalExpenses / TotalExpenses * 100;
			}
			else
			{
				MandatoryPercentage = 0;
				AdditionalPercentage = 0;
			}

			UpdateCategorySummaries(filtered);
			UpdateMonthlySummaries(filtered, startDate, endDate);
			UpdateDynamicsSummaries(filtered, startDate, endDate);

			UpdateProductReport();

			StatusMessage = string.Empty;
		}

		// Адаптивна динамика според избрания период
		private void UpdateDynamicsSummaries(
			List<Expense> expenses,
			DateOnly startDate,
			DateOnly endDate)
		{
			DynamicsSummaries.Clear();

			CultureInfo culture =
				CultureInfo.GetCultureInfo("bg-BG");

			string startLabel = startDate.ToDateTime(TimeOnly.MinValue)
				.ToString("d MMMM yyyy 'г.'", culture);

			string endLabel = endDate.ToDateTime(TimeOnly.MinValue)
				.ToString("d MMMM yyyy 'г.'", culture);

			DynamicsPeriodLabel = startDate == endDate
				? $"Период: {startLabel}"
				: $"Период: {startLabel} – {endLabel}";

			IsDynamicsSingleDay = startDate == endDate;

			if (IsDynamicsSingleDay)
			{
				DynamicsColumnCount = 1;
				return;
			}

			var data = new List<DynamicsExpenseSummary>();

			bool useDailyGrouping =
				(endDate.DayNumber - startDate.DayNumber + 1) <= 31;

			if (useDailyGrouping)
			{
				var dailyTotals = expenses
					.GroupBy(e => e.PurchaseDate)
					.ToDictionary(
						group => group.Key,
						group => new
						{
							Total = group.Sum(e => e.TotalAmount),

							Mandatory = group
								.Where(e => e.Product.ExpenseType == ExpenseType.Mandatory)
								.Sum(e => e.TotalAmount),

							Additional = group
								.Where(e => e.Product.ExpenseType == ExpenseType.Additional)
								.Sum(e => e.TotalAmount)
						});

				for (DateOnly date = startDate;
					 date <= endDate;
					 date = date.AddDays(1))
				{
					decimal total = 0;
					decimal mandatory = 0;
					decimal additional = 0;

					if (dailyTotals.TryGetValue(date, out var values))
					{
						total = values.Total;
						mandatory = values.Mandatory;
						additional = values.Additional;
					}

					data.Add(new DynamicsExpenseSummary
					{
						PeriodLabel = date.ToString("dd MMM", culture),
						TotalAmount = total,
						MandatoryAmount = mandatory,
						AdditionalAmount = additional
					});
				}
			}
			else
			{
				DateTime currentMonth = new DateTime(
					startDate.Year,
					startDate.Month,
					1);

				DateTime lastMonth = new DateTime(
					endDate.Year,
					endDate.Month,
					1);

				var monthlyTotals = expenses
					.GroupBy(e => new
					{
						e.PurchaseDate.Year,
						e.PurchaseDate.Month
					})
					.ToDictionary(
						group => (group.Key.Year, group.Key.Month),
						group => new
						{
							Total = group.Sum(e => e.TotalAmount),

							Mandatory = group
								.Where(e => e.Product.ExpenseType == ExpenseType.Mandatory)
								.Sum(e => e.TotalAmount),

							Additional = group
								.Where(e => e.Product.ExpenseType == ExpenseType.Additional)
								.Sum(e => e.TotalAmount)
						});

				while (currentMonth <= lastMonth)
				{
					decimal total = 0;
					decimal mandatory = 0;
					decimal additional = 0;

					if (monthlyTotals.TryGetValue(
						(currentMonth.Year, currentMonth.Month),
						out var values))
					{
						total = values.Total;
						mandatory = values.Mandatory;
						additional = values.Additional;
					}

					data.Add(new DynamicsExpenseSummary
					{
						PeriodLabel = currentMonth.ToString("MMM yyyy", culture),
						TotalAmount = total,
						MandatoryAmount = mandatory,
						AdditionalAmount = additional
					});

					currentMonth = currentMonth.AddMonths(1);
				}
			}

			DynamicsColumnCount = Math.Max(1, data.Count);

			decimal maxAmount = data.Count == 0
				? 0
				: data.Max(x => x.TotalAmount);

			const double maxBarHeight = 250;

			foreach (var item in data)
			{
				if (maxAmount > 0)
				{
					item.TotalBarHeight =
						(double)(item.TotalAmount / maxAmount) * maxBarHeight;

					item.MandatoryBarHeight =
						(double)(item.MandatoryAmount / maxAmount) * maxBarHeight;

					item.AdditionalBarHeight =
						(double)(item.AdditionalAmount / maxAmount) * maxBarHeight;
				}

				DynamicsSummaries.Add(item);
			}
		}

		private async Task EditExpenseAsync(object? parameter)
		{
			if (parameter is not Expense expense)
				return;

			try
			{
				var window = _serviceProvider
					.GetRequiredService<AddExpenseWindow>();

				if (window.DataContext is not AddExpenseViewModel viewModel)
				{
					throw new InvalidOperationException(
						"Не може да бъде зареден прозорецът за редактиране.");
				}

				await viewModel.InitializeForEditAsync(expense.Id);

				window.Owner = Application.Current.MainWindow;

				if (window.ShowDialog() == true)
				{
					await LoadExpensesAsync();

					if (string.IsNullOrEmpty(StatusMessage))
						StatusMessage = "Разходът е редактиран успешно.";
				}
			}
			catch (Exception ex)
			{
				StatusMessage =
					$"Грешка при редактиране: {ex.Message}";
			}
		}

		private async Task DeleteExpenseAsync(object? parameter)
		{
			if (parameter is not Expense expense)
				return;

			string productName =
				expense.Product?.Name ?? "неизвестен продукт";

			var result = MessageBox.Show(
				$"Сигурен ли си, че искаш да изтриеш разхода за „{productName}“?",
				"Изтриване на разход",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning);

			if (result != MessageBoxResult.Yes)
				return;

			try
			{
				await _expenseService.DeleteAsync(expense.Id);

				await LoadExpensesAsync();

				if (string.IsNullOrEmpty(StatusMessage))
					StatusMessage = "Разходът е изтрит успешно.";
			}
			catch (Exception ex)
			{
				StatusMessage =
					$"Грешка при изтриване: {ex.Message}";
			}
		}

		private void UpdateCategorySummaries(List<Expense> expenses)
		{
			CategorySummaries.Clear();

			if (expenses.Count == 0)
				return;

			var summaries = expenses
				.GroupBy(e => e.Product.Category.Name)
				.Select(group => new CategoryExpenseSummary
				{
					CategoryName = group.Key,
					TotalAmount = group.Sum(e => e.TotalAmount),
					Percentage = TotalExpenses == 0
						? 0
						: (double)(group.Sum(e => e.TotalAmount) / TotalExpenses * 100)
				})
				.OrderByDescending(summary => summary.TotalAmount)
				.ToList();

			foreach (var summary in summaries)
				CategorySummaries.Add(summary);
		}

		private void UpdateMonthlySummaries(
			List<Expense> expenses,
			DateOnly startDate,
			DateOnly endDate)
		{
			MonthlySummaries.Clear();

			DateTime currentMonth = new DateTime(
				startDate.Year,
				startDate.Month,
				1);

			DateTime lastMonth = new DateTime(
				endDate.Year,
				endDate.Month,
				1);

			var monthlyTotals = expenses
				.GroupBy(e => new
				{
					e.PurchaseDate.Year,
					e.PurchaseDate.Month
				})
				.ToDictionary(
					group => (group.Key.Year, group.Key.Month),
					group => group.Sum(e => e.TotalAmount));

			var monthlyData = new List<MonthlyExpenseSummary>();

			while (currentMonth <= lastMonth)
			{
				monthlyTotals.TryGetValue(
					(currentMonth.Year, currentMonth.Month),
					out decimal totalAmount);

				monthlyData.Add(new MonthlyExpenseSummary
				{
					Year = currentMonth.Year,
					Month = currentMonth.Month,
					MonthLabel = currentMonth.ToString(
						"MMM yyyy",
						CultureInfo.GetCultureInfo("bg-BG")),
					TotalAmount = totalAmount
				});

				currentMonth = currentMonth.AddMonths(1);
			}

			decimal maxAmount = monthlyData.Count == 0
				? 0
				: monthlyData.Max(m => m.TotalAmount);

			foreach (var month in monthlyData)
			{
				month.BarHeight = maxAmount == 0
					? 0
					: (double)(month.TotalAmount / maxAmount) * 280;

				MonthlySummaries.Add(month);
			}
		}
	}
}
