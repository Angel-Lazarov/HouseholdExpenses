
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

			ProductSuggestionsList.SelectedIndex = -1;
		}

		private void ProductDropdownButton_Click(
			object sender,
			RoutedEventArgs e)
		{
			if (DataContext is not AddExpenseViewModel viewModel)
				return;

			viewModel.ProductSearchText = string.Empty;
			ProductTextBox.Text = string.Empty;

			ProductSuggestionsList.SelectedIndex = -1;

			ProductSuggestionsPopup.IsOpen =
				ProductSuggestionsList.Items.Count > 0;

			Keyboard.Focus(ProductTextBox);
		}

		private void ProductTextBox_PreviewKeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				ProductSuggestionsPopup.IsOpen = false;
				ProductSuggestionsList.SelectedIndex = -1;
				e.Handled = true;
				return;
			}

			if (!ProductSuggestionsPopup.IsOpen ||
				ProductSuggestionsList.Items.Count == 0)
			{
				return;
			}

			if (e.Key == Key.Down || e.Key == Key.Up)
			{
				if (e.Key == Key.Down)
				{
					if (ProductSuggestionsList.SelectedIndex < 0)
						ProductSuggestionsList.SelectedIndex = 0;
					else if (ProductSuggestionsList.SelectedIndex <
							 ProductSuggestionsList.Items.Count - 1)
						ProductSuggestionsList.SelectedIndex++;
				}
				else
				{
					if (ProductSuggestionsList.SelectedIndex < 0)
						ProductSuggestionsList.SelectedIndex =
							ProductSuggestionsList.Items.Count - 1;
					else if (ProductSuggestionsList.SelectedIndex > 0)
						ProductSuggestionsList.SelectedIndex--;
				}

				ScrollToSelectedProduct();

				Keyboard.Focus(ProductSuggestionsList);

				e.Handled = true;
			}
			else if (e.Key == Key.Enter)
			{
				if (ProductSuggestionsList.SelectedItem == null)
					ProductSuggestionsList.SelectedIndex = 0;

				SelectSuggestion();
				e.Handled = true;
			}
		}

		private void ProductSuggestionsList_PreviewKeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (e.Key == Key.Down || e.Key == Key.Up)
			{
				MoveProductSelection(e.Key);
				e.Handled = true;
			}
			else if (e.Key == Key.Enter)
			{
				SelectSuggestion();
				e.Handled = true;
			}
			else if (e.Key == Key.Escape)
			{
				ProductSuggestionsPopup.IsOpen = false;
				ProductSuggestionsList.SelectedIndex = -1;

				Keyboard.Focus(ProductTextBox);

				e.Handled = true;
			}
		}

		private void MoveProductSelection(Key key)
		{
			int currentIndex = ProductSuggestionsList.SelectedIndex;
			int newIndex = currentIndex;

			if (key == Key.Down)
			{
				if (currentIndex < 0)
					newIndex = 0;
				else if (currentIndex < ProductSuggestionsList.Items.Count - 1)
					newIndex = currentIndex + 1;
			}
			else if (key == Key.Up)
			{
				if (currentIndex < 0)
					newIndex = ProductSuggestionsList.Items.Count - 1;
				else if (currentIndex > 0)
					newIndex = currentIndex - 1;
			}

			if (newIndex < 0)
				return;

			ProductSuggestionsList.SelectedIndex = newIndex;

			ScrollToSelectedProduct();
		}

		private void ScrollToSelectedProduct()
		{
			if (ProductSuggestionsList.SelectedItem == null)
				return;

			ProductSuggestionsList.UpdateLayout();

			ProductSuggestionsList.ScrollIntoView(
				ProductSuggestionsList.SelectedItem);
		}

		private void ProductSuggestionsList_MouseLeftButtonUp(
			object sender,
			MouseButtonEventArgs e)
		{
			SelectSuggestion();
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

			Keyboard.Focus(ProductTextBox);
			ProductTextBox.CaretIndex = ProductTextBox.Text.Length;
		}
	}
}
