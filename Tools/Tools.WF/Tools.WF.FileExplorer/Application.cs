//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Tools.WF.FileExplorer
{
	/// <summary>
	/// Implements static Application functionality.
	/// </summary>
	internal class Application
	{

		#region members

		/// <summary>
		/// Gets or sets the FileExplorerObject instance.
		/// </summary>
		internal static FileExplorerObject? FileExplorerObject { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Called by the framework to start application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			FileExplorerObject = new FileExplorerObject(new FileExplorerConfig());
			FileExplorerObject.Run();
		}

		#endregion

	}
}