using HouseholdExpenses.ViewModels;
using System.Windows.Controls;

namespace HouseholdExpenses.Views.Pages
{
	public partial class CategoriesPage : UserControl
	{
		public CategoriesPage(CategoriesViewModel viewModel)
		{
			InitializeComponent();

			DataContext = viewModel;
		}
	}
}