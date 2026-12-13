
using HouseholdExpenses.ViewModels;
using System;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace HouseholdExpenses.Views.Pages.Reports
{
	public partial class DynamicsTab : UserControl
	{
		private ReportsViewModel? _viewModel;

		public DynamicsTab()
		{
			InitializeComponent();

			Loaded += DynamicsTab_Loaded;
			DataContextChanged += DynamicsTab_DataContextChanged;
			DynamicsScrollViewer.SizeChanged += DynamicsScrollViewer_SizeChanged;
		}

		private void DynamicsTab_Loaded(object sender, RoutedEventArgs e)
		{
			AttachViewModel();
			UpdateChartWidth();
		}

		private void DynamicsTab_DataContextChanged(
			object sender,
			DependencyPropertyChangedEventArgs e)
		{
			AttachViewModel();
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
				new Action(UpdateChartWidth),
				DispatcherPriority.Loaded);
		}

		private void DynamicsSummaries_CollectionChanged(
			object? sender,
			NotifyCollectionChangedEventArgs e)
		{
			Dispatcher.BeginInvoke(
				new Action(UpdateChartWidth),
				DispatcherPriority.Loaded);
		}

		private void DynamicsScrollViewer_SizeChanged(
			object sender,
			SizeChangedEventArgs e)
		{
			UpdateChartWidth();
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
