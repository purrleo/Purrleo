//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Tools.WF.FileExplorer.Models;
using System.Windows.Forms;
using System;

namespace Purrleo.Tools.WF.FileExplorer.Prompts
{
	/// <summary>
	/// Implements file type selection functionality.
	/// </summary>
	public partial class NewFileSelectionPrompt : Form
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the NewFileSelectionPrompt class.
		/// </summary>
		public NewFileSelectionPrompt()
		{
			InitializeComponent();
			if (!DesignMode)
			{
				InitializeDataBindings();
			}
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the FileEditorType.
		/// </summary>
		public FileEditorType FileEditorType { get; private set; }

		#endregion

		#region methods

		/// <summary>
		/// Initialize the bindable control properties.
		/// </summary>
		private void InitializeDataBindings()
		{
			FileTypeComboBox.DataSource = Enum.GetValues(typeof(FileEditorType));
			FileTypeComboBox.DataBindings.Add("SelectedItem", this, "FileEditorType", true, DataSourceUpdateMode.OnPropertyChanged);
		}

		/// <summary>
		/// Submit the selection operation.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void OkActionButtonClicked(object? sender, EventArgs e)
		{
			DialogResult = DialogResult.OK;
			Close();
		}

		/// <summary>
		/// Cancel the selection operation.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void CancelActionButtonClicked(object? sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}

		/// <summary>
		/// Cancel the selection operation.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void OnClose(object? sender, FormClosingEventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}

		#endregion

	}
}
