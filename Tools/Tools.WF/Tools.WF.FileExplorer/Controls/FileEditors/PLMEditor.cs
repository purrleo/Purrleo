//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Tools.WF.FileExplorer.ViewModels;
using Purrleo.Files.Message;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System;
using ContentType = Purrleo.Files.Message.FileHandler.ContentType;

namespace Purrleo.Tools.WF.FileExplorer.Controls.FileEditor
{
	/// <summary>
	/// Implements the PLMEditor control functionality.
	/// </summary>
	public partial class PLMEditor : UserControl, IFileEditor
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the PLMEditor class.
		/// </summary>
		/// <param name="viewModel">PLMViewModel</param>
		public PLMEditor(IFileEditorContainer fileEditorContainer, PLMViewModel viewModel)
		{
			InitializeComponent();
			FileEditorContainer = fileEditorContainer;
			ViewModel = viewModel;
			if (!DesignMode)
			{
				InitializeDataBindings();
			}
			InitializeDialogs();
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the FileEditorContainer.
		/// </summary>
		public IFileEditorContainer FileEditorContainer { get; }

		/// <summary>
		/// Gets or sets the FileIndex.
		/// </summary>
		public int FileIndex { get; set; }

		/// <summary>
		/// Gets the ViewModel as generic FileViewModel.
		/// </summary>
		public FileViewModel FileViewModel
		{
			get
			{
				return ViewModel;
			}
		}

		/// <summary>
		/// Gets the ViewModel.
		/// </summary>
		private PLMViewModel ViewModel { get; }

		#endregion

		#region methods

		/// <summary>
		/// Close the editor.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		public void Close(object? sender, EventArgs e)
		{
			if (ViewModel.Changed)
			{
				DialogResult closeUnsavedResult = MessageBox.Show($"Close file '{Path.GetFileName(ViewModel.Name)}' without saving?", "Unsaved Changes", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
				if (closeUnsavedResult != DialogResult.Yes)
				{
					return;
				}
			}
			FileEditorContainer.RemoveEditor(this);
		}

		/// <summary>
		/// Edit the files header.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void EditHeader(object? sender, EventArgs e)
		{
			using (StringEditorPrompt stringEditorPrompt = new StringEditorPrompt(ViewModel.Header.ToString()))
			{
				DialogResult result = stringEditorPrompt.ShowDialog();
				if (result == DialogResult.OK)
				{
					string editedText = stringEditorPrompt.EditedText;
					try
					{
						JObject editedHeader = JObject.Parse(editedText);
						if (!FileHandler.ValidateHeader(editedHeader))
						{
							MessageBox.Show($"Edited header could not be validated!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
							return;
						}
						ViewModel.Header = editedHeader;
					}
					catch
					{
						MessageBox.Show($"Edited header is not in json format!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
			}
		}

		/// <summary>
		/// Export the file body.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void ExportBody(object? sender, EventArgs e)
		{
			if (ExportBodyDialog.ShowDialog() == DialogResult.OK)
			{
				string filePath = ExportBodyDialog.FileName;
				try
				{
					File.WriteAllBytes(filePath, ViewModel.RawContent.ToArray());
					MessageBox.Show("Body export successfull!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"An error occurred while exporting body: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		/// <summary>
		/// Handle filetype change.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void FileTypeChanged(object? sender, EventArgs e)
		{
			ViewModel.FileType = (ContentType?)FileTypeComboBox.SelectedItem;
			Debug.WriteLine(ViewModel.FileType.ToString());
		}

		/// <summary>
		/// Import the file body.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void ImportBody(object? sender, EventArgs e)
		{
			if (ImportBodyDialog.ShowDialog() == DialogResult.OK)
			{
				string filePath = ImportBodyDialog.FileName;
				try
				{
					ViewModel.RawContent = File.ReadAllBytes(filePath);
					MessageBox.Show("Body import successfull!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
				}
				catch (Exception ex)
				{
					MessageBox.Show($"An error occurred while importing body: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		/// <summary>
		/// Initialize the bindable control properties.
		/// </summary>
		private void InitializeDataBindings()
		{
			FileTypeComboBox.DataSource = Enum.GetValues(typeof(ContentType));
			FilePathTextBox.DataBindings.Add("Text", ViewModel, "Path", true, DataSourceUpdateMode.OnPropertyChanged);
			CreatedDateTimePicker.DataBindings.Add("Value", ViewModel, "Created", true, DataSourceUpdateMode.OnPropertyChanged);
			ContentRichTextBox.DataBindings.Add("Text", ViewModel, "Content", true, DataSourceUpdateMode.OnPropertyChanged);
			ContentRichTextBox.DataBindings.Add("ReadOnly", ViewModel, "ContentReadOnly", true, DataSourceUpdateMode.OnPropertyChanged);
		}

		/// <summary>
		/// Initialize the file dialogs.
		/// </summary>
		private void InitializeDialogs()
		{
			SaveAsDialog.Filter = "Purrleo Message (*.plm)|*.plm";
			SaveAsDialog.Title = "Save As";
			ExportBodyDialog.Filter = "All files (*.*)|*.*";
			ExportBodyDialog.Title = "Export File Body";
			ImportBodyDialog.Filter = "All files (*.*)|*.*";
			ImportBodyDialog.Title = "Import File Body";
		}

		/// <summary>
		/// Save the file.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		public bool Save(object? sender, EventArgs e)
		{
			if (ViewModel.Path == null)
			{
				return SaveAs(sender, e);
			}
			try
			{
				File.WriteAllBytes(ViewModel.Path, ViewModel.PLM.Raw.ToArray());
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Failed to save file! {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return false;
			}
			ViewModel.Changed = false;
			return true;
		}

		/// <summary>
		/// Save the file as.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		public bool SaveAs(object? sender, EventArgs e)
		{
			if (SaveAsDialog.ShowDialog() == DialogResult.OK)
			{
				string filePath = SaveAsDialog.FileName;
				try
				{
					File.WriteAllBytes(filePath, ViewModel.PLM.Raw.ToArray());
				}
				catch (Exception ex)
				{
					MessageBox.Show($"Faile to save file! {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return false;
				}
				ViewModel.Path = filePath;
				ViewModel.Changed = false;
				ViewModel.OnPropertyChangedForAll();
				return true;
			}
			return false;
		}

		#endregion

	}
}
