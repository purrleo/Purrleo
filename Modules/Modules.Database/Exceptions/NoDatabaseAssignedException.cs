//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Modules.Database.Exceptions
{
	/// <summary>
	/// Thrown if the <see cref="DBHandler">Database Module</see> is called but not assigned.
	/// </summary>
	public class NoDatabaseAssignedException : Exception
	{

		#region constants

		/// <summary>
		/// Default Message
		/// </summary>
		private const string _defaultMessage = "Database Module was called but not referenced!";

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the NotInitializedException class with the default message.
		/// </summary>
		public NoDatabaseAssignedException() : base(_defaultMessage) { }

		/// <summary>
		/// Initializes a new instance of the NotInitializedException class with a given message.
		/// </summary>
		/// <param name="message">Message</param>
		public NoDatabaseAssignedException(string message) : base(message) { }

		/// <summary>
		/// Initializes a new instance of the NotInitializedException class with a given message and inner exception.
		/// </summary>
		/// <param name="message">Message</param>
		/// <param name="innerException">Inner Exception</param>
		public NoDatabaseAssignedException(string message, Exception innerException) : base(message, innerException) { }

		#endregion

	}
}