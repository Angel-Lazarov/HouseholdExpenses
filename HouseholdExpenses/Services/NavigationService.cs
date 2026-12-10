
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Controls;

namespace HouseholdExpenses.Services
{
	public class NavigationService : INotifyPropertyChanged
	{
		private UserControl? _currentPage;
		private readonly IServiceProvider _serviceProvider;

		public NavigationService(IServiceProvider serviceProvider)
		{
			_serviceProvider = serviceProvider;
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public UserControl? CurrentPage
		{
			get => _currentPage;
			set
			{
				if (_currentPage == value)
					return;

				_currentPage = value;
				OnPropertyChanged();
			}
		}

		public void NavigateTo<TPage>()
			where TPage : UserControl
		{
			CurrentPage = _serviceProvider.GetRequiredService<TPage>();
		}

		private void OnPropertyChanged(
			[CallerMemberName] string? propertyName = null)
		{
			PropertyChanged?.Invoke(
				this,
				new PropertyChangedEventArgs(propertyName));
		}
	}
}
