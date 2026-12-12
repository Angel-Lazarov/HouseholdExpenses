
using HouseholdExpenses.Services;
using System.Windows.Controls;
using HouseholdExpenses.Commands;
using HouseholdExpenses.Views.Pages;
using System;

namespace HouseholdExpenses.ViewModels
{
	public class MainViewModel : ViewModelBase
	{
		private readonly NavigationService _navigationService;

		public MainViewModel(NavigationService navigationService)
		{
			_navigationService = navigationService;

			_navigationService.PropertyChanged += (_, e) =>
			{
				if (e.PropertyName == nameof(NavigationService.CurrentPage))
					OnPropertyChanged(nameof(CurrentPage));
			};

			NavigateHomeCommand = new RelayCommand(
				() => _navigationService.NavigateTo<HomePage>());

			NavigateExpensesCommand = new RelayCommand(
				() => _navigationService.NavigateTo<ExpensesPage>());

			NavigateProductsCommand = new RelayCommand(
				() => _navigationService.NavigateTo<ProductsPage>());

			NavigateCategoriesCommand = new RelayCommand(
				() => _navigationService.NavigateTo<CategoriesPage>());

			NavigateReportsCommand = new RelayCommand(
				() => _navigationService.NavigateTo<ReportsPage>());
		}

		public string Title { get; } = "Домашни разходи";

		public string CopyrightPeriod
		{
			get
			{
				int currentYear = DateTime.Now.Year;

				return currentYear == 2026
					? "© 2026"
					: $"© 2026–{currentYear}";
			}
		}

		public UserControl? CurrentPage => _navigationService.CurrentPage;

		public RelayCommand NavigateHomeCommand { get; }
		public RelayCommand NavigateExpensesCommand { get; }
		public RelayCommand NavigateProductsCommand { get; }
		public RelayCommand NavigateCategoriesCommand { get; }
		public RelayCommand NavigateReportsCommand { get; }
	}
}
