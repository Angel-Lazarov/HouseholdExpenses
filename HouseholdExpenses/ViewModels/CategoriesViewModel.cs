
using HouseholdExpenses.Models;
using HouseholdExpenses.Services;
using HouseholdExpenses.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace HouseholdExpenses.ViewModels
{
	public class CategoriesViewModel : ViewModelBase
	{
		private readonly CategoryService _categoryService;
		private readonly IServiceProvider _serviceProvider;

		private string _searchText = string.Empty;
		private string _statusMessage = string.Empty;

		private List<Category> _allCategories = new();

		public string Title { get; } = "Категории";

		public ObservableCollection<Category> FilteredCategories { get; }
			= new();

		public ICommand AddCommand { get; }
		public ICommand EditCommand { get; }

		public CategoriesViewModel(
			CategoryService categoryService,
			IServiceProvider serviceProvider)
		{
			_categoryService = categoryService;
			_serviceProvider = serviceProvider;

			AddCommand = new DelegateCommand(
				async _ => await AddCategoryAsync());

			EditCommand = new DelegateCommand(
				async parameter =>
				{
					if (parameter is Category category)
						await EditCategoryAsync(category);
				},
				parameter => parameter is Category);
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

		public string CategoryCountText =>
			$"Показани: {FilteredCategories.Count} от {_allCategories.Count}";

		public async Task RefreshAsync()
		{
			try
			{
				_allCategories = await _categoryService.GetAllAsync();

				ApplyFilter();

				StatusMessage = "Категориите са заредени.";
			}
			catch (Exception ex)
			{
				StatusMessage = $"Грешка при зареждане: {ex.Message}";
				throw;
			}
		}

		private void ApplyFilter()
		{
			string search = SearchText.Trim();

			var filtered = _allCategories
				.Where(category =>
					string.IsNullOrWhiteSpace(search) ||
					category.Name.Contains(
						search,
						StringComparison.CurrentCultureIgnoreCase))
				.ToList();

			FilteredCategories.Clear();

			foreach (Category category in filtered)
			{
				FilteredCategories.Add(category);
			}

			OnPropertyChanged(nameof(CategoryCountText));
		}

		private async Task AddCategoryAsync()
		{
			try
			{
				var window =
					_serviceProvider.GetRequiredService<AddCategoryWindow>();

				window.Owner = Application.Current.MainWindow;

				if (window.ShowDialog() == true)
				{
					await RefreshAsync();
					StatusMessage = "Категорията е добавена успешно.";
				}
			}
			catch (Exception ex)
			{
				StatusMessage = $"Грешка при добавяне: {ex.Message}";
			}
		}

		private async Task EditCategoryAsync(Category category)
		{
			try
			{
				var window =
					_serviceProvider.GetRequiredService<AddCategoryWindow>();

				if (window.DataContext is not AddCategoryViewModel viewModel)
					return;

				viewModel.SetCategoryForEditing(category);
				window.Owner = Application.Current.MainWindow;

				if (window.ShowDialog() == true)
				{
					await RefreshAsync();
					StatusMessage = "Категорията е редактирана успешно.";
				}
			}
			catch (Exception ex)
			{
				StatusMessage = $"Грешка при редактиране: {ex.Message}";
			}
		}
	}
}
