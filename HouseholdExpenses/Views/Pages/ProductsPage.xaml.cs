
using HouseholdExpenses.ViewModels;
using System.Windows.Controls;

namespace HouseholdExpenses.Views.Pages
{
	public partial class ProductsPage : UserControl
	{
		public ProductsPage(ProductsViewModel viewModel)
		{
			InitializeComponent();

			DataContext = viewModel;
		}
	}
}
