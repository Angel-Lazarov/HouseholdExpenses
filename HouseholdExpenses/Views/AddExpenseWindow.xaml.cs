
using HouseholdExpenses.Models;
using HouseholdExpenses.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HouseholdExpenses.Views
{
	public partial class AddExpenseWindow : Window
	{
		public AddExpenseWindow(AddExpenseViewModel viewModel)
		{
			InitializeComponent();

			DataContext = viewModel;

			viewModel.RequestClose += result =>
			{
				if (result.HasValue)
					DialogResult = result.Value;
				else
					Close();
			};
		}

		private void ProductTextBox_TextChanged(
			object sender,
			TextChangedEventArgs e)
		{
			if (DataContext is not AddExpenseViewModel viewModel)
				return;

			viewModel.ProductSearchText = ProductTextBox.Text;

			ProductSuggestionsPopup.IsOpen =
				ProductSuggestionsList.Items.Count > 0;
		}

		private void ProductDropdownButton_Click(
			object sender,
			RoutedEventArgs e)
		{
			if (DataContext is not AddExpenseViewModel viewModel)
				return;

			// Празно поле: показваме всички налични продукти.
			viewModel.ProductSearchText = string.Empty;
			ProductTextBox.Text = string.Empty;

			ProductSuggestionsPopup.IsOpen =
				ProductSuggestionsList.Items.Count > 0;

			ProductTextBox.Focus();
		}

		private void ProductTextBox_KeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (e.Key == Key.Down &&
				ProductSuggestionsPopup.IsOpen &&
				ProductSuggestionsList.Items.Count > 0)
			{
				ProductSuggestionsList.SelectedIndex = 0;
				ProductSuggestionsList.Focus();
				e.Handled = true;
			}
			else if (e.Key == Key.Enter &&
					 ProductSuggestionsPopup.IsOpen)
			{
				if (ProductSuggestionsList.SelectedItem == null &&
					ProductSuggestionsList.Items.Count > 0)
				{
					ProductSuggestionsList.SelectedIndex = 0;
				}

				SelectSuggestion();
				e.Handled = true;
			}
			else if (e.Key == Key.Escape)
			{
				ProductSuggestionsPopup.IsOpen = false;
				e.Handled = true;
			}
		}

		private void ProductSuggestionsList_MouseLeftButtonUp(
			object sender,
			MouseButtonEventArgs e)
		{
			SelectSuggestion();
		}

		private void ProductSuggestionsList_KeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				SelectSuggestion();
				e.Handled = true;
			}
			else if (e.Key == Key.Escape)
			{
				ProductSuggestionsPopup.IsOpen = false;
				ProductTextBox.Focus();
				e.Handled = true;
			}
		}

		private void SelectSuggestion()
		{
			if (DataContext is not AddExpenseViewModel viewModel)
				return;

			if (ProductSuggestionsList.SelectedItem
				is not ProductChoice choice)
				return;

			viewModel.SelectChoice(choice);

			ProductSuggestionsPopup.IsOpen = false;
			ProductSuggestionsList.SelectedIndex = -1;

			ProductTextBox.Focus();
			ProductTextBox.CaretIndex = ProductTextBox.Text.Length;
		}
	}
}
