//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;

namespace Purrleo.Web.Service.Access
{
	/// <summary>
	/// Implements static access properties for the application.
	/// </summary>
	internal static class Application
	{

		#region members

		/// <summary>
		/// Service instance
		/// </summary>
		private static AccessServiceObject? _service;

		/// <summary>
		/// Gets or sets the Service instance.
		/// </summary>
		internal static AccessServiceObject Service
		{
			get
			{
				if (_service == null)
				{
					throw new NotInitializedException("AccessServiceObject has not been set!");
				}
				return _service;
			}
			set
			{
				if (_service != null)
				{
					throw new InitializationException("AccessServiceObject has already been set!");
				}
				_service = value;
			}
		}

		#endregion

		#region methods

		/// <summary>
		/// Called by the framework to start application.
		/// </summary>
		/// <param name="args">Command line arguments</param>
		static void Main(string[] args)
		{
			AccessServiceObject accessService = new AccessServiceObject(new AccessServiceConfig(), args);
			accessService.StartHost();
		}

		#endregion

	}
}
