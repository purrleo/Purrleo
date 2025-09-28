//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Tools.WF.DBBuilder
{
	/// <summary>
	/// Implements static Application functionality.
	/// </summary>
	internal static class Application
	{

		#region members

		/// <summary>
		/// Gets or sets the DBBuilderObject instance.
		/// </summary>
		internal static DBBuilderObject? DBBuilderObject { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Called by the framework to start application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			DBBuilderObject = new DBBuilderObject(new DBBuilderConfig());
			DBBuilderObject.Run();
		}

		#endregion

	}
}