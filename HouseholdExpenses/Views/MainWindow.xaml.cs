
using System.Windows;
using HouseholdExpenses.ViewModels;

namespace HouseholdExpenses.Views
{
	public partial class MainWindow : Window
	{
		public MainWindow(MainViewModel viewModel)
		{
			InitializeComponent();
			DataContext = viewModel;
		}
	}
}
