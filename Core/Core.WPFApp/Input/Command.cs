//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Windows.Input;
using System;

namespace Purrleo.Core.WPFApp.Input
{
	/// <summary>
	/// Implements the <see cref="ICommand">ICommand</see> interface for usage in WPF viewmodels.
	/// </summary>
	public class Command : ICommand
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Command class.
		/// </summary>
		/// <param name="execute">Defines the method to be called when the command is invoked.</param>
		public Command(Action<object?> execute)
		{
			_execute = execute;
		}

		/// <summary>
		/// Initializes a new instance of the Command class.
		/// </summary>
		/// <param name="canExecute">Defines the method that determines whether the command can execute in its current state.</param>
		/// <param name="execute">Defines the method to be called when the command is invoked.</param>
		public Command(Action<object?> execute, Predicate<object?> canExecute)
		{
			_canExecute = canExecute;
			_execute = execute;
		}

		#endregion

		#region members

		private readonly Predicate<object?>? _canExecute;
		private readonly Action<object?> _execute;

		/// <summary>
		/// Occurs when changes occur that affect whether or not the command should execute.
		/// </summary>
		public event EventHandler? CanExecuteChanged;

		#endregion

		#region methods

		/// <summary>
		/// Defines the method that determines whether the command can execute in its current state.
		/// </summary>
		/// <param name="parameter">Data used by the command. If the command does not require data to be passed, this object can be set to null.</param>
		/// <returns></returns>
		public bool CanExecute(object? parameter)
		{
			if (_canExecute != null)
			{
				return _canExecute(parameter);
			}
			return true;
		}

		/// <summary>
		/// Defines the method to be called when the command is invoked.
		/// </summary>
		/// <param name="parameter">Data used by the command. If the command does not require data to be passed, this object can be set to null.</param>
		public void Execute(object? parameter)
		{
			_execute(parameter);
		}

		#endregion

	}
}
