//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;

namespace Purrleo.Web.Website
{
	/// <summary>
	/// Implements static access properties for the application.
	/// </summary>
	internal static class Application
	{

		#region members

		/// <summary>
		/// WebsiteObject instance
		/// </summary>
		private static WebsiteObject? _websiteObject;

		/// <summary>
		/// Gets or sets the WebsiteObject instance.
		/// </summary>
		internal static WebsiteObject WebsiteObject
		{
			get
			{
				if (_websiteObject == null)
				{
					throw new NotInitializedException("WebsiteObject has not been set!");
				}
				return _websiteObject;
			}
			set
			{
				if (_websiteObject != null)
				{
					throw new InitializationException("WebsiteObject has already been set!");
				}
				_websiteObject = value;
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
			WebsiteObject websiteObject = new WebsiteObject(new WebsiteConfig());
			websiteObject.StartHost();
		}

		#endregion

	}
}