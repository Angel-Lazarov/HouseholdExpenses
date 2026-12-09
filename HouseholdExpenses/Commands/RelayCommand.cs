//using System.Windows.Input;

//namespace HouseholdExpenses.Commands
//{
//	public class RelayCommand : ICommand
//	{
//		private readonly Action _execute;
//		private readonly Func<bool>? _canExecute;

//		public RelayCommand(Action execute,	Func<bool>? canExecute = null)
//		{
//			_execute = execute;
//			_canExecute = canExecute;
//		}

//		public event EventHandler? CanExecuteChanged;

//		public bool CanExecute(object? parameter)
//		{
//			return _canExecute?.Invoke() ?? true;
//		}

//		public void Execute(object? parameter)
//		{
//			_execute();
//		}

//		public void RaiseCanExecuteChanged()
//		{
//			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
//		}
//	}
//}


using System;
using System.IO;
using System.Windows.Input;

namespace HouseholdExpenses.Commands
{
	public class RelayCommand : ICommand
	{
		private readonly Action _execute;
		private readonly Func<bool>? _canExecute;

		public RelayCommand(Action execute, Func<bool>? canExecute = null)
		{
			_execute = execute;
			_canExecute = canExecute;
		}

		public event EventHandler? CanExecuteChanged;

		public bool CanExecute(object? parameter)
		{
			return _canExecute?.Invoke() ?? true;
		}

		public void Execute(object? parameter)
		{
			try
			{
				File.AppendAllText(
					Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log"),
					"RelayCommand.Execute започна." + Environment.NewLine);

				_execute();

				File.AppendAllText(
					Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log"),
					"RelayCommand.Execute приключи." + Environment.NewLine);
			}
			catch (Exception ex)
			{
				File.AppendAllText(
					Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug.log"),
					ex.ToString() + Environment.NewLine);
				throw;
			}
		}

		public void RaiseCanExecuteChanged()
		{
			CanExecuteChanged?.Invoke(this, EventArgs.Empty);
		}
	}
}
