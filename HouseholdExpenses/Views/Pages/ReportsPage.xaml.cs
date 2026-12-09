using HouseholdExpenses.ViewModels;
using System.Windows.Controls;

namespace HouseholdExpenses.Views.Pages
{
	public partial class ReportsPage : UserControl
	{
		public ReportsPage(ReportsViewModel viewModel)
		{
			InitializeComponent();

			DataContext = viewModel;
		}
	}
}