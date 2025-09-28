//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Tools.WF.FileExplorer.Controls;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.FileExplorer
{
	/// <summary>
	/// Defines file editor container functionality.
	/// </summary>
	public interface IFileEditorContainer
	{

		#region members

		/// <summary>
		/// Gets the FileEditors.
		/// </summary>
		Dictionary<IFileEditor, TabPage> FileEditors { get; }

		#endregion

		#region methods

		/// <summary>
		/// Add a FileEditor to the container.
		/// </summary>
		/// <param name="fileEditor">FileEditor to add</param>
		void AddEditor(IFileEditor fileEditor);

		/// <summary>
		/// Remove a FileEditor from the container.
		/// </summary>
		/// <param name="fileEditor">FileEditor to remove</param>
		void RemoveEditor(IFileEditor fileEditor);

		#endregion

	}
}
