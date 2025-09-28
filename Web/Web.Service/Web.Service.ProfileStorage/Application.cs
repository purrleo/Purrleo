//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;

namespace Purrleo.Web.Service.ProfileStorage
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
		private static ProfileStorageServiceObject? _service;

		/// <summary>
		/// Gets or sets the Service instance.
		/// </summary>
		internal static ProfileStorageServiceObject Service
		{
			get
			{
				if (_service == null)
				{
					throw new NotInitializedException("ProfileStorageServiceObject has not been set!");
				}
				return _service;
			}
			set
			{
				if (_service != null)
				{
					throw new InitializationException("ProfileStorageServiceObject has already been set!");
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
			ProfileStorageServiceObject profileStorageService = new ProfileStorageServiceObject(new ProfileStorageServiceConfig(), args);
			profileStorageService.StartHost();
		}

		#endregion

	}
}