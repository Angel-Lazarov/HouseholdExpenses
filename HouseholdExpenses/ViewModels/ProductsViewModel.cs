
using HouseholdExpenses.Commands;
using HouseholdExpenses.Enums;
using HouseholdExpenses.Models;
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
	public class ProductsViewModel : ViewModelBase
	{
		private readonly ProductService _productService;
		private readonly IServiceProvider _serviceProvider;

		private string _searchText = string.Empty;
		private string _statusMessage = string.Empty;

		public string Title { get; } = "Продукти";

		public ObservableCollection<ProductListItem> FilteredProducts
		{
			get;
		} = new();

		private System.Collections.Generic.List<ProductListItem> _allProducts = new();

		public ICommand AddCommand { get; }
		public ICommand EditCommand { get; }
		public ICommand DeleteCommand { get; }

		public ProductsViewModel(
			ProductService productService,
			IServiceProvider serviceProvider)
		{
			_productService = productService;
			_serviceProvider = serviceProvider;

			AddCommand = new DelegateCommand(
				async _ => await AddProductAsync());

			EditCommand = new DelegateCommand(
				async parameter =>
				{
					if (parameter is ProductListItem item)
						await EditProductAsync(item);
				},
				parameter => parameter is ProductListItem);

			DeleteCommand = new DelegateCommand(
				async parameter =>
				{
					if (parameter is ProductListItem item)
						await DeleteProductAsync(item);
				},
				parameter => parameter is ProductListItem);

			_ = LoadProductsAsync();
		}

		public string SearchText
		{
			get => _searchText;
			set
			{
				if (_searchText == value)
					return;

				_searchText = value;
				OnPropertyChanged();

				ApplyFilter();
			}
		}

		public string StatusMessage
		{
			get => _statusMessage;
			set
			{
				if (_statusMessage == value)
					return;

				_statusMessage = value;
				OnPropertyChanged();
			}
		}

		public string ProductCountText =>
			$"Показани: {FilteredProducts.Count} от {_allProducts.Count}";

		private async Task LoadProductsAsync()
		{
			try
			{
				var products = await _productService.GetAllAsync();

				_allProducts = products
					.Select(product => new ProductListItem(product))
					.ToList();

				ApplyFilter();

				StatusMessage = "Продуктите са заредени.";
			}
			catch (Exception ex)
			{
				StatusMessage = "Грешка при зареждане: " + ex.Message;
			}
		}

		private void ApplyFilter()
		{
			string search = SearchText.Trim();

			var filtered = _allProducts
				.Where(item =>
					string.IsNullOrWhiteSpace(search) ||
					item.Name.Contains(
						search,
						StringComparison.CurrentCultureIgnoreCase) ||
					item.CategoryName.Contains(
						search,
						StringComparison.CurrentCultureIgnoreCase) ||
					item.ExpenseTypeLabel.Contains(
						search,
						StringComparison.CurrentCultureIgnoreCase) ||
					item.PricingTypeLabel.Contains(
						search,
						StringComparison.CurrentCultureIgnoreCase))
				.ToList();

			FilteredProducts.Clear();

			foreach (var item in filtered)
				FilteredProducts.Add(item);

			OnPropertyChanged(nameof(ProductCountText));
		}

		private async Task AddProductAsync()
		{
			try
			{
				var window =
					_serviceProvider.GetRequiredService<AddProductWindow>();

				window.Owner = Application.Current.MainWindow;

				if (window.ShowDialog() == true)
				{
					await LoadProductsAsync();
					StatusMessage = "Продуктът беше добавен успешно.";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Грешка",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		private async Task EditProductAsync(ProductListItem item)
		{
			try
			{
				var window =
					_serviceProvider.GetRequiredService<AddProductWindow>();

				if (window.DataContext is not AddProductViewModel viewModel)
					return;

				viewModel.SetProductForEditing(item.Product);

				window.Owner = Application.Current.MainWindow;

				if (window.ShowDialog() == true)
				{
					await LoadProductsAsync();
					StatusMessage = "Промените бяха запазени успешно.";
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Грешка",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		private async Task DeleteProductAsync(ProductListItem item)
		{
			MessageBoxResult result = MessageBox.Show(
				$"Сигурен ли си, че искаш да изтриеш продукта „{item.Name}“?",
				"Изтриване на продукт",
				MessageBoxButton.YesNo,
				MessageBoxImage.Warning);

			if (result != MessageBoxResult.Yes)
				return;

			try
			{
				await _productService.DeleteAsync(item.Product.Id);

				await LoadProductsAsync();

				StatusMessage = "Продуктът беше изтрит успешно.";
			}
			catch (InvalidOperationException ex)
			{
				MessageBox.Show(
					ex.Message,
					"Изтриването е невъзможно",
					MessageBoxButton.OK,
					MessageBoxImage.Information);
			}
			catch (Exception ex)
			{
				MessageBox.Show(
					ex.Message,
					"Грешка",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}
	}

	public class ProductListItem
	{
		public Product Product { get; }

		public string Name => Product.Name;

		public string CategoryName =>
			Product.Category?.Name ?? string.Empty;

		public string ExpenseTypeLabel =>
			Product.ExpenseType == ExpenseType.Mandatory
				? "Задължителен"
				: "Допълнителен";

		public string PricingTypeLabel =>
			Product.PricingType == PricingType.ByQuantity
				? "По количество"
				: "Фиксирана сума";

		public ProductListItem(Product product)
		{
			Product = product;
		}
	}

	internal class DelegateCommand : ICommand
	{
		private readonly Action<object?> _execute;
		private readonly Predicate<object?>? _canExecute;

		public DelegateCommand(
			Action<object?> execute,
			Predicate<object?>? canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		public event EventHandler? CanExecuteChanged
		{
			add => CommandManager.RequerySuggested += value;
			remove => CommandManager.RequerySuggested -= value;
		}

		public bool CanExecute(object? parameter)
		{
			return _canExecute?.Invoke(parameter) ?? true;
		}

		public void Execute(object? parameter)
		{
			_execute(parameter);
		}
	}
}
