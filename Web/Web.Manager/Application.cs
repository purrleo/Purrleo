//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Web.Manager
{
	/// <summary>
	/// Implements static access properties for the application.
	/// </summary>
	public static class Application
	{

		#region contructors

		/// <summary>
		/// Initializes the Application class.
		/// </summary>
		static Application()
		{
			WebManagerObject = new WebManagerObject(new WebManagerConfig());
		}

		#endregion

		#region members

		/// <summary>
		/// WebServiceManger instance.
		/// </summary>
		public static WebManagerObject WebManagerObject { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Called by the framework to start application.
		/// </summary>
		/// <param name="args">Command line arguments</param>
		[STAThread]
		static void Main(string[] args)
		{
			WebManagerObject.Initialize();
			WebManagerObject.Run(args);
		}

		#endregion

	}
}