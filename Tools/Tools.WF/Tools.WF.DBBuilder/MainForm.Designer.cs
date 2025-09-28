//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.DBBuilder
{
	partial class MainForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			UsernameTextbox = new TextBox();
			AddressTextbox = new TextBox();
			PasswordTextbox = new TextBox();
			AddressLabel = new Label();
			UsernameLabel = new Label();
			PasswordLabel = new Label();
			SchemaTextbox = new TextBox();
			SchemaLabel = new Label();
			PortLabel = new Label();
			PortNumericUpDown = new NumericUpDown();
			ExecuteButton = new Button();
			ConnectionPanel = new Panel();
			ResetSchemaCheckbox = new CheckBox();
			FilePanel = new Panel();
			ScriptCollectionDisplay = new FlowLayoutPanel();
			ClearScriptsButton = new Button();
			AddScriptButton = new Button();
			ScriptsLabel = new Label();
			AddScriptFolderButton = new Button();
			OpenScriptDialog = new OpenFileDialog();
			OpenScriptFolderDialog = new FolderBrowserDialog();
			((System.ComponentModel.ISupportInitialize)PortNumericUpDown).BeginInit();
			ConnectionPanel.SuspendLayout();
			FilePanel.SuspendLayout();
			SuspendLayout();
			// 
			// UsernameTextbox
			// 
			UsernameTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			UsernameTextbox.BackColor = SystemColors.ControlLightLight;
			UsernameTextbox.Location = new Point(10, 72);
			UsernameTextbox.Name = "UsernameTextbox";
			UsernameTextbox.Size = new Size(258, 23);
			UsernameTextbox.TabIndex = 1;
			UsernameTextbox.Text = "purruser";
			// 
			// AddressTextbox
			// 
			AddressTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			AddressTextbox.BackColor = SystemColors.ControlLightLight;
			AddressTextbox.Font = new Font("Segoe UI", 9F);
			AddressTextbox.Location = new Point(10, 28);
			AddressTextbox.Name = "AddressTextbox";
			AddressTextbox.Size = new Size(258, 23);
			AddressTextbox.TabIndex = 2;
			// 
			// PasswordTextbox
			// 
			PasswordTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			PasswordTextbox.BackColor = SystemColors.ControlLightLight;
			PasswordTextbox.Font = new Font("Segoe UI", 9F);
			PasswordTextbox.Location = new Point(10, 116);
			PasswordTextbox.Name = "PasswordTextbox";
			PasswordTextbox.PasswordChar = '*';
			PasswordTextbox.Size = new Size(258, 23);
			PasswordTextbox.TabIndex = 3;
			// 
			// AddressLabel
			// 
			AddressLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			AddressLabel.AutoSize = true;
			AddressLabel.Location = new Point(10, 10);
			AddressLabel.Name = "AddressLabel";
			AddressLabel.Size = new Size(49, 15);
			AddressLabel.TabIndex = 4;
			AddressLabel.Text = "Address";
			// 
			// UsernameLabel
			// 
			UsernameLabel.AutoSize = true;
			UsernameLabel.Location = new Point(10, 54);
			UsernameLabel.Name = "UsernameLabel";
			UsernameLabel.Size = new Size(60, 15);
			UsernameLabel.TabIndex = 5;
			UsernameLabel.Text = "Username";
			// 
			// PasswordLabel
			// 
			PasswordLabel.AutoSize = true;
			PasswordLabel.Location = new Point(10, 98);
			PasswordLabel.Name = "PasswordLabel";
			PasswordLabel.Size = new Size(57, 15);
			PasswordLabel.TabIndex = 6;
			PasswordLabel.Text = "Password";
			// 
			// SchemaTextbox
			// 
			SchemaTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			SchemaTextbox.BackColor = SystemColors.ControlLightLight;
			SchemaTextbox.Location = new Point(10, 160);
			SchemaTextbox.Name = "SchemaTextbox";
			SchemaTextbox.Size = new Size(258, 23);
			SchemaTextbox.TabIndex = 7;
			SchemaTextbox.Text = "purrleo";
			// 
			// SchemaLabel
			// 
			SchemaLabel.AutoSize = true;
			SchemaLabel.Location = new Point(10, 142);
			SchemaLabel.Name = "SchemaLabel";
			SchemaLabel.Size = new Size(49, 15);
			SchemaLabel.TabIndex = 8;
			SchemaLabel.Text = "Schema";
			// 
			// PortLabel
			// 
			PortLabel.AutoSize = true;
			PortLabel.Location = new Point(10, 186);
			PortLabel.Name = "PortLabel";
			PortLabel.Size = new Size(29, 15);
			PortLabel.TabIndex = 9;
			PortLabel.Text = "Port";
			// 
			// PortNumericUpDown
			// 
			PortNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			PortNumericUpDown.Location = new Point(10, 204);
			PortNumericUpDown.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
			PortNumericUpDown.Name = "PortNumericUpDown";
			PortNumericUpDown.Size = new Size(258, 23);
			PortNumericUpDown.TabIndex = 10;
			PortNumericUpDown.Value = new decimal(new int[] { 3306, 0, 0, 0 });
			// 
			// ExecuteButton
			// 
			ExecuteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			ExecuteButton.Location = new Point(193, 233);
			ExecuteButton.Name = "ExecuteButton";
			ExecuteButton.Size = new Size(75, 23);
			ExecuteButton.TabIndex = 11;
			ExecuteButton.Text = "Execute";
			ExecuteButton.UseVisualStyleBackColor = true;
			ExecuteButton.Click += ExecuteClicked;
			// 
			// ConnectionPanel
			// 
			ConnectionPanel.AutoScroll = true;
			ConnectionPanel.BackColor = SystemColors.Menu;
			ConnectionPanel.Controls.Add(ResetSchemaCheckbox);
			ConnectionPanel.Controls.Add(ExecuteButton);
			ConnectionPanel.Controls.Add(UsernameTextbox);
			ConnectionPanel.Controls.Add(PortNumericUpDown);
			ConnectionPanel.Controls.Add(PortLabel);
			ConnectionPanel.Controls.Add(UsernameLabel);
			ConnectionPanel.Controls.Add(AddressLabel);
			ConnectionPanel.Controls.Add(SchemaTextbox);
			ConnectionPanel.Controls.Add(AddressTextbox);
			ConnectionPanel.Controls.Add(SchemaLabel);
			ConnectionPanel.Controls.Add(PasswordLabel);
			ConnectionPanel.Controls.Add(PasswordTextbox);
			ConnectionPanel.Dock = DockStyle.Left;
			ConnectionPanel.Location = new Point(0, 0);
			ConnectionPanel.Margin = new Padding(0);
			ConnectionPanel.Name = "ConnectionPanel";
			ConnectionPanel.Padding = new Padding(10);
			ConnectionPanel.Size = new Size(278, 561);
			ConnectionPanel.TabIndex = 14;
			// 
			// ResetSchemaCheckbox
			// 
			ResetSchemaCheckbox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			ResetSchemaCheckbox.AutoSize = true;
			ResetSchemaCheckbox.Location = new Point(10, 236);
			ResetSchemaCheckbox.Margin = new Padding(0);
			ResetSchemaCheckbox.Name = "ResetSchemaCheckbox";
			ResetSchemaCheckbox.Size = new Size(99, 19);
			ResetSchemaCheckbox.TabIndex = 13;
			ResetSchemaCheckbox.Text = "Reset Schema";
			ResetSchemaCheckbox.UseVisualStyleBackColor = true;
			// 
			// FilePanel
			// 
			FilePanel.AutoScroll = true;
			FilePanel.BackColor = SystemColors.ControlLight;
			FilePanel.Controls.Add(ScriptCollectionDisplay);
			FilePanel.Controls.Add(ClearScriptsButton);
			FilePanel.Controls.Add(AddScriptButton);
			FilePanel.Controls.Add(ScriptsLabel);
			FilePanel.Controls.Add(AddScriptFolderButton);
			FilePanel.Dock = DockStyle.Fill;
			FilePanel.Location = new Point(278, 0);
			FilePanel.Margin = new Padding(0);
			FilePanel.Name = "FilePanel";
			FilePanel.Padding = new Padding(10, 10, 10, 50);
			FilePanel.Size = new Size(706, 561);
			FilePanel.TabIndex = 15;
			// 
			// ScriptCollectionDisplay
			// 
			ScriptCollectionDisplay.AllowDrop = true;
			ScriptCollectionDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			ScriptCollectionDisplay.AutoScroll = true;
			ScriptCollectionDisplay.BackColor = SystemColors.Window;
			ScriptCollectionDisplay.FlowDirection = FlowDirection.TopDown;
			ScriptCollectionDisplay.Location = new Point(10, 28);
			ScriptCollectionDisplay.Margin = new Padding(0);
			ScriptCollectionDisplay.Name = "ScriptCollectionDisplay";
			ScriptCollectionDisplay.Size = new Size(686, 498);
			ScriptCollectionDisplay.TabIndex = 10;
			ScriptCollectionDisplay.WrapContents = false;
			ScriptCollectionDisplay.DragDrop += CollectionDragDrop;
			ScriptCollectionDisplay.DragEnter += CollectionDragEnter;
			ScriptCollectionDisplay.Resize += ScriptCollectionSizeChanged;
			// 
			// ClearScriptsButton
			// 
			ClearScriptsButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			ClearScriptsButton.Location = new Point(471, 529);
			ClearScriptsButton.Margin = new Padding(0);
			ClearScriptsButton.Name = "ClearScriptsButton";
			ClearScriptsButton.Size = new Size(75, 23);
			ClearScriptsButton.TabIndex = 7;
			ClearScriptsButton.Text = "Clear";
			ClearScriptsButton.UseVisualStyleBackColor = true;
			ClearScriptsButton.Click += ClearScripts;
			// 
			// AddScriptButton
			// 
			AddScriptButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			AddScriptButton.Location = new Point(546, 529);
			AddScriptButton.Margin = new Padding(0);
			AddScriptButton.Name = "AddScriptButton";
			AddScriptButton.Size = new Size(75, 23);
			AddScriptButton.TabIndex = 6;
			AddScriptButton.Text = "Add Script";
			AddScriptButton.UseVisualStyleBackColor = true;
			AddScriptButton.Click += AddScript;
			// 
			// ScriptsLabel
			// 
			ScriptsLabel.AutoSize = true;
			ScriptsLabel.Location = new Point(10, 10);
			ScriptsLabel.Margin = new Padding(0);
			ScriptsLabel.Name = "ScriptsLabel";
			ScriptsLabel.Size = new Size(42, 15);
			ScriptsLabel.TabIndex = 2;
			ScriptsLabel.Text = "Scripts";
			// 
			// AddScriptFolderButton
			// 
			AddScriptFolderButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			AddScriptFolderButton.Location = new Point(621, 529);
			AddScriptFolderButton.Margin = new Padding(0);
			AddScriptFolderButton.Name = "AddScriptFolderButton";
			AddScriptFolderButton.Size = new Size(75, 23);
			AddScriptFolderButton.TabIndex = 8;
			AddScriptFolderButton.Text = "Add Folder";
			AddScriptFolderButton.UseVisualStyleBackColor = true;
			AddScriptFolderButton.Click += AddScriptFolder;
			// 
			// OpenScriptDialog
			// 
			OpenScriptDialog.FileName = "OpenScriptDialog";
			OpenScriptDialog.Filter = "SQL files (*.sql)|*.sql|All files (*.*)|*.*";
			OpenScriptDialog.Multiselect = true;
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Window;
			ClientSize = new Size(984, 561);
			Controls.Add(FilePanel);
			Controls.Add(ConnectionPanel);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "MainForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "DB Builder";
			((System.ComponentModel.ISupportInitialize)PortNumericUpDown).EndInit();
			ConnectionPanel.ResumeLayout(false);
			ConnectionPanel.PerformLayout();
			FilePanel.ResumeLayout(false);
			FilePanel.PerformLayout();
			ResumeLayout(false);
		}

		#endregion
		private TextBox UsernameTextbox;
		private TextBox AddressTextbox;
		private TextBox PasswordTextbox;
		private Label AddressLabel;
		private Label UsernameLabel;
		private Label PasswordLabel;
		private TextBox SchemaTextbox;
		private Label SchemaLabel;
		private Label PortLabel;
		private NumericUpDown PortNumericUpDown;
		private Button ExecuteButton;
		private Panel ConnectionPanel;
		private Panel FilePanel;
		private Label ScriptsLabel;
		private Button ClearScriptsButton;
		private Button AddScriptButton;
		private OpenFileDialog OpenScriptDialog;
		private CheckBox ResetSchemaCheckbox;
		private Button AddScriptFolderButton;
		private FolderBrowserDialog OpenScriptFolderDialog;
		private FlowLayoutPanel ScriptCollectionDisplay;
	}
}