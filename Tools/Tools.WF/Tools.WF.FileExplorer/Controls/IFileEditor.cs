//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Tools.WF.FileExplorer.ViewModels;
using System;

namespace Purrleo.Tools.WF.FileExplorer.Controls
{
	/// <summary>
	/// Defines file editor functionality.
	/// </summary>
	public interface IFileEditor
	{

		#region members

		/// <summary>
		/// Gets the FileEditorContainer.
		/// </summary>
		public IFileEditorContainer FileEditorContainer { get; }

		/// <summary>
		/// Gets or sets the FileIndex.
		/// </summary>
		int FileIndex { get; set; }

		/// <summary>
		/// Gets the ViewModel as generic <see cref="ViewModels.FileViewModel"/>.
		/// </summary>
		FileViewModel FileViewModel { get; }

		#endregion

		#region methods

		/// <summary>
		/// Closes the editor.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		/// <returns>Operation success state</returns>
		void Close(object? sender, EventArgs e);

		/// <summary>
		/// Saves changes made in the editor.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		/// <returns>Operation success state</returns>
		bool Save(object? sender, EventArgs e);

		/// <summary>
		/// Save the file as.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		/// <returns>Operation success state</returns>
		bool SaveAs(object? sender, EventArgs e);

		#endregion

	}
}