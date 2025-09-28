//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Windows.Forms;
using System;

namespace Purrleo.Tools.WF.FileExplorer.Controls
{
	/// <summary>
	/// Implements string editor functionality.
	/// </summary>
	public partial class StringEditorPrompt : Form
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the StringEditorPrompt class.
		/// </summary>
		/// <param name="originalText">Original Text</param>
		public StringEditorPrompt(string originalText, string caption = "Edit")
		{
			InitializeComponent();
			CaptionLabel.Text = caption;
			StringEditorRichTextBox.Text = originalText;
			EditedText = originalText;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the EditedText.
		/// </summary>
		public string EditedText { get; private set; }

		#endregion

		#region methods

		/// <summary>
		/// Submit the editor operation.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void OkEditButtonClicked(object? sender, EventArgs e)
		{
			EditedText = StringEditorRichTextBox.Text;
			DialogResult = DialogResult.OK;
			Close();
		}

		/// <summary>
		/// Cancel the editor operation.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void CancelEditButtonClicked(object? sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
			Close();
		}

		/// <summary>
		/// Cancel the editor operation.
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
