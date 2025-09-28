//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.FileExplorer.Prompts
{
	partial class WebRequestPrompt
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WebRequestPrompt));
			RequestGroupBox = new GroupBox();
			RequestTypeLabel = new Label();
			RequestTypeComboBox = new ComboBox();
			RequestBodyPathTextBox = new TextBox();
			RequestBodyPathLabel = new Label();
			RequestContentTypeTextBox = new TextBox();
			RequestContentTypeLabel = new Label();
			RequestUrlLabel = new Label();
			RequestUrlTextBox = new TextBox();
			SaveActionButton = new Button();
			RequestActionButton = new Button();
			CancelActionButton = new Button();
			OutputRichTextBox = new RichTextBox();
			OutputLabel = new Label();
			ResponseSaveFileDialog = new SaveFileDialog();
			RequestGroupBox.SuspendLayout();
			SuspendLayout();
			// 
			// RequestGroupBox
			// 
			RequestGroupBox.Controls.Add(RequestTypeLabel);
			RequestGroupBox.Controls.Add(RequestTypeComboBox);
			RequestGroupBox.Controls.Add(RequestBodyPathTextBox);
			RequestGroupBox.Controls.Add(RequestBodyPathLabel);
			RequestGroupBox.Controls.Add(RequestContentTypeTextBox);
			RequestGroupBox.Controls.Add(RequestContentTypeLabel);
			RequestGroupBox.Controls.Add(RequestUrlLabel);
			RequestGroupBox.Controls.Add(RequestUrlTextBox);
			RequestGroupBox.Location = new Point(12, 12);
			RequestGroupBox.Name = "RequestGroupBox";
			RequestGroupBox.Size = new Size(460, 200);
			RequestGroupBox.TabIndex = 0;
			RequestGroupBox.TabStop = false;
			RequestGroupBox.Text = "Request";
			// 
			// RequestTypeLabel
			// 
			RequestTypeLabel.AutoSize = true;
			RequestTypeLabel.Location = new Point(6, 151);
			RequestTypeLabel.Name = "RequestTypeLabel";
			RequestTypeLabel.Size = new Size(31, 15);
			RequestTypeLabel.TabIndex = 7;
			RequestTypeLabel.Text = "Type";
			// 
			// RequestTypeComboBox
			// 
			RequestTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			RequestTypeComboBox.FormattingEnabled = true;
			RequestTypeComboBox.Location = new Point(6, 169);
			RequestTypeComboBox.Name = "RequestTypeComboBox";
			RequestTypeComboBox.Size = new Size(100, 23);
			RequestTypeComboBox.TabIndex = 6;
			RequestTypeComboBox.SelectedIndexChanged += RequestTypeChanged;
			// 
			// RequestBodyPathTextBox
			// 
			RequestBodyPathTextBox.Location = new Point(6, 125);
			RequestBodyPathTextBox.Name = "RequestBodyPathTextBox";
			RequestBodyPathTextBox.Size = new Size(448, 23);
			RequestBodyPathTextBox.TabIndex = 5;
			// 
			// RequestBodyPathLabel
			// 
			RequestBodyPathLabel.AutoSize = true;
			RequestBodyPathLabel.Location = new Point(6, 107);
			RequestBodyPathLabel.Name = "RequestBodyPathLabel";
			RequestBodyPathLabel.Size = new Size(34, 15);
			RequestBodyPathLabel.TabIndex = 4;
			RequestBodyPathLabel.Text = "Body";
			// 
			// RequestContentTypeTextBox
			// 
			RequestContentTypeTextBox.Location = new Point(6, 81);
			RequestContentTypeTextBox.Name = "RequestContentTypeTextBox";
			RequestContentTypeTextBox.Size = new Size(448, 23);
			RequestContentTypeTextBox.TabIndex = 3;
			// 
			// RequestContentTypeLabel
			// 
			RequestContentTypeLabel.AutoSize = true;
			RequestContentTypeLabel.Location = new Point(6, 63);
			RequestContentTypeLabel.Name = "RequestContentTypeLabel";
			RequestContentTypeLabel.Size = new Size(74, 15);
			RequestContentTypeLabel.TabIndex = 2;
			RequestContentTypeLabel.Text = "ContentType";
			// 
			// RequestUrlLabel
			// 
			RequestUrlLabel.AutoSize = true;
			RequestUrlLabel.Location = new Point(6, 19);
			RequestUrlLabel.Name = "RequestUrlLabel";
			RequestUrlLabel.Size = new Size(22, 15);
			RequestUrlLabel.TabIndex = 1;
			RequestUrlLabel.Text = "Url";
			// 
			// RequestUrlTextBox
			// 
			RequestUrlTextBox.Location = new Point(6, 37);
			RequestUrlTextBox.Name = "RequestUrlTextBox";
			RequestUrlTextBox.Size = new Size(448, 23);
			RequestUrlTextBox.TabIndex = 0;
			// 
			// SaveActionButton
			// 
			SaveActionButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			SaveActionButton.Enabled = false;
			SaveActionButton.Location = new Point(397, 426);
			SaveActionButton.Name = "SaveActionButton";
			SaveActionButton.Size = new Size(75, 23);
			SaveActionButton.TabIndex = 0;
			SaveActionButton.Text = "Save";
			SaveActionButton.UseVisualStyleBackColor = true;
			SaveActionButton.Click += SaveActionButtonClicked;
			// 
			// RequestActionButton
			// 
			RequestActionButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			RequestActionButton.Location = new Point(316, 426);
			RequestActionButton.Name = "RequestActionButton";
			RequestActionButton.Size = new Size(75, 23);
			RequestActionButton.TabIndex = 1;
			RequestActionButton.Text = "Request";
			RequestActionButton.UseVisualStyleBackColor = true;
			RequestActionButton.Click += RequestActionButtonClicked;
			// 
			// CancelActionButton
			// 
			CancelActionButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			CancelActionButton.Location = new Point(235, 426);
			CancelActionButton.Name = "CancelActionButton";
			CancelActionButton.Size = new Size(75, 23);
			CancelActionButton.TabIndex = 2;
			CancelActionButton.Text = "Cancel";
			CancelActionButton.UseVisualStyleBackColor = true;
			CancelActionButton.Click += CancelActionButtonClicked;
			// 
			// OutputRichTextBox
			// 
			OutputRichTextBox.Location = new Point(12, 233);
			OutputRichTextBox.Name = "OutputRichTextBox";
			OutputRichTextBox.ReadOnly = true;
			OutputRichTextBox.Size = new Size(460, 187);
			OutputRichTextBox.TabIndex = 3;
			OutputRichTextBox.Text = "";
			// 
			// OutputLabel
			// 
			OutputLabel.AutoSize = true;
			OutputLabel.Location = new Point(12, 215);
			OutputLabel.Name = "OutputLabel";
			OutputLabel.Size = new Size(57, 15);
			OutputLabel.TabIndex = 4;
			OutputLabel.Text = "Response";
			// 
			// WebRequestPrompt
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(484, 461);
			Controls.Add(OutputLabel);
			Controls.Add(OutputRichTextBox);
			Controls.Add(CancelActionButton);
			Controls.Add(RequestActionButton);
			Controls.Add(SaveActionButton);
			Controls.Add(RequestGroupBox);
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximumSize = new Size(500, 500);
			MinimumSize = new Size(500, 500);
			Name = "WebRequestPrompt";
			Text = "WebRequestPrompt";
			RequestGroupBox.ResumeLayout(false);
			RequestGroupBox.PerformLayout();
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion
		private GroupBox RequestGroupBox;
		private Button SaveActionButton;
		private Button RequestActionButton;
		private Button CancelActionButton;
		private RichTextBox OutputRichTextBox;
		private Label OutputLabel;
		private Label RequestContentTypeLabel;
		private Label RequestUrlLabel;
		private TextBox RequestUrlTextBox;
		private TextBox RequestBodyPathTextBox;
		private Label RequestBodyPathLabel;
		private TextBox RequestContentTypeTextBox;
		private Label RequestTypeLabel;
		private ComboBox RequestTypeComboBox;
		private SaveFileDialog ResponseSaveFileDialog;
	}
}