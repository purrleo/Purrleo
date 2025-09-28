//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Modules.Logging;
using System.Threading.Tasks;
using System;

namespace Purrleo.Modules.Error
{
	/// <summary>
	/// Implements error management functionality.
	/// </summary>
	public sealed class ErrorHandler     
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the EHandler class.
		/// </summary>
		/// <param name="appDataDirectory">Application app data directory</param>
		/// <param name="logSubDirectory">Dedicated log directory</param>
		public ErrorHandler(string appDataDirectory, string logSubDirectory)
		{
			ErrorLogger = new LoggingHandler(appDataDirectory, logSubDirectory);
		}

		#endregion

		#region members
		
		/// <summary>
		/// Gets the ErrorLogger.
		/// </summary>
		public LoggingHandler ErrorLogger { get; }

		#endregion

		#region methods

		/// <summary>
		/// Log an exception.
		/// </summary>
		/// <param name="exception">The occured exception.</param>
		public async Task Log(Exception exception)
		{
			await ErrorLogger.LogLocalAsync($"{exception.Message}\n{exception.StackTrace}", DateTime.Now);
		}

		#endregion

	}
}