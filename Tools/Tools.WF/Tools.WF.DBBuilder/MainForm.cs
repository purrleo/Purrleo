//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;
using Purrleo.Tools.WF.DBBuilder.Controls;
using Purrleo.Tools.WF.DBBuilder.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System;

namespace Purrleo.Tools.WF.DBBuilder
{
	/// <summary>
	/// Implements the MainForm view functionality.
	/// </summary>
	public partial class MainForm : Form
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the MainForm class.
		/// </summary>
		public MainForm()
		{
			InitializeComponent();
			ScriptRemovedHandler += ScriptRemoved;
			SortingChangedHandler += SortingChanged;
		}

		#endregion

		#region members

		/// <summary>
		/// EventHandler to be invoked on the Sorting Number change of a script.
		/// </summary>
		public EventHandler SortingChangedHandler { get; }

		/// <summary>
		/// EventHandler to be invoked on a Script being removed.
		/// </summary>
		public EventHandler ScriptRemovedHandler { get; }

		#endregion

		#region methods

		/// <summary>
		/// Add a single script to the collection using the OpenFileDialog.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void AddScript(object sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				if (OpenScriptDialog.ShowDialog() == DialogResult.OK)
				{
					Script? script = Script.FromFile(OpenScriptDialog.FileName);
					Application.DBBuilderObject.ScriptCollection.Add(script);
					BuildScriptList(this, e);
				}
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		/// <summary>
		/// Add all .sql files from a folder to the collection using the OpenFolderDialog.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void AddScriptFolder(object sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				if (OpenScriptFolderDialog.ShowDialog() == DialogResult.OK)
				{
					List<Script> scripts = Script.FromDirectory(OpenScriptFolderDialog.SelectedPath).ToList();
					Application.DBBuilderObject.ScriptCollection.Add(scripts);
					BuildScriptList(this, e);
				}
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		/// <summary>
		/// Build the list of script models.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void BuildScriptList(object sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				ScriptCollectionDisplay.Controls.Clear();
				foreach (Script script in Application.DBBuilderObject.ScriptCollection.Scripts)
				{
					ScriptDisplay scriptDisplay = new ScriptDisplay(script, SortingChangedHandler, ScriptRemovedHandler);
					scriptDisplay.Width = ScriptCollectionDisplay.ClientSize.Width - ScriptCollectionDisplay.Margin.Horizontal;
					ScriptCollectionDisplay.Controls.Add(scriptDisplay);
				}
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		/// <summary>
		/// Clear the collection.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void ClearScripts(object sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				Application.DBBuilderObject.ScriptCollection.Clear();
				BuildScriptList(this, e);
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		/// <summary>
		/// Handle files and folders dropped over the list view.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void CollectionDragDrop(object sender, DragEventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				if (e.Data != null)
				{
					if (e.Data.GetDataPresent(DataFormats.FileDrop))
					{
						string[]? paths = (string[]?)e.Data.GetData(DataFormats.FileDrop);
						if (paths != null && paths.Length > 0)
						{
							List<Script> scripts = new List<Script>();
							foreach (string path in paths)
							{
								if (File.Exists(path) && Path.GetExtension(path) == Script.ScriptExtension)
								{
									scripts.Add(Script.FromFile(path));
								}
								else if (Directory.Exists(path))
								{
									scripts.AddRange(Script.FromDirectory(path));
								}
							}
							Application.DBBuilderObject.ScriptCollection.Add(scripts);
							BuildScriptList(this, e);
						}
					}
				}
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		/// <summary>
		/// Handle files and folders dragged over the list view.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void CollectionDragEnter(object sender, DragEventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				if (e.Data != null)
				{
					if (e.Data.GetDataPresent(DataFormats.FileDrop))
					{
						string[]? paths = (string[]?)e.Data.GetData(DataFormats.FileDrop);
						if (paths != null && paths.Length > 0)
						{
							foreach (string path in paths)
							{
								if (File.Exists(path) && Path.GetExtension(path) != Script.ScriptExtension)
								{
									e.Effect = DragDropEffects.None;
									return;
								}
							}
						}
						e.Effect = DragDropEffects.Copy;
						return;
					}
				}
				e.Effect = DragDropEffects.None;
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		/// <summary>
		/// Call on click of the execute button.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void ExecuteClicked(object sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				Connection connection = new Connection
				(
					AddressTextbox.Text,
					UsernameTextbox.Text,
					PasswordTextbox.Text,
					SchemaTextbox.Text,
					(int)PortNumericUpDown.Value,
					ResetSchemaCheckbox.Checked
				);
				if (connection.Valid)
				{
					Application.DBBuilderObject.Connection = connection;
					ExecutionForm executionForm = new ExecutionForm();
					executionForm.ShowDialog(this);
				}
				else
				{
					MessageBox.Show("Please enter a valid connection configuration!", "Connection Invalid", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		/// <summary>
		/// Called when the rendered size of the list view changes.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void ScriptCollectionSizeChanged(object sender, EventArgs e)
		{
			foreach (Control control in ScriptCollectionDisplay.Controls)
			{
				control.Width = ScriptCollectionDisplay.ClientSize.Width - ScriptCollectionDisplay.Margin.Horizontal;
			}
		}

		/// <summary>
		/// Called when one of the rendered script displays is removed.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void ScriptRemoved(object? sender, EventArgs e)
		{
			BuildScriptList(this, e);
		}

		/// <summary>
		/// Called when one of the rendered script displays Sorting Number has changed.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void SortingChanged(object? sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				Application.DBBuilderObject.ScriptCollection.Reorder();
				BuildScriptList(this, e);
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		#endregion

	}
}