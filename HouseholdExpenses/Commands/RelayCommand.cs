
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace HouseholdExpenses.Commands
{
	public class RelayCommand : ICommand
	{
		private readonly Action? _execute;
		private readonly Func<bool>? _canExecute;

		private readonly Func<object?, Task>? _executeWithParameter;
		private readonly Predicate<object?>? _canExecuteWithParameter;

		// Команда без параметър
		public RelayCommand(
			Action execute,
			Func<bool>? canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		// Асинхронна команда с параметър
		public RelayCommand(
			Func<object?, Task> execute,
			Predicate<object?>? canExecute = null)
		{
			_executeWithParameter = execute;
			_canExecuteWithParameter = canExecute;
		}

		public event EventHandler? CanExecuteChanged;

		public bool CanExecute(object? parameter)
		{
			if (_canExecuteWithParameter != null)
				return _canExecuteWithParameter(parameter);

			return _canExecute?.Invoke() ?? true;
		}

		public async void Execute(object? parameter)
		{
			try
			{
				File.AppendAllText(
					Path.Combine(
						AppDomain.CurrentDomain.BaseDirectory,
						"debug.log"),
					"RelayCommand.Execute започна." + Environment.NewLine);

				if (_executeWithParameter != null)
				{
					await _executeWithParameter(parameter);
				}
				else
				{
					_execute?.Invoke();
				}

				File.AppendAllText(
					Path.Combine(
						AppDomain.CurrentDomain.BaseDirectory,
						"debug.log"),
					"RelayCommand.Execute приключи." + Environment.NewLine);
			}
			catch (Exception ex)
			{
				File.AppendAllText(
					Path.Combine(
						AppDomain.CurrentDomain.BaseDirectory,
						"debug.log"),
					ex + Environment.NewLine);

				MessageBox.Show(
					ex.Message,
					"Грешка при изпълнение на команда",
					MessageBoxButton.OK,
					MessageBoxImage.Error);
			}
		}

		public void RaiseCanExecuteChanged()
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
	}
}
