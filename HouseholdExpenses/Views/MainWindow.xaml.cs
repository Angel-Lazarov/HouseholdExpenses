
using System.Reflection;
using System.Windows;
using HouseholdExpenses.ViewModels;

namespace HouseholdExpenses.Views
{
	public partial class MainWindow : Window
	{
		public string AppVersion { get; } =
			$"Version {Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]}";

		public MainWindow(MainViewModel viewModel)
		{
			InitializeComponent();
			DataContext = viewModel;
		}
	}
}
