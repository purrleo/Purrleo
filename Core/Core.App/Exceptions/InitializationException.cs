//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Core.App.Exceptions
{
	/// <summary>
	/// Thrown if the application is used but not initialized.
	/// </summary>
	public class InitializationException : Exception
	{

		#region constants

		/// <summary>
		/// Default Message
		/// </summary>
		private const string _defaultMessage = "An error occured during initialization!";

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="InitializationException"/> class with the default message.
		/// </summary>
		public InitializationException() : base(_defaultMessage) { }

		/// <summary>
		/// Initializes a new instance of the <see cref="InitializationException"/> class with a given message.
		/// </summary>
		/// <param name="message">Message</param>
		public InitializationException(string message) : base(message) { }

		/// <summary>
		/// Initializes a new instance of the <see cref="InitializationException"/> class with a given message and inner exception.
		/// </summary>
		/// <param name="message">Message</param>
		/// <param name="innerException">Inner Exception</param>
		public InitializationException(string message, Exception innerException) : base(message, innerException) { }

		#endregion

	}
}