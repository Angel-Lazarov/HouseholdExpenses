
using HouseholdExpenses.Commands;
using HouseholdExpenses.Enums;
using HouseholdExpenses.Models;
using HouseholdExpenses.Services;
using HouseholdExpenses.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace HouseholdExpenses.ViewModels
{
	public class AddExpenseViewModel : ViewModelBase
	{
		private readonly ExpenseService _expenseService;
		private readonly ProductService _productService;
		private readonly IServiceProvider _serviceProvider;
		private readonly Task _productsLoadingTask;

		private Expense? _editingExpense;
		private bool _isEditMode;

		private string _productSearchText = string.Empty;
		private Product? _selectedProduct;
		private ProductChoice? _selectedChoice;
		private DateTime _purchaseDate = DateTime.Today;
		private decimal _price;
		private string _priceText = string.Empty;
		private decimal _quantity = 1m;
		private string _quantityText = "1";
		private bool _isSaving;
		private string? _errorMessage;

		public event Action<bool?>? RequestClose;

		public AddExpenseViewModel(
			ExpenseService expenseService,
			ProductService productService,
			IServiceProvider serviceProvider)
		{
			_expenseService = expenseService;
			_productService = productService;
			_serviceProvider = serviceProvider;

			Products = new ObservableCollection<Product>();
			FilteredProducts = new ObservableCollection<ProductChoice>();

			SaveCommand = new RelayCommand(
				async () => await SaveAsync(),
				() => !IsSaving);

			CancelCommand = new RelayCommand(
				() => RequestClose?.Invoke(null));

			_productsLoadingTask = LoadProductsAsync();
		}

		public ObservableCollection<Product> Products { get; }

		public ObservableCollection<ProductChoice> FilteredProducts { get; }

		public ICommand SaveCommand { get; }

		public ICommand CancelCommand { get; }

		public string WindowTitle =>
			_isEditMode ? "Редактиране на разход" : "Добавяне на разход";

		public string SaveButtonText =>
			_isEditMode ? "Запази промените" : "Добави разход";

		public async Task InitializeForEditAsync(int expenseId)
		{
			await _productsLoadingTask;

			var expense = await _expenseService.GetByIdAsync(expenseId);

			if (expense == null)
				throw new InvalidOperationException(
					"Избраният разход не беше намерен.");

			var product = Products.FirstOrDefault(
				p => p.Id == expense.ProductId);

			if (product == null)
				throw new InvalidOperationException(
					"Продуктът към избрания разход не беше намерен.");

			_editingExpense = expense;
			_isEditMode = true;

			OnPropertyChanged(nameof(WindowTitle));
			OnPropertyChanged(nameof(SaveButtonText));

			SelectedProduct = product;
			ProductSearchText = product.Name;

			PurchaseDate = expense.PurchaseDate.ToDateTime(
				TimeOnly.MinValue);

			PriceText = expense.Price.ToString(
				"0.##",
				CultureInfo.InvariantCulture);

			QuantityText = expense.Quantity.ToString(
				"0.############################",
				CultureInfo.GetCultureInfo("bg-BG"));

			ErrorMessage = null;
		}

		public string ProductSearchText
		{
			get => _productSearchText;
			set
			{
				value ??= string.Empty;

				if (_productSearchText == value)
					return;

				_productSearchText = value;

				if (SelectedProduct != null &&
					!string.Equals(
						value,
						SelectedProduct.Name,
						StringComparison.CurrentCultureIgnoreCase))
				{
					SelectedProduct = null;
				}

				OnPropertyChanged();
				RefreshFilteredProducts();
			}
		}

		public Product? SelectedProduct
		{
			get => _selectedProduct;
			private set
			{
				if (_selectedProduct == value)
					return;

				_selectedProduct = value;

				OnPropertyChanged();
				OnPropertyChanged(nameof(CategoryName));
				OnPropertyChanged(nameof(IsFixedAmount));
				OnPropertyChanged(nameof(IsQuantityEditable));
				OnPropertyChanged(nameof(IsPriceEditable));
				OnPropertyChanged(nameof(PriceLabel));
				OnPropertyChanged(nameof(TotalAmount));
			}
		}

		public ProductChoice? SelectedChoice
		{
			get => _selectedChoice;
			set
			{
				if (_selectedChoice == value)
					return;

				_selectedChoice = value;
				OnPropertyChanged();

				if (value == null)
					return;

				if (value.IsCreateOption)
				{
					_selectedChoice = null;
					OnPropertyChanged();
					_ = CreateProductAsync();
					return;
				}

				if (value.Product != null)
					SelectProduct(value.Product);
			}
		}

		public string CategoryName =>
			SelectedProduct?.Category?.Name ?? string.Empty;

		public DateTime MaxPurchaseDate => DateTime.Today;

		public DateTime PurchaseDate
		{
			get => _purchaseDate;
			set
			{
				if (_purchaseDate == value)
					return;

				_purchaseDate = value;
				OnPropertyChanged();
			}
		}

		public string PriceText
		{
			get => _priceText;
			set
			{
				value ??= string.Empty;

				if (!IsAllowedPriceInput(value))
				{
					OnPropertyChanged();
					return;
				}

				if (_priceText == value)
					return;

				_priceText = value;
				OnPropertyChanged();

				if (TryParsePrice(value, out decimal parsedPrice))
					Price = parsedPrice;
				else
					Price = 0;
			}
		}

		public decimal Price
		{
			get => _price;
			private set
			{
				if (_price == value)
					return;

				_price = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(TotalAmount));
			}
		}

		public string QuantityText
		{
			get => _quantityText;
			set
			{
				value ??= string.Empty;

				if (!IsAllowedQuantityInput(value))
				{
					OnPropertyChanged();
					return;
				}

				if (_quantityText == value)
					return;

				_quantityText = value;
				OnPropertyChanged();

				if (TryParseQuantity(value, out decimal parsedQuantity))
					Quantity = parsedQuantity;
				else
					Quantity = 0;
			}
		}

		public decimal Quantity
		{
			get => _quantity;
			private set
			{
				if (_quantity == value)
					return;

				_quantity = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(TotalAmount));
			}
		}

		public decimal TotalAmount => Price * Quantity;

		public bool IsFixedAmount =>
			SelectedProduct?.PricingType == PricingType.FixedAmount;

		public bool IsPriceEditable => SelectedProduct != null;

		public bool IsQuantityEditable =>
			SelectedProduct != null && !IsFixedAmount;

		public string PriceLabel =>
			IsFixedAmount ? "Еднократна сума (€)" : "Единична цена (€)";

		public bool IsSaving
		{
			get => _isSaving;
			private set
			{
				if (_isSaving == value)
					return;

				_isSaving = value;
				OnPropertyChanged();

				((RelayCommand)SaveCommand).RaiseCanExecuteChanged();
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

		private static bool IsAllowedPriceInput(string value)
		{
			if (string.IsNullOrEmpty(value))
				return true;

			int separatorCount = 0;

			foreach (char character in value)
			{
				if (character >= '0' && character <= '9')
					continue;

				if (character == ',' || character == '.')
				{
					separatorCount++;

					if (separatorCount > 1)
						return false;

					continue;
				}

				return false;
			}

			return true;
		}

		private static bool TryParsePrice(
			string value,
			out decimal result)
		{
			result = 0;

			if (string.IsNullOrWhiteSpace(value))
				return false;

			string normalized = value.Replace(',', '.');

			if (normalized.EndsWith(".", StringComparison.Ordinal))
				return false;

			return decimal.TryParse(
				normalized,
				NumberStyles.AllowDecimalPoint,
				CultureInfo.InvariantCulture,
				out result);
		}

		private static bool IsAllowedQuantityInput(string value)
		{
			if (string.IsNullOrEmpty(value))
				return true;

			int separatorCount = 0;

			foreach (char character in value)
			{
				if (character >= '0' && character <= '9')
					continue;

				if (character == ',' || character == '.')
				{
					separatorCount++;

					if (separatorCount > 1)
						return false;

					continue;
				}

				return false;
			}

			return true;
		}

		private static bool TryParseQuantity(
			string value,
			out decimal result)
		{
			result = 0;

			if (string.IsNullOrWhiteSpace(value))
				return false;

			string normalized = value.Replace(',', '.');

			if (normalized.EndsWith(".", StringComparison.Ordinal))
				return false;

			if (normalized.StartsWith(".", StringComparison.Ordinal))
				normalized = "0" + normalized;

			return decimal.TryParse(
				normalized,
				NumberStyles.AllowDecimalPoint,
				CultureInfo.InvariantCulture,
				out result);
		}

		private async Task LoadProductsAsync()
		{
			try
			{
				var products = await _productService.GetAllAsync();

				Products.Clear();

				foreach (var product in products.OrderBy(p => p.Name))
					Products.Add(product);

				RefreshFilteredProducts();
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Грешка при зареждане на продуктите: {ex.Message}";
			}
		}

		private void RefreshFilteredProducts()
		{
			FilteredProducts.Clear();

			string search = ProductSearchText.Trim();

			var matches = Products
				.Where(p =>
					string.IsNullOrWhiteSpace(search) ||
					p.Name.Contains(
						search,
						StringComparison.CurrentCultureIgnoreCase))
				.OrderBy(p => p.Name)
				.ToList();

			foreach (var product in matches)
			{
				FilteredProducts.Add(new ProductChoice
				{
					Product = product,
					DisplayName = product.Name,
					IsCreateOption = false
				});
			}

			if (!string.IsNullOrWhiteSpace(search) && matches.Count == 0)
			{
				FilteredProducts.Insert(0, new ProductChoice
				{
					DisplayName = $"+ Създай нов продукт „{search}“",
					IsCreateOption = true
				});
			}
		}

		private void SelectProduct(Product product)
		{
			SelectedProduct = product;
			ProductSearchText = product.Name;

			if (IsFixedAmount)
			{
				QuantityText = "1";
			}

			ErrorMessage = null;
		}

		public void SelectChoice(ProductChoice choice)
		{
			if (choice == null)
				return;

			if (choice.IsCreateOption)
			{
				_ = CreateProductAsync();
				return;
			}

			if (choice.Product != null)
				SelectProduct(choice.Product);
		}

		private async Task CreateProductAsync()
		{
			var window = _serviceProvider
				.GetRequiredService<AddProductWindow>();

			if (window.DataContext is AddProductViewModel productViewModel)
				productViewModel.ProductName = ProductSearchText.Trim();

			window.Owner = Application.Current.MainWindow;

			if (window.ShowDialog() != true)
				return;

			var createdProduct = window.CreatedProduct;

			if (createdProduct == null)
				return;

			await LoadProductsAsync();

			var savedProduct = Products.FirstOrDefault(
				p => p.Id == createdProduct.Id);

			if (savedProduct != null)
				SelectProduct(savedProduct);
		}

		private async Task SaveAsync()
		{
			if (IsSaving)
				return;

			ErrorMessage = null;

			if (SelectedProduct == null)
			{
				ErrorMessage = "Избери продукт от списъка.";
				return;
			}

			if (!TryParsePrice(PriceText, out decimal parsedPrice) ||
				parsedPrice <= 0)
			{
				ErrorMessage = "Въведи валидна цена, по-голяма от нула.";
				return;
			}

			Price = parsedPrice;

			if (!TryParseQuantity(QuantityText, out decimal parsedQuantity) ||
				parsedQuantity <= 0)
			{
				ErrorMessage = "Количеството трябва да е положително число.";
				return;
			}

			Quantity = parsedQuantity;

			if (PurchaseDate.Date > DateTime.Today)
			{
				ErrorMessage = "Датата не може да бъде в бъдещето.";
				return;
			}

			IsSaving = true;

			try
			{
				if (_isEditMode && _editingExpense != null)
				{
					_editingExpense.ProductId = SelectedProduct.Id;
					_editingExpense.PurchaseDate =
						DateOnly.FromDateTime(PurchaseDate.Date);
					_editingExpense.Price = Price;
					_editingExpense.Quantity =
						IsFixedAmount ? 1m : Quantity;

					await _expenseService.UpdateAsync(_editingExpense);
				}
				else
				{
					var expense = new Expense
					{
						ProductId = SelectedProduct.Id,
						PurchaseDate =
							DateOnly.FromDateTime(PurchaseDate.Date),
						Price = Price,
						Quantity = IsFixedAmount ? 1m : Quantity
					};

					await _expenseService.AddAsync(expense);
				}

				RequestClose?.Invoke(true);
			}
			catch (Exception ex)
			{
				ErrorMessage = $"Грешка при запис на разхода: {ex.Message}";
			}
			finally
			{
				IsSaving = false;
			}
		}
	}

	public class ProductChoice
	{
		public string DisplayName { get; set; } = string.Empty;

		public Product? Product { get; set; }

		public bool IsCreateOption { get; set; }
	}
}
