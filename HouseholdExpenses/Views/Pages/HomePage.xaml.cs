using HouseholdExpenses.ViewModels;
using System.Windows.Controls;

namespace HouseholdExpenses.Views.Pages
{
	public partial class HomePage : UserControl
	{
		private readonly HomeViewModel _viewModel;

		public HomePage(HomeViewModel viewModel)
		{
			InitializeComponent();

			_viewModel = viewModel;
			DataContext = _viewModel;

			Loaded += async (_, _) =>
				await _viewModel.LoadDataAsync();
		}
	}
}