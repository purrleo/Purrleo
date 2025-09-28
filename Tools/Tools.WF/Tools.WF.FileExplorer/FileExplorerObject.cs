//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App;

namespace Purrleo.Tools.WF.FileExplorer
{
    public sealed class FileExplorerObject : AppObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the FileExplorerObject class.
		/// </summary>
		public FileExplorerObject(FileExplorerConfig config) : base(config) { }

		#endregion

		#region app methods

		/// <summary>
		/// Run the Windows Forms application.
		/// </summary>
		public void Run()
		{
			ApplicationConfiguration.Initialize();
			System.Windows.Forms.Application.EnableVisualStyles();
			System.Windows.Forms.Application.Run(new MainWindow());
		}

		#endregion

	}
}