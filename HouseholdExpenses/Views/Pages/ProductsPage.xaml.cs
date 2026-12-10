
using HouseholdExpenses.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace HouseholdExpenses.Views.Pages
{
	public partial class ProductsPage : UserControl
	{
		private readonly ProductsViewModel _viewModel;

		public ProductsPage(ProductsViewModel viewModel)
		{
			InitializeComponent();

			_viewModel = viewModel;
			DataContext = viewModel;
		}

		private async void ProductsPage_Loaded(
			object sender,
			RoutedEventArgs e)
		{
			await _viewModel.RefreshAsync();
		}
	}
}
