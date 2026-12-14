
using HouseholdExpenses.Models;
using HouseholdExpenses.ViewModels;
using System;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace HouseholdExpenses.Views.Pages.Reports
{
	public partial class DynamicsTab : UserControl
	{
		private ReportsViewModel? _viewModel;

		private const double MaxBarHeight = 300;

		public DynamicsTab()
		{
			InitializeComponent();

			DataContextChanged += DynamicsTab_DataContextChanged;
			Loaded += DynamicsTab_Loaded;

			DynamicsScrollViewer.SizeChanged
				+= DynamicsScrollViewer_SizeChanged;
		}

		private void DynamicsTab_Loaded(object sender, RoutedEventArgs e)
		{
			AttachViewModel();
			UpdateChart();
		}

		private void DynamicsTab_DataContextChanged(
			object sender,
			DependencyPropertyChangedEventArgs e)
		{
			AttachViewModel();
		}

		private void DynamicsScrollViewer_SizeChanged(
			object sender,
			SizeChangedEventArgs e)
		{
			UpdateChartWidth();
		}

		private void AttachViewModel()
		{
			if (_viewModel != null)
			{
				_viewModel.DynamicsSummaries.CollectionChanged
					-= DynamicsSummaries_CollectionChanged;
			}

			_viewModel = DataContext as ReportsViewModel;

			if (_viewModel != null)
			{
				_viewModel.DynamicsSummaries.CollectionChanged
					+= DynamicsSummaries_CollectionChanged;
			}

			Dispatcher.BeginInvoke(
				new Action(UpdateChart),
				DispatcherPriority.Loaded);
		}

		private void DynamicsSummaries_CollectionChanged(
			object? sender,
			NotifyCollectionChangedEventArgs e)
		{
			Dispatcher.BeginInvoke(
				new Action(UpdateChart),
				DispatcherPriority.Loaded);
		}

		private void UpdateChart()
		{
			if (_viewModel == null)
				return;

			var summaries = _viewModel.DynamicsSummaries;

			if (summaries.Count == 0)
			{
				DynamicsItemsControl.Width = double.NaN;
				return;
			}

			// Максималната обща сума определя височината на графиката.
			decimal maxAmount = summaries.Max(x => x.TotalAmount);

			foreach (DynamicsExpenseSummary item in summaries)
			{
				item.TotalBarHeight =
					GetBarHeight(item.TotalAmount, maxAmount);

				item.MandatoryBarHeight =
					GetBarHeight(item.MandatoryAmount, maxAmount);

				item.AdditionalBarHeight =
					GetBarHeight(item.AdditionalAmount, maxAmount);
			}

			// Обновяване на колоните.
			DynamicsItemsControl.Items.Refresh();

			UpdateChartWidth();
		}

		private static double GetBarHeight(
			decimal amount,
			decimal maxAmount)
		{
			if (amount <= 0 || maxAmount <= 0)
				return 0;

			double height =
				(double)(amount / maxAmount) * MaxBarHeight;

			return Math.Clamp(height, 0, MaxBarHeight);
		}

		private void UpdateChartWidth()
		{
			if (_viewModel == null)
				return;

			double availableWidth = DynamicsScrollViewer.ViewportWidth;

			if (availableWidth <= 0)
				return;

			int count = _viewModel.DynamicsSummaries.Count;

			const double minimumGroupWidth = 55;

			double requiredWidth = count * minimumGroupWidth;

			DynamicsItemsControl.Width =
				Math.Max(availableWidth, requiredWidth);
		}
	}
}
