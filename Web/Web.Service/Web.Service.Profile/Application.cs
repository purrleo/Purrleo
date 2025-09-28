//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;

namespace Purrleo.Web.Service.Profile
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
		private static ProfileServiceObject? _service;

		/// <summary>
		/// Gets or sets the Service instance.
		/// </summary>
		internal static ProfileServiceObject Service
		{
			get
			{
				if (_service == null)
				{
					throw new NotInitializedException("ProfileServiceObject has not been set!");
				}
				return _service;
			}
			set
			{
				if (_service != null)
				{
					throw new InitializationException("ProfileServiceObject has already been set!");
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
			ProfileServiceObject profileService = new ProfileServiceObject(new ProfileServiceConfig(), args);
			profileService.StartHost();
		}

		#endregion

	}
}