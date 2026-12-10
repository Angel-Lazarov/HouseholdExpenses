using HouseholdExpenses.ViewModels;
using System.Windows.Controls;

namespace HouseholdExpenses.Views.Pages
{
	public partial class CategoriesPage : UserControl
	{
		private readonly CategoriesViewModel _viewModel;

		public CategoriesPage(CategoriesViewModel viewModel)
		{
			InitializeComponent();

			_viewModel = viewModel;
			DataContext = viewModel;
		}

		private async void CategoriesPage_Loaded(
			object sender,
			System.Windows.RoutedEventArgs e)
		{
			await _viewModel.RefreshAsync();
		}
	}
}