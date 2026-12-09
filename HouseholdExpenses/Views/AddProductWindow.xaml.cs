
using HouseholdExpenses.Models;
using HouseholdExpenses.ViewModels;
using System.Windows;

namespace HouseholdExpenses.Views
{
	public partial class AddProductWindow : Window
	{
		public AddProductWindow(AddProductViewModel viewModel)
		{
			InitializeComponent();

			DataContext = viewModel;

			viewModel.RequestClose += result =>
			{
				DialogResult = result;
			};
		}

		private void CategoryDropdownButton_Click(
			object sender,
			RoutedEventArgs e)
		{
			if (DataContext is AddProductViewModel viewModel)
			{
				viewModel.IsCategoryPopupOpen =
					!viewModel.IsCategoryPopupOpen;

				CategoryTextBox.Focus();
			}
		}

		public Product? CreatedProduct =>
			((AddProductViewModel)DataContext).CreatedProduct;
	}
}
