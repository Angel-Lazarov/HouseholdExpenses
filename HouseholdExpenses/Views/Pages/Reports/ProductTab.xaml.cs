using HouseholdExpenses.Models;
using HouseholdExpenses.ViewModels;
using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace HouseholdExpenses.Views.Pages.Reports
{
	public partial class ProductTab : UserControl
	{
		private ReportsViewModel? _viewModel;

		private ICollectionView? _productOptionsView;

		private bool _isUpdatingProductSelector;
		private string _productSearchText = string.Empty;

		private const double LeftMargin = 58;
		private const double RightMargin = 18;
		private const double TopMargin = 12;
		private const double BottomMargin = 32;

		private readonly Brush LineBrush =
			new SolidColorBrush(Color.FromRgb(49, 117, 177));

		private readonly Brush GridBrush =
			new SolidColorBrush(Color.FromRgb(226, 232, 240));

		private readonly Brush TextBrush =
			new SolidColorBrush(Color.FromRgb(113, 128, 150));

		public ProductTab()
		{
			InitializeComponent();
		}

		private void ProductTab_DataContextChanged(
			object sender,
			DependencyPropertyChangedEventArgs e)
		{
			DetachViewModel();
			AttachViewModel();
			DrawChart();
		}

		private void ProductTab_Loaded(
			object sender,
			RoutedEventArgs e)
		{
			AttachViewModel();
			InitializeProductSelector();
			DrawChart();
		}

		private void ProductTab_Unloaded(
			object sender,
			RoutedEventArgs e)
		{
			DetachViewModel();
		}

		private void AttachViewModel()
		{
			if (_viewModel == null)
			{
				_viewModel = DataContext as ReportsViewModel;

				if (_viewModel != null)
				{
					_viewModel.ProductExpenses.CollectionChanged
						+= ProductExpenses_CollectionChanged;
				}
			}

			InitializeProductSelector();
		}

		private void DetachViewModel()
		{
			if (_viewModel != null)
			{
				_viewModel.ProductExpenses.CollectionChanged
					-= ProductExpenses_CollectionChanged;
			}

			DetachProductSelector();
			_viewModel = null;
		}

		// -------------------------------------------------
		// Product selector
		// -------------------------------------------------

		private void InitializeProductSelector()
		{
			if (_viewModel == null)
				return;

			DetachProductSelector();

			_productOptionsView =
				CollectionViewSource.GetDefaultView(
					_viewModel.ProductOptions);

			if (_productOptionsView != null)
				_productOptionsView.Filter = ProductOptionFilter;

			_isUpdatingProductSelector = true;

			ProductTextBox.Text =
				_viewModel.SelectedProduct?.Name ?? string.Empty;

			_productSearchText = string.Empty;

			_isUpdatingProductSelector = false;

			ProductSuggestionsList.SelectedIndex = -1;
			ProductSuggestionsPopup.IsOpen = false;
		}

		private void DetachProductSelector()
		{
			if (ProductSuggestionsPopup != null)
				ProductSuggestionsPopup.IsOpen = false;

			if (_productOptionsView != null)
			{
				_productOptionsView.Filter = null;
				_productOptionsView = null;
			}

			_productSearchText = string.Empty;
			_isUpdatingProductSelector = false;
		}

		private bool ProductOptionFilter(object item)
		{
			if (item is not Product product)
				return false;

			if (string.IsNullOrWhiteSpace(_productSearchText))
				return true;

			return product.Name.Contains(
				_productSearchText,
				StringComparison.CurrentCultureIgnoreCase);
		}

		private void ProductTextBox_TextChanged(
			object sender,
			TextChangedEventArgs e)
		{
			if (_isUpdatingProductSelector ||
				_viewModel == null)
			{
				return;
			}

			string searchText = ProductTextBox.Text;

			_productSearchText = searchText.Trim();

			// Ако потребителят започне да пише различно име,
			// премахваме предишния избран продукт.
			if (_viewModel.SelectedProduct != null &&
				!string.Equals(
					searchText,
					_viewModel.SelectedProduct.Name,
					StringComparison.CurrentCultureIgnoreCase))
			{
				_viewModel.SelectedProduct = null;
			}

			_productOptionsView?.Refresh();

			ProductSuggestionsList.SelectedIndex = -1;

			ProductSuggestionsPopup.IsOpen =
				ProductSuggestionsList.Items.Count > 0;
		}

		private void ProductDropdownButton_Click(
			object sender,
			RoutedEventArgs e)
		{
			if (_viewModel == null)
				return;

			_isUpdatingProductSelector = true;

			ProductTextBox.Text = string.Empty;
			_productSearchText = string.Empty;

			_isUpdatingProductSelector = false;

			_productOptionsView?.Refresh();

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
					{
						ProductSuggestionsList.SelectedIndex = 0;
					}
					else if (ProductSuggestionsList.SelectedIndex <
							 ProductSuggestionsList.Items.Count - 1)
					{
						ProductSuggestionsList.SelectedIndex++;
					}
				}
				else
				{
					if (ProductSuggestionsList.SelectedIndex < 0)
					{
						ProductSuggestionsList.SelectedIndex =
							ProductSuggestionsList.Items.Count - 1;
					}
					else if (ProductSuggestionsList.SelectedIndex > 0)
					{
						ProductSuggestionsList.SelectedIndex--;
					}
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
			int currentIndex =
				ProductSuggestionsList.SelectedIndex;

			int newIndex = currentIndex;

			if (key == Key.Down)
			{
				if (currentIndex < 0)
				{
					newIndex = 0;
				}
				else if (currentIndex <
						 ProductSuggestionsList.Items.Count - 1)
				{
					newIndex = currentIndex + 1;
				}
			}
			else if (key == Key.Up)
			{
				if (currentIndex < 0)
				{
					newIndex =
						ProductSuggestionsList.Items.Count - 1;
				}
				else if (currentIndex > 0)
				{
					newIndex = currentIndex - 1;
				}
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
			if (_viewModel == null)
				return;

			if (ProductSuggestionsList.SelectedItem
				is not Product product)
			{
				return;
			}

			CommitProductSelection(product);
		}

		private void CommitProductSelection(Product product)
		{
			if (_viewModel == null)
				return;

			_isUpdatingProductSelector = true;

			_productSearchText = string.Empty;

			_productOptionsView?.Refresh();

			_viewModel.SelectedProduct = product;

			ProductTextBox.Text = product.Name;
			ProductTextBox.CaretIndex = product.Name.Length;

			ProductSuggestionsPopup.IsOpen = false;
			ProductSuggestionsList.SelectedIndex = -1;

			_isUpdatingProductSelector = false;

			Keyboard.Focus(ProductTextBox);
		}

		// -------------------------------------------------
		// Price chart
		// -------------------------------------------------

		private void ProductExpenses_CollectionChanged(
			object? sender,
			NotifyCollectionChangedEventArgs e)
		{
			DrawChart();
		}

		private void PriceChartCanvas_SizeChanged(
			object sender,
			SizeChangedEventArgs e)
		{
			DrawChart();
		}

		private void DrawChart()
		{
			if (PriceChartCanvas == null)
				return;

			PriceChartCanvas.Children.Clear();

			if (!IsLoaded)
				return;

			double width = PriceChartCanvas.ActualWidth;
			double height = PriceChartCanvas.ActualHeight;

			if (width <= LeftMargin + RightMargin ||
				height <= TopMargin + BottomMargin)
			{
				return;
			}

			var expenses = _viewModel?.ProductExpenses
				.OrderBy(e => e.PurchaseDate)
				.ThenBy(e => e.Id)
				.ToList();

			if (expenses == null || expenses.Count == 0)
			{
				AddText(
					"Няма покупки за избрания продукт и период.",
					width / 2 - 150,
					height / 2 - 10,
					13,
					TextBrush);

				return;
			}

			double plotWidth =
				width - LeftMargin - RightMargin;

			double plotHeight =
				height - TopMargin - BottomMargin;

			decimal minPrice = expenses.Min(e => e.Price);
			decimal maxPrice = expenses.Max(e => e.Price);

			decimal priceRange = maxPrice - minPrice;

			decimal padding = priceRange == 0
				? Math.Max(Math.Abs(maxPrice) * 0.1m, 0.1m)
				: priceRange * 0.15m;

			decimal minAxisPrice = Math.Max(0, minPrice - padding);
			decimal maxAxisPrice = maxPrice + padding;

			if (maxAxisPrice <= minAxisPrice)
				maxAxisPrice = minAxisPrice + 0.1m;

			DateOnly minDate = expenses.Min(e => e.PurchaseDate);
			DateOnly maxDate = expenses.Max(e => e.PurchaseDate);

			int totalDays = maxDate.DayNumber - minDate.DayNumber;

			double GetX(DateOnly date)
			{
				if (totalDays == 0)
					return LeftMargin + plotWidth / 2;

				double ratio =
					(double)(date.DayNumber - minDate.DayNumber)
					/ totalDays;

				return LeftMargin + ratio * plotWidth;
			}

			double GetY(decimal price)
			{
				double ratio =
					(double)((price - minAxisPrice) /
					(maxAxisPrice - minAxisPrice));

				return TopMargin + plotHeight * (1 - ratio);
			}

			DrawHorizontalGrid(
				plotWidth,
				plotHeight,
				minAxisPrice,
				maxAxisPrice);

			DrawDateLabels(
				expenses,
				plotWidth,
				height);

			DrawPriceLine(
				expenses,
				GetX,
				GetY);

			DrawPricePoints(
				expenses,
				GetX,
				GetY);
		}

		private void DrawHorizontalGrid(
			double plotWidth,
			double plotHeight,
			decimal minPrice,
			decimal maxPrice)
		{
			const int divisions = 4;

			for (int i = 0; i <= divisions; i++)
			{
				double y =
					TopMargin + plotHeight * i / divisions;

				decimal price =
					maxPrice -
					(maxPrice - minPrice) * i / divisions;

				var line = new Line
				{
					X1 = LeftMargin,
					X2 = LeftMargin + plotWidth,
					Y1 = y,
					Y2 = y,
					Stroke = GridBrush,
					StrokeThickness = 1
				};

				PriceChartCanvas.Children.Add(line);

				AddText(
					$"{price:N2} €",
					0,
					y - 9,
					11,
					TextBrush);
			}
		}

		private void DrawDateLabels(
			System.Collections.Generic.List<Expense> expenses,
			double plotWidth,
			double height)
		{
			DateOnly firstDate = expenses.First().PurchaseDate;
			DateOnly lastDate = expenses.Last().PurchaseDate;

			if (firstDate == lastDate)
			{
				AddText(
					firstDate.ToString("dd.MM.yyyy"),
					LeftMargin + plotWidth / 2 - 32,
					height - BottomMargin + 8,
					11,
					TextBrush);

				return;
			}

			const int labelsCount = 5;

			int totalDays =
				lastDate.DayNumber - firstDate.DayNumber;

			for (int i = 0; i < labelsCount; i++)
			{
				double ratio =
					(double)i / (labelsCount - 1);

				double x =
					LeftMargin + plotWidth * ratio;

				DateOnly date =
					DateOnly.FromDayNumber(
						firstDate.DayNumber +
						(int)Math.Round(totalDays * ratio));

				string format =
					firstDate.Year == lastDate.Year
					? "dd.MM"
					: "dd.MM.yy";

				string label = date.ToString(format);

				double offset = i == 0
					? 0
					: i == labelsCount - 1
						? 48
						: 24;

				AddText(
					label,
					x - offset,
					height - BottomMargin + 8,
					11,
					TextBrush);
			}
		}

		private void DrawPriceLine(
			System.Collections.Generic.List<Expense> expenses,
			Func<DateOnly, double> getX,
			Func<decimal, double> getY)
		{
			if (expenses.Count < 2)
				return;

			var polyline = new Polyline
			{
				Stroke = LineBrush,
				StrokeThickness = 2,
				StrokeLineJoin = PenLineJoin.Round
			};

			foreach (var expense in expenses)
			{
				polyline.Points.Add(
					new Point(
						getX(expense.PurchaseDate),
						getY(expense.Price)));
			}

			PriceChartCanvas.Children.Add(polyline);
		}

		private void DrawPricePoints(
			System.Collections.Generic.List<Expense> expenses,
			Func<DateOnly, double> getX,
			Func<decimal, double> getY)
		{
			foreach (var expense in expenses)
			{
				double x = getX(expense.PurchaseDate);
				double y = getY(expense.Price);

				var point = new Ellipse
				{
					Width = 9,
					Height = 9,
					Fill = LineBrush,
					Stroke = Brushes.White,
					StrokeThickness = 2,
					ToolTip =
						$"Дата: {expense.PurchaseDate:dd.MM.yyyy}\n" +
						$"Количество: {expense.Quantity}\n" +
						$"Единична цена: {expense.Price:N2} €\n" +
						$"Обща сума: {expense.TotalAmount:N2} €"
				};

				Canvas.SetLeft(point, x - 4.5);
				Canvas.SetTop(point, y - 4.5);

				PriceChartCanvas.Children.Add(point);
			}
		}

		private void AddText(
			string text,
			double left,
			double top,
			double fontSize,
			Brush foreground)
		{
			var textBlock = new TextBlock
			{
				Text = text,
				FontSize = fontSize,
				Foreground = foreground,
				IsHitTestVisible = false
			};

			Canvas.SetLeft(textBlock, left);
			Canvas.SetTop(textBlock, top);

			PriceChartCanvas.Children.Add(textBlock);
		}
	}
}