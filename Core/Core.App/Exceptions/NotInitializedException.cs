//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Core.App.Exceptions
{
	/// <summary>
	/// Thrown if the application is used but not initialized.
	/// </summary>
	public class NotInitializedException : Exception
	{

		#region constants

		/// <summary>
		/// Default Message
		/// </summary>
		private const string _defaultMessage = "Object has not been initialized!";

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="NotInitializedException"/> class with the default message.
		/// </summary>
		public NotInitializedException() : base(_defaultMessage) { }

		/// <summary>
		/// Initializes a new instance of the <see cref="NotInitializedException"/> class with a given message.
		/// </summary>
		/// <param name="message">Message</param>
		public NotInitializedException(string message) : base(message) { }

		/// <summary>
		/// Initializes a new instance of the <see cref="NotInitializedException"/> class with a given message and inner exception.
		/// </summary>
		/// <param name="message">Message</param>
		/// <param name="innerException">Inner Exception</param>
		public NotInitializedException(string message, Exception innerException) : base(message, innerException) { }

		#endregion

	}
}