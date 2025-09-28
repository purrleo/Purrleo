//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.FileExplorer.Controls.FileEditor
{
	/// <summary>
	/// Implements the PLMEditor control functionality.
	/// </summary>
	partial class PLMEditor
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

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PLMEditor));
			ImportBodyButton = new Button();
			ExportBodyButton = new Button();
			ActionsGroupBox = new GroupBox();
			EditHeaderButton = new Button();
			CreatedDateTimePicker = new DateTimePicker();
			CreatedLabel = new Label();
			FileTypeComboBox = new ComboBox();
			FileTypeLabel = new Label();
			HeaderGroupBox = new GroupBox();
			FileManagerPanel = new Panel();
			FilePathTextBox = new TextBox();
			CloseEditorButton = new Button();
			ContentRichTextBox = new RichTextBox();
			ImportBodyDialog = new OpenFileDialog();
			ExportBodyDialog = new SaveFileDialog();
			SaveAsDialog = new SaveFileDialog();
			ActionsGroupBox.SuspendLayout();
			HeaderGroupBox.SuspendLayout();
			FileManagerPanel.SuspendLayout();
			SuspendLayout();
			// 
			// ImportBodyButton
			// 
			ImportBodyButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			ImportBodyButton.Location = new Point(0, 53);
			ImportBodyButton.Name = "ImportBodyButton";
			ImportBodyButton.Size = new Size(194, 25);
			ImportBodyButton.TabIndex = 3;
			ImportBodyButton.Text = "Import Body";
			ImportBodyButton.UseVisualStyleBackColor = true;
			ImportBodyButton.Click += ImportBody;
			// 
			// ExportBodyButton
			// 
			ExportBodyButton.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			ExportBodyButton.Location = new Point(0, 22);
			ExportBodyButton.Name = "ExportBodyButton";
			ExportBodyButton.Size = new Size(194, 25);
			ExportBodyButton.TabIndex = 2;
			ExportBodyButton.Text = "Export Body";
			ExportBodyButton.UseVisualStyleBackColor = true;
			ExportBodyButton.Click += ExportBody;
			// 
			// ActionsGroupBox
			// 
			ActionsGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			ActionsGroupBox.Controls.Add(ImportBodyButton);
			ActionsGroupBox.Controls.Add(ExportBodyButton);
			ActionsGroupBox.Location = new Point(3, 189);
			ActionsGroupBox.Name = "ActionsGroupBox";
			ActionsGroupBox.Size = new Size(194, 100);
			ActionsGroupBox.TabIndex = 1;
			ActionsGroupBox.TabStop = false;
			ActionsGroupBox.Text = "Actions";
			// 
			// EditHeaderButton
			// 
			EditHeaderButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			EditHeaderButton.Location = new Point(117, 121);
			EditHeaderButton.Name = "EditHeaderButton";
			EditHeaderButton.Size = new Size(71, 23);
			EditHeaderButton.TabIndex = 4;
			EditHeaderButton.Text = "Edit";
			EditHeaderButton.UseVisualStyleBackColor = true;
			EditHeaderButton.Click += EditHeader;
			// 
			// CreatedDateTimePicker
			// 
			CreatedDateTimePicker.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			CreatedDateTimePicker.CustomFormat = "dd.MM.yyyy HH:mm:ss";
			CreatedDateTimePicker.Format = DateTimePickerFormat.Custom;
			CreatedDateTimePicker.Location = new Point(6, 81);
			CreatedDateTimePicker.Name = "CreatedDateTimePicker";
			CreatedDateTimePicker.Size = new Size(182, 23);
			CreatedDateTimePicker.TabIndex = 3;
			// 
			// CreatedLabel
			// 
			CreatedLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			CreatedLabel.AutoSize = true;
			CreatedLabel.Location = new Point(6, 63);
			CreatedLabel.Name = "CreatedLabel";
			CreatedLabel.Size = new Size(48, 15);
			CreatedLabel.TabIndex = 2;
			CreatedLabel.Text = "Created";
			// 
			// FileTypeComboBox
			// 
			FileTypeComboBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			FileTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			FileTypeComboBox.FormattingEnabled = true;
			FileTypeComboBox.ImeMode = ImeMode.NoControl;
			FileTypeComboBox.Location = new Point(6, 37);
			FileTypeComboBox.Name = "FileTypeComboBox";
			FileTypeComboBox.Size = new Size(182, 23);
			FileTypeComboBox.TabIndex = 0;
			FileTypeComboBox.SelectedIndexChanged += FileTypeChanged;
			// 
			// FileTypeLabel
			// 
			FileTypeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			FileTypeLabel.AutoSize = true;
			FileTypeLabel.Location = new Point(6, 19);
			FileTypeLabel.Name = "FileTypeLabel";
			FileTypeLabel.Size = new Size(49, 15);
			FileTypeLabel.TabIndex = 1;
			FileTypeLabel.Text = "FileType";
			// 
			// HeaderGroupBox
			// 
			HeaderGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
			HeaderGroupBox.Controls.Add(EditHeaderButton);
			HeaderGroupBox.Controls.Add(CreatedDateTimePicker);
			HeaderGroupBox.Controls.Add(CreatedLabel);
			HeaderGroupBox.Controls.Add(FileTypeComboBox);
			HeaderGroupBox.Controls.Add(FileTypeLabel);
			HeaderGroupBox.Location = new Point(3, 39);
			HeaderGroupBox.Name = "HeaderGroupBox";
			HeaderGroupBox.Size = new Size(194, 150);
			HeaderGroupBox.TabIndex = 0;
			HeaderGroupBox.TabStop = false;
			HeaderGroupBox.Text = "Header";
			// 
			// FileManagerPanel
			// 
			FileManagerPanel.AutoScroll = true;
			FileManagerPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			FileManagerPanel.BackColor = SystemColors.Menu;
			FileManagerPanel.Controls.Add(FilePathTextBox);
			FileManagerPanel.Controls.Add(CloseEditorButton);
			FileManagerPanel.Controls.Add(ActionsGroupBox);
			FileManagerPanel.Controls.Add(HeaderGroupBox);
			FileManagerPanel.Dock = DockStyle.Left;
			FileManagerPanel.ImeMode = ImeMode.Disable;
			FileManagerPanel.Location = new Point(0, 0);
			FileManagerPanel.Margin = new Padding(0);
			FileManagerPanel.Name = "FileManagerPanel";
			FileManagerPanel.Size = new Size(200, 370);
			FileManagerPanel.TabIndex = 1;
			// 
			// FilePathTextBox
			// 
			FilePathTextBox.Location = new Point(35, 6);
			FilePathTextBox.Name = "FilePathTextBox";
			FilePathTextBox.ReadOnly = true;
			FilePathTextBox.Size = new Size(156, 23);
			FilePathTextBox.TabIndex = 6;
			// 
			// CloseEditorButton
			// 
			CloseEditorButton.Image = (Image)resources.GetObject("CloseEditorButton.Image");
			CloseEditorButton.Location = new Point(3, 3);
			CloseEditorButton.Name = "CloseEditorButton";
			CloseEditorButton.Size = new Size(26, 26);
			CloseEditorButton.TabIndex = 5;
			CloseEditorButton.UseVisualStyleBackColor = true;
			CloseEditorButton.Click += Close;
			// 
			// ContentRichTextBox
			// 
			ContentRichTextBox.Dock = DockStyle.Fill;
			ContentRichTextBox.Location = new Point(200, 0);
			ContentRichTextBox.Name = "ContentRichTextBox";
			ContentRichTextBox.Size = new Size(600, 370);
			ContentRichTextBox.TabIndex = 0;
			ContentRichTextBox.Text = "";
			// 
			// ImportBodyDialog
			// 
			ImportBodyDialog.FileName = "openFileDialog1";
			// 
			// PLMEditor
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			AutoSizeMode = AutoSizeMode.GrowAndShrink;
			Controls.Add(ContentRichTextBox);
			Controls.Add(FileManagerPanel);
			Name = "PLMEditor";
			Size = new Size(800, 370);
			ActionsGroupBox.ResumeLayout(false);
			HeaderGroupBox.ResumeLayout(false);
			HeaderGroupBox.PerformLayout();
			FileManagerPanel.ResumeLayout(false);
			FileManagerPanel.PerformLayout();
			ResumeLayout(false);
		}

		#endregion

		private Button ImportBodyButton;
		private Button ExportBodyButton;
		private GroupBox ActionsGroupBox;
		private Button EditHeaderButton;
		private DateTimePicker CreatedDateTimePicker;
		private Label CreatedLabel;
		private ComboBox FileTypeComboBox;
		private Label FileTypeLabel;
		private GroupBox HeaderGroupBox;
		private Panel FileManagerPanel;
		private RichTextBox ContentRichTextBox;
		private OpenFileDialog ImportBodyDialog;
		private SaveFileDialog ExportBodyDialog;
		private Button CloseEditorButton;
		private TextBox FilePathTextBox;
		private SaveFileDialog SaveAsDialog;
	}
}
