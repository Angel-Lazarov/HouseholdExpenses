using HouseholdExpenses.Commands;
using HouseholdExpenses.Models;
using HouseholdExpenses.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HouseholdExpenses.ViewModels
{
	public class AddCategoryViewModel : ViewModelBase
	{
		private readonly CategoryService _categoryService;

		private string _categoryName = string.Empty;
		private string? _errorMessage;
		private bool _isSaving;
		private int? _editingCategoryId;

		public event Action<bool?>? RequestClose;

		public AddCategoryViewModel(CategoryService categoryService)
		{
			_categoryService = categoryService;

			SaveCommand = new RelayCommand(
				async () => await SaveAsync(),
				() => !IsSaving);

			CancelCommand = new RelayCommand(
				() => RequestClose?.Invoke(false));
		}

		public string WindowTitle =>
			_editingCategoryId.HasValue
				? "Редакция на категория"
				: "Нова категория";

		public string SaveButtonText =>
			_editingCategoryId.HasValue
				? "Запази промените"
				: "Създай категория";

		public string CategoryName
		{
			get => _categoryName;
			set
			{
				if (_categoryName == value)
					return;

				_categoryName = value;
				OnPropertyChanged();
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

		public ICommand SaveCommand { get; }

		public ICommand CancelCommand { get; }

		public void SetCategoryForEditing(Category category)
		{
			_editingCategoryId = category.Id;

			CategoryName = category.Name;

			OnPropertyChanged(nameof(WindowTitle));
			OnPropertyChanged(nameof(SaveButtonText));
		}

		private async Task SaveAsync()
		{
			if (IsSaving)
				return;

			ErrorMessage = null;

			if (string.IsNullOrWhiteSpace(CategoryName))
			{
				ErrorMessage = "Въведи име на категорията.";
				return;
			}

			IsSaving = true;

			try
			{
				if (_editingCategoryId.HasValue)
				{
					await _categoryService.UpdateAsync(
						_editingCategoryId.Value,
						CategoryName);
				}
				else
				{
					Category category = new()
					{
						Name = CategoryName.Trim()
					};

					await _categoryService.AddAsync(category);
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
}