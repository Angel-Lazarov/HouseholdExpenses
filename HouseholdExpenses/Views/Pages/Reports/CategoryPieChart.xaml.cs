
using HouseholdExpenses.ViewModels;
using System;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace HouseholdExpenses.Views.Pages.Reports
{
	public partial class CategoryPieChart : UserControl
	{
		private static readonly Brush[] ChartColors =
		{
			new SolidColorBrush(Color.FromRgb(49, 91, 133)),
			new SolidColorBrush(Color.FromRgb(76, 145, 110)),
			new SolidColorBrush(Color.FromRgb(224, 153, 74)),
			new SolidColorBrush(Color.FromRgb(154, 111, 190)),
			new SolidColorBrush(Color.FromRgb(210, 105, 105)),
			new SolidColorBrush(Color.FromRgb(75, 157, 177)),
			new SolidColorBrush(Color.FromRgb(145, 155, 169)),
			new SolidColorBrush(Color.FromRgb(190, 160, 90))
		};

		public CategoryPieChart()
		{
			InitializeComponent();

			DataContextChanged += CategoryPieChart_DataContextChanged;
			Loaded += CategoryPieChart_Loaded;
			LegendGrid.SizeChanged += LegendGrid_SizeChanged;
		}

		private void CategoryPieChart_Loaded(object sender, RoutedEventArgs e)
		{
			SubscribeToCollection();
			DrawChart();
		}

		private void CategoryPieChart_DataContextChanged(
			object sender,
			DependencyPropertyChangedEventArgs e)
		{
			if (e.OldValue is ReportsViewModel oldViewModel)
			{
				oldViewModel.CategorySummaries.CollectionChanged -=
					CategorySummaries_CollectionChanged;
			}

			SubscribeToCollection();
			DrawChart();
		}

		private void SubscribeToCollection()
		{
			if (DataContext is not ReportsViewModel viewModel)
				return;

			viewModel.CategorySummaries.CollectionChanged -=
				CategorySummaries_CollectionChanged;

			viewModel.CategorySummaries.CollectionChanged +=
				CategorySummaries_CollectionChanged;
		}

		private void CategorySummaries_CollectionChanged(
			object? sender,
			NotifyCollectionChangedEventArgs e)
		{
			DrawChart();
		}

		private void LegendGrid_SizeChanged(
			object sender,
			SizeChangedEventArgs e)
		{
			DrawLegend();
		}

		private void DrawChart()
		{
			if (!IsLoaded)
				return;

			if (DataContext is not ReportsViewModel viewModel)
				return;

			var summaries = viewModel.CategorySummaries
				.Where(x => x.TotalAmount > 0)
				.ToList();

			ChartCanvas.Children.Clear();

			if (summaries.Count == 0)
			{
				LegendGrid.Children.Clear();
				LegendGrid.RowDefinitions.Clear();
				LegendGrid.ColumnDefinitions.Clear();

				var emptyText = new TextBlock
				{
					Text = "Няма разходи за избрания период.",
					Foreground = new SolidColorBrush(
						Color.FromRgb(113, 128, 150)),
					FontSize = 13
				};

				ChartCanvas.Children.Add(emptyText);

				Canvas.SetLeft(emptyText, 35);
				Canvas.SetTop(emptyText, 95);

				return;
			}

			decimal total = summaries.Sum(x => x.TotalAmount);

			if (total <= 0)
				return;

			const double centerX = 140;
			const double centerY = 110;
			const double radius = 95;
			const double innerRadius = 39;

			double currentAngle = -90;

			var sectors = summaries.Select((item, index) =>
			{
				double sweepAngle =
					(double)(item.TotalAmount / total) * 360;

				var sector = new
				{
					Item = item,
					Index = index,
					StartAngle = currentAngle,
					SweepAngle = sweepAngle
				};

				currentAngle += sweepAngle;

				return sector;
			}).ToList();

			// Изчертаване на секторите.
			foreach (var sector in sectors)
			{
				if (summaries.Count == 1)
				{
					var circle = new Ellipse
					{
						Width = radius * 2,
						Height = radius * 2,
						Fill = ChartColors[sector.Index % ChartColors.Length]
					};

					Canvas.SetLeft(circle, centerX - radius);
					Canvas.SetTop(circle, centerY - radius);

					ChartCanvas.Children.Add(circle);
					continue;
				}

				Point startPoint = GetPoint(
					centerX,
					centerY,
					radius,
					sector.StartAngle);

				Point endPoint = GetPoint(
					centerX,
					centerY,
					radius,
					sector.StartAngle + sector.SweepAngle);

				PathFigure figure = new PathFigure
				{
					StartPoint = new Point(centerX, centerY),
					IsClosed = true
				};

				figure.Segments.Add(
					new LineSegment(startPoint, true));

				figure.Segments.Add(
					new ArcSegment(
						endPoint,
						new Size(radius, radius),
						0,
						sector.SweepAngle > 180,
						SweepDirection.Clockwise,
						true));

				PathGeometry geometry = new PathGeometry();
				geometry.Figures.Add(figure);

				ChartCanvas.Children.Add(new Path
				{
					Data = geometry,
					Fill = ChartColors[sector.Index % ChartColors.Length]
				});
			}

			// Централно поле с общата сума.
			var centerCircle = new Ellipse
			{
				Width = innerRadius * 2,
				Height = innerRadius * 2,
				Fill = Brushes.White
			};

			Canvas.SetLeft(centerCircle, centerX - innerRadius);
			Canvas.SetTop(centerCircle, centerY - innerRadius);

			ChartCanvas.Children.Add(centerCircle);

			var centerText = new StackPanel
			{
				Width = 100,
				Height = 48,
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center
			};

			centerText.Children.Add(new TextBlock
			{
				Text = "Общо",
				FontSize = 11,
				Foreground = new SolidColorBrush(
					Color.FromRgb(113, 128, 150)),
				HorizontalAlignment = HorizontalAlignment.Center
			});

			centerText.Children.Add(new TextBlock
			{
				Text = $"{total:N2} €",
				FontSize = 13,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(
					Color.FromRgb(38, 52, 73)),
				HorizontalAlignment = HorizontalAlignment.Center
			});

			Canvas.SetLeft(centerText, centerX - 50);
			Canvas.SetTop(centerText, centerY - 24);

			ChartCanvas.Children.Add(centerText);

			DrawLegend();
		}

		private void DrawLegend()
		{
			if (!IsLoaded)
				return;

			if (DataContext is not ReportsViewModel viewModel)
				return;

			var summaries = viewModel.CategorySummaries
				.Where(x => x.TotalAmount > 0)
				.ToList();

			LegendGrid.Children.Clear();
			LegendGrid.RowDefinitions.Clear();
			LegendGrid.ColumnDefinitions.Clear();

			if (summaries.Count == 0)
				return;

			// Определяне на броя колони според наличната широчина.
			double availableWidth = LegendGrid.ActualWidth;

			if (availableWidth <= 0)
				return;

			int columnCount = availableWidth switch
			{
				< 550 => 1,
				< 850 => 2,
				< 1150 => 3,
				_ => 4
			};

			for (int i = 0; i < columnCount; i++)
			{
				LegendGrid.ColumnDefinitions.Add(
					new ColumnDefinition());
			}

			int rowCount = (int)Math.Ceiling(
				summaries.Count / (double)columnCount);

			for (int i = 0; i < rowCount; i++)
			{
				LegendGrid.RowDefinitions.Add(
					new RowDefinition
					{
						Height = GridLength.Auto
					});
			}

			for (int i = 0; i < summaries.Count; i++)
			{
				var item = summaries[i];
				Brush color = ChartColors[i % ChartColors.Length];

				var categoryPanel = new StackPanel
				{
					Margin = new Thickness(8, 8, 12, 8)
				};

				var titleRow = new StackPanel
				{
					Orientation = Orientation.Horizontal
				};

				titleRow.Children.Add(new Ellipse
				{
					Width = 9,
					Height = 9,
					Fill = color,
					Margin = new Thickness(0, 0, 7, 0),
					VerticalAlignment = VerticalAlignment.Center
				});

				titleRow.Children.Add(new TextBlock
				{
					Text = item.CategoryName,
					FontSize = 13,
					FontWeight = FontWeights.SemiBold,
					Foreground = new SolidColorBrush(
						Color.FromRgb(38, 52, 73)),
					TextTrimming = TextTrimming.CharacterEllipsis,
					VerticalAlignment = VerticalAlignment.Center
				});

				categoryPanel.Children.Add(titleRow);

				categoryPanel.Children.Add(new TextBlock
				{
					Text = $"{item.TotalAmount:N2} €  •  {item.Percentage:N1}%",
					FontSize = 12,
					Foreground = new SolidColorBrush(
						Color.FromRgb(113, 128, 150)),
					Margin = new Thickness(16, 3, 0, 0)
				});

				int row = i / columnCount;
				int column = i % columnCount;

				Grid.SetRow(categoryPanel, row);
				Grid.SetColumn(categoryPanel, column);

				LegendGrid.Children.Add(categoryPanel);
			}
		}

		private static Point GetPoint(
			double centerX,
			double centerY,
			double radius,
			double angle)
		{
			double radians = angle * Math.PI / 180;

			return new Point(
				centerX + radius * Math.Cos(radians),
				centerY + radius * Math.Sin(radians));
		}
	}
}
