
using System.Windows.Controls;
using HouseholdExpenses.ViewModels;

namespace HouseholdExpenses.Views.Pages
{
	public partial class ExpensesPage : UserControl
	{
		private readonly ExpensesViewModel _viewModel;

		public ExpensesPage(ExpensesViewModel viewModel)
		{
			InitializeComponent();

			_viewModel = viewModel;
			DataContext = viewModel;

			Loaded += ExpensesPage_Loaded;
		}

		private async void ExpensesPage_Loaded(
			object sender,
			System.Windows.RoutedEventArgs e)
		{
			await _viewModel.LoadTodayExpensesAsync();
		}
	}
}
