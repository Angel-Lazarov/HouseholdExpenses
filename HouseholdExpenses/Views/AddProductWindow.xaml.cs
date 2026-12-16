
using HouseholdExpenses.Models;
using HouseholdExpenses.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

			Loaded += (_, _) =>
			{
				ProductNameTextBox.Focus();
				ProductNameTextBox.CaretIndex =
					ProductNameTextBox.Text.Length;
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

		private void ProductNameTextBox_PreviewKeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (DataContext is not AddProductViewModel viewModel)
				return;

			if (e.Key == Key.Down &&
				viewModel.ProductSuggestions.Count > 0)
			{
				viewModel.IsProductPopupOpen = true;
				ProductSuggestionsListBox.Focus();

				if (ProductSuggestionsListBox.SelectedIndex < 0)
					ProductSuggestionsListBox.SelectedIndex = 0;

				ProductSuggestionsListBox.UpdateLayout();

				ProductSuggestionsListBox.ScrollIntoView(
					ProductSuggestionsListBox.SelectedItem);

				e.Handled = true;
			}
		}

		private void ProductSuggestionsListBox_PreviewKeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (DataContext is not AddProductViewModel viewModel)
				return;

			if (e.Key == Key.Down || e.Key == Key.Up)
			{
				int currentIndex =
					ProductSuggestionsListBox.SelectedIndex;

				int newIndex = currentIndex;

				if (e.Key == Key.Down)
				{
					newIndex = Math.Min(
						currentIndex + 1,
						ProductSuggestionsListBox.Items.Count - 1);
				}
				else if (e.Key == Key.Up)
				{
					newIndex = Math.Max(currentIndex - 1, 0);
				}

				if (newIndex >= 0)
				{
					ProductSuggestionsListBox.SelectedIndex = newIndex;

					ProductSuggestionsListBox.UpdateLayout();

					ProductSuggestionsListBox.ScrollIntoView(
						ProductSuggestionsListBox.SelectedItem);
				}

				e.Handled = true;
			}
			else if (e.Key == Key.Enter)
			{
				if (ProductSuggestionsListBox.SelectedItem is ProductSuggestion suggestion)
				{
					viewModel.SelectProductSuggestion(suggestion);
				}

				ProductNameTextBox.Focus();
				ProductNameTextBox.CaretIndex =
					ProductNameTextBox.Text.Length;

				e.Handled = true;
			}
			else if (e.Key == Key.Escape)
			{
				viewModel.IsProductPopupOpen = false;
				ProductNameTextBox.Focus();
				e.Handled = true;
			}
		}

		private void CategoryTextBox_PreviewKeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (DataContext is not AddProductViewModel viewModel)
				return;

			if (e.Key == Key.Down &&
				viewModel.CategorySuggestions.Count > 0)
			{
				viewModel.IsCategoryPopupOpen = true;
				CategorySuggestionsListBox.Focus();

				if (CategorySuggestionsListBox.SelectedIndex < 0)
					CategorySuggestionsListBox.SelectedIndex = 0;

				CategorySuggestionsListBox.UpdateLayout();

				CategorySuggestionsListBox.ScrollIntoView(
					CategorySuggestionsListBox.SelectedItem);

				e.Handled = true;
			}
		}

		private void CategorySuggestionsListBox_PreviewKeyDown(
			object sender,
			KeyEventArgs e)
		{
			if (DataContext is not AddProductViewModel viewModel)
				return;

			if (e.Key == Key.Down || e.Key == Key.Up)
			{
				int currentIndex =
					CategorySuggestionsListBox.SelectedIndex;

				int newIndex = currentIndex;

				if (e.Key == Key.Down)
				{
					newIndex = Math.Min(
						currentIndex + 1,
						CategorySuggestionsListBox.Items.Count - 1);
				}
				else if (e.Key == Key.Up)
				{
					newIndex = Math.Max(currentIndex - 1, 0);
				}

				if (newIndex >= 0)
				{
					CategorySuggestionsListBox.SelectedIndex = newIndex;

					CategorySuggestionsListBox.UpdateLayout();

					CategorySuggestionsListBox.ScrollIntoView(
						CategorySuggestionsListBox.SelectedItem);
				}

				e.Handled = true;
			}
			else if (e.Key == Key.Enter)
			{
				if (CategorySuggestionsListBox.SelectedItem is CategorySuggestion suggestion)
				{
					viewModel.SelectCategorySuggestion(suggestion);
				}

				CategoryTextBox.Focus();
				CategoryTextBox.CaretIndex =
					CategoryTextBox.Text.Length;

				e.Handled = true;
			}
			else if (e.Key == Key.Escape)
			{
				viewModel.IsCategoryPopupOpen = false;
				CategoryTextBox.Focus();
				e.Handled = true;
			}
		}

		private void CategorySuggestionsListBox_MouseLeftButtonUp(
			object sender,
			MouseButtonEventArgs e)
		{
			if (DataContext is not AddProductViewModel viewModel)
				return;

			if (CategorySuggestionsListBox.SelectedItem is CategorySuggestion suggestion)
			{
				viewModel.SelectCategorySuggestion(suggestion);
				CategoryTextBox.Focus();
				CategoryTextBox.CaretIndex =
					CategoryTextBox.Text.Length;
			}
		}

		public Product? CreatedProduct =>
			((AddProductViewModel)DataContext).CreatedProduct;
	}
}
