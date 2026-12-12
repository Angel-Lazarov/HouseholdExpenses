
using HouseholdExpenses.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace HouseholdExpenses.Views.Pages
{
	public partial class ReportsPage : UserControl
	{
		private readonly ReportsViewModel _viewModel;

		public ReportsPage(ReportsViewModel viewModel)
		{
			InitializeComponent();

			_viewModel = viewModel;
			DataContext = viewModel;
		}

		private async void ReportsPage_Loaded(
			object sender,
			RoutedEventArgs e)
		{
			await _viewModel.RefreshAsync();
		}
	}
}
