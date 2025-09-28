//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Tools.WF.FileExplorer.Controls;
using Purrleo.Tools.WF.FileExplorer.Controls.FileEditor;
using Purrleo.Tools.WF.FileExplorer.Prompts;
using Purrleo.Tools.WF.FileExplorer.ViewModels;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System;

namespace Purrleo.Tools.WF.FileExplorer
{
	/// <summary>
	/// Implements main form functionality.
	/// </summary>
	public partial class MainWindow : Form, IFileEditorContainer
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the MainWindow class.
		/// </summary>
		public MainWindow()
		{
			InitializeComponent();
			FileEditors = new Dictionary<IFileEditor, TabPage>();
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the CurrentrFileEditor.
		/// </summary>
		public IFileEditor? CurrentFileEditor
		{
			get
			{
				return FileEditors
					.Where(x => x.Value == FileEditorTabControl.SelectedTab)
					.Select(x => x.Key)
					.FirstOrDefault();
			}
		}

		/// <summary>
		/// Gets or sets the FileEditors.
		/// </summary>
		public Dictionary<IFileEditor, TabPage> FileEditors { get; private set; }

		#endregion

		#region methods

		/// <summary>
		/// Add a FileEditor to the container.
		/// </summary>
		/// <param name="fileEditor">FileEditor to add</param>
		public void AddEditor(IFileEditor fileEditor)
		{
			TabPage tabPage = new TabPage();
			tabPage.Controls.Add((Control)fileEditor);
			FileEditorTabControl.TabPages.Add(tabPage);
			FileEditors.Add(fileEditor, tabPage);
			((Control)fileEditor).Dock = DockStyle.Fill;
		}

		/// <summary>
		/// Initialize the file dialogs.
		/// </summary>
		private void InitializeDialogs()
		{
			OpenEditorFileDialog.Filter = "Purrleo Message (*.plm)|*.plm";
			OpenEditorFileDialog.Title = "Open File";
		}

		/// <summary>
		/// Create a new File.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void NewFile(object? sender, EventArgs e)
		{	
			using (NewFileSelectionPrompt newFileSelection = new NewFileSelectionPrompt())
			{
				if (newFileSelection.ShowDialog() == DialogResult.OK)
				{
					switch (newFileSelection.FileEditorType)
					{
						case Models.FileEditorType.PLMEditor:
							AddEditor(new PLMEditor(this, new PLMViewModel()));
							break;
						default: throw new NotImplementedException();
					}
				}
			}
		}

		/// <summary>
		/// Open a File.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void OpenFile(object? sender, EventArgs e)
		{
			if (OpenEditorFileDialog.ShowDialog() == DialogResult.OK)
			{
				switch (Path.GetExtension(OpenEditorFileDialog.FileName))
				{
					case ".plm":
						AddEditor(new PLMEditor(this, new PLMViewModel(OpenEditorFileDialog.FileName)));
						break;
					default: throw new NotImplementedException();
				}
			}
		}

		/// <summary>
		/// Remove a FileEditor from the container.
		/// </summary>
		/// <param name="fileEditor">FileEditor to remove</param>
		public void RemoveEditor(IFileEditor fileEditor)
		{
			TabPage tabPage = FileEditors[fileEditor];
			FileEditorTabControl.TabPages.Remove(tabPage);
		}

		/// <summary>
		/// Save the current file.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void SaveFile(object? sender, EventArgs e)
		{
			CurrentFileEditor?.Save(sender, e);
		}

		/// <summary>
		/// Save the current file as.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void SaveFileAs(object? sender, EventArgs e)
		{
			CurrentFileEditor?.SaveAs(sender, e);
		}

		/// <summary>
		/// Send a web request.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void WebRequest(object? sender, EventArgs e)
		{
			using (WebRequestPrompt webRequestPrompt = new WebRequestPrompt(CurrentFileEditor))
			{
				webRequestPrompt.ShowDialog();
			}
		}

		#endregion

	}
}