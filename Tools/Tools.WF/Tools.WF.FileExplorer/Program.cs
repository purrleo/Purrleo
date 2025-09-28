//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Tools.WF.FileExplorer
{
	/// <summary>
	/// Application entry point.
	/// </summary>
	public static class Program
	{

		#region constructors

		/// <summary>
		/// Called by the framework to start application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.FileExplorerObject = new FileExplorerObject(new FileExplorerConfig());
			Application.FileExplorerObject.Run();
		}

		#endregion

	}
}