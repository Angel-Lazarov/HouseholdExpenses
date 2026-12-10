using System.Windows;
using HouseholdExpenses.ViewModels;

namespace HouseholdExpenses.Views
{
	public partial class AddCategoryWindow : Window
	{
		public AddCategoryWindow(AddCategoryViewModel viewModel)
		{
			InitializeComponent();

			DataContext = viewModel;

			viewModel.RequestClose += result =>
			{
				DialogResult = result;
			};
		}
	}
}