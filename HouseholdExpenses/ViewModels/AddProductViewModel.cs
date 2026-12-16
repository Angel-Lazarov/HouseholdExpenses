
using HouseholdExpenses.Commands;
using HouseholdExpenses.Enums;
using HouseholdExpenses.Models;
using HouseholdExpenses.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HouseholdExpenses.ViewModels
{
	public class AddProductViewModel : ViewModelBase
	{
		private readonly ProductService _productService;
		private readonly CategoryService _categoryService;

		private string _productName = string.Empty;
		private string _categorySearchText = string.Empty;
		private ExpenseType _expenseType = ExpenseType.Mandatory;
		private PricingType _pricingType = PricingType.ByQuantity;
		private bool _isSaving;
		private bool _isCategoryPopupOpen;
		private bool _isProductPopupOpen;
		private string? _errorMessage;
		private CategorySuggestion? _selectedCategorySuggestion;
		private ProductSuggestion? _selectedProductSuggestion;

		private List<Category> _categories = new();
		private List<Product> _products = new();

		private int? _editingProductId;

		public event Action<bool?>? RequestClose;

		public AddProductViewModel(
			ProductService productService,
			CategoryService categoryService)
		{
			_productService = productService;
			_categoryService = categoryService;

			ExpenseTypeOptions = new List<EnumOption<ExpenseType>>
			{
				new(ExpenseType.Mandatory, "Задължителен"),
				new(ExpenseType.Additional, "Допълнителен")
			};

			PricingTypeOptions = new List<EnumOption<PricingType>>
			{
				new(PricingType.ByQuantity, "По количество"),
				new(PricingType.FixedAmount, "Фиксирана сума")
			};

			SaveCommand = new RelayCommand(
				async () => await SaveAsync(),
				() => !IsSaving);

			CancelCommand = new RelayCommand(
				() => RequestClose?.Invoke(false));

			_ = LoadCategoriesAsync();
			_ = LoadProductsAsync();
		}

		public string WindowTitle =>
			_editingProductId.HasValue
				? "Редакция на продукт"
				: "Нов продукт";

		public string SaveButtonText =>
			_editingProductId.HasValue
				? "Запази промените"
				: "Създай продукт";

		public string ProductName
		{
			get => _productName;
			set
			{
				if (_productName == value)
					return;

				_productName = value;
				OnPropertyChanged();

				RebuildProductSuggestions();
			}
		}

		public List<ProductSuggestion> ProductSuggestions
		{
			get;
			private set;
		} = new();

		public ProductSuggestion? SelectedProductSuggestion
		{
			get => _selectedProductSuggestion;
			set
			{
				if (_selectedProductSuggestion == value)
					return;

				_selectedProductSuggestion = value;
				OnPropertyChanged();
			}
		}

		public bool IsProductPopupOpen
		{
			get => _isProductPopupOpen;
			set
			{
				if (_isProductPopupOpen == value)
					return;

				_isProductPopupOpen = value;
				OnPropertyChanged();
			}
		}

		public void SelectProductSuggestion(
			ProductSuggestion suggestion)
		{
			if (suggestion == null)
				return;

			ProductName = suggestion.Name;

			SelectedProductSuggestion = null;
			IsProductPopupOpen = false;
		}

		public string CategorySearchText
		{
			get => _categorySearchText;
			set
			{
				if (_categorySearchText == value)
					return;

				_categorySearchText = value;
				OnPropertyChanged();

				RebuildCategorySuggestions();

				IsCategoryPopupOpen = true;
			}
		}

		public List<CategorySuggestion> CategorySuggestions
		{
			get;
			private set;
		} = new();

		public CategorySuggestion? SelectedCategorySuggestion
		{
			get => _selectedCategorySuggestion;
			set
			{
				if (_selectedCategorySuggestion == value)
					return;

				_selectedCategorySuggestion = value;
				OnPropertyChanged();
			}
		}

		public void SelectCategorySuggestion(
			CategorySuggestion suggestion)
		{
			if (suggestion == null)
				return;

			CategorySearchText = suggestion.CategoryName;

			SelectedCategorySuggestion = null;
			IsCategoryPopupOpen = false;
		}

		public bool IsCategoryPopupOpen
		{
			get => _isCategoryPopupOpen;
			set
			{
				if (_isCategoryPopupOpen == value)
					return;

				_isCategoryPopupOpen = value;
				OnPropertyChanged();
			}
		}

		public List<EnumOption<ExpenseType>> ExpenseTypeOptions { get; }

		public List<EnumOption<PricingType>> PricingTypeOptions { get; }

		public ExpenseType ExpenseType
		{
			get => _expenseType;
			set
			{
				if (_expenseType == value)
					return;

				_expenseType = value;
				OnPropertyChanged();
			}
		}

		public PricingType PricingType
		{
			get => _pricingType;
			set
			{
				if (_pricingType == value)
					return;

				_pricingType = value;
				OnPropertyChanged();
			}
		}

		public Product? CreatedProduct { get; private set; }

		public ICommand SaveCommand { get; }

		public ICommand CancelCommand { get; }

		public bool IsSaving
		{
			get => _isSaving;
			private set
			{
				if (_isSaving == value)
					return;

				_isSaving = value;
				OnPropertyChanged();

				if (SaveCommand is RelayCommand command)
					command.RaiseCanExecuteChanged();
			}
		}

		public string? ErrorMessage
		{
			get => _errorMessage;
			set
			{
				if (_errorMessage == value)
					return;

				_errorMessage = value;
				OnPropertyChanged();
			}
		}

		public void SetProductForEditing(Product product)
		{
			_editingProductId = product.Id;

			ProductName = product.Name;

			_categorySearchText = product.Category?.Name ?? string.Empty;
			OnPropertyChanged(nameof(CategorySearchText));

			ExpenseType = product.ExpenseType;
			PricingType = product.PricingType;

			IsCategoryPopupOpen = false;
			IsProductPopupOpen = false;

			OnPropertyChanged(nameof(WindowTitle));
			OnPropertyChanged(nameof(SaveButtonText));
		}

		private async Task LoadCategoriesAsync()
		{
			try
			{
				_categories = await _categoryService.GetAllAsync();

				RebuildCategorySuggestions();
			}
			catch (Exception ex)
			{
				ErrorMessage = ex.Message;
			}
		}

		private async Task LoadProductsAsync()
		{
			try
			{
				_products = await _productService.GetAllAsync();

				RebuildProductSuggestions();
			}
			catch (Exception ex)
			{
				ErrorMessage = ex.Message;
			}
		}

		private void RebuildProductSuggestions()
		{
			string search = ProductName.Trim();

			List<ProductSuggestion> suggestions = new();

			if (!string.IsNullOrWhiteSpace(search))
			{
				suggestions = _products
					.Where(product =>
						(!_editingProductId.HasValue ||
						 product.Id != _editingProductId.Value) &&
						product.Name.Contains(
							search,
							StringComparison.CurrentCultureIgnoreCase) &&
						!string.Equals(
							product.Name.Trim(),
							search,
							StringComparison.OrdinalIgnoreCase))
					.OrderBy(product => product.Name)
					.Select(product => new ProductSuggestion(
						product.Id,
						product.Name))
					.ToList();
			}

			ProductSuggestions = suggestions;
			OnPropertyChanged(nameof(ProductSuggestions));

			IsProductPopupOpen = suggestions.Count > 0;
			SelectedProductSuggestion = null;
		}

		private void RebuildCategorySuggestions()
		{
			string search = CategorySearchText.Trim();

			List<CategorySuggestion> suggestions = _categories
				.Where(category =>
					string.IsNullOrWhiteSpace(search) ||
					category.Name.Contains(
						search,
						StringComparison.CurrentCultureIgnoreCase))
				.Select(category => new CategorySuggestion(
					category.Name,
					category.Name,
					false))
				.ToList();

			bool exactMatch = _categories.Any(category =>
				string.Equals(
					category.Name.Trim(),
					search,
					StringComparison.CurrentCultureIgnoreCase));

			if (!string.IsNullOrWhiteSpace(search) && !exactMatch)
			{
				suggestions.Insert(
					0,
					new CategorySuggestion(
						$"Създай категория „{search}“",
						search,
						true));
			}

			CategorySuggestions = suggestions;
			OnPropertyChanged(nameof(CategorySuggestions));

			SelectedCategorySuggestion = null;
		}

		private async Task SaveAsync()
		{
			if (IsSaving)
				return;

			ErrorMessage = null;

			string productName = ProductName.Trim();

			if (string.IsNullOrWhiteSpace(productName))
			{
				ErrorMessage = "Въведи име на продукта.";
				return;
			}

			if (string.IsNullOrWhiteSpace(CategorySearchText))
			{
				ErrorMessage = "Избери или въведи категория.";
				return;
			}

			bool duplicateExists = _products.Any(product =>
				(!_editingProductId.HasValue ||
				 product.Id != _editingProductId.Value) &&
				string.Equals(
					product.Name.Trim(),
					productName,
					StringComparison.OrdinalIgnoreCase));

			if (duplicateExists)
			{
				ErrorMessage = "Продукт с това име вече съществува.";
				return;
			}

			IsSaving = true;

			try
			{
				Product product = new()
				{
					Name = productName,
					ExpenseType = ExpenseType,
					PricingType = PricingType
				};

				if (_editingProductId.HasValue)
				{
					await _productService.UpdateAsync(
						_editingProductId.Value,
						product,
						CategorySearchText.Trim());

					CreatedProduct = await _productService.GetByIdAsync(
						_editingProductId.Value);

					if (CreatedProduct == null)
					{
						throw new InvalidOperationException(
							"Продуктът беше обновен, но не можа да бъде зареден отново.");
					}
				}
				else
				{
					await _productService.AddAsync(
						product,
						CategorySearchText.Trim());

					CreatedProduct = product;
				}

				RequestClose?.Invoke(true);
			}
			catch (Exception ex)
			{
				ErrorMessage = ex.Message;
			}
			finally
			{
				IsSaving = false;
			}
		}
	}

	public class ProductSuggestion
	{
		public ProductSuggestion(int id, string name)
		{
			Id = id;
			Name = name;
		}

		public int Id { get; }

		public string Name { get; }
	}

	public class CategorySuggestion
	{
		public CategorySuggestion(
			string displayText,
			string categoryName,
			bool isCreateNew)
		{
			DisplayText = displayText;
			CategoryName = categoryName;
			IsCreateNew = isCreateNew;
		}

		public string DisplayText { get; }

		public string CategoryName { get; }

		public bool IsCreateNew { get; }
	}

	public class EnumOption<T>
	{
		public EnumOption(T value, string label)
		{
			Value = value;
			Label = label;
		}

		public T Value { get; }

		public string Label { get; }
	}
}
