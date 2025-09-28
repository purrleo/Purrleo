//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.FileExplorer.Prompts
{
	partial class NewFileSelectionPrompt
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewFileSelectionPrompt));
			FileTypeComboBox = new ComboBox();
			FileTypeLabel = new Label();
			OkActionButton = new Button();
			CancelActionButton = new Button();
			SuspendLayout();
			// 
			// FileTypeComboBox
			// 
			FileTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
			FileTypeComboBox.FormattingEnabled = true;
			FileTypeComboBox.Location = new Point(12, 27);
			FileTypeComboBox.Name = "FileTypeComboBox";
			FileTypeComboBox.Size = new Size(210, 23);
			FileTypeComboBox.TabIndex = 0;
			// 
			// FileTypeLabel
			// 
			FileTypeLabel.AutoSize = true;
			FileTypeLabel.Location = new Point(12, 9);
			FileTypeLabel.Name = "FileTypeLabel";
			FileTypeLabel.Size = new Size(51, 15);
			FileTypeLabel.TabIndex = 1;
			FileTypeLabel.Text = "File type";
			// 
			// OkActionButton
			// 
			OkActionButton.Location = new Point(147, 76);
			OkActionButton.Name = "OkActionButton";
			OkActionButton.Size = new Size(75, 23);
			OkActionButton.TabIndex = 2;
			OkActionButton.Text = "Ok";
			OkActionButton.UseVisualStyleBackColor = true;
			OkActionButton.Click += OkActionButtonClicked;
			// 
			// CancelActionButton
			// 
			CancelActionButton.Location = new Point(66, 76);
			CancelActionButton.Name = "CancelActionButton";
			CancelActionButton.Size = new Size(75, 23);
			CancelActionButton.TabIndex = 3;
			CancelActionButton.Text = "Cancel";
			CancelActionButton.UseVisualStyleBackColor = true;
			CancelActionButton.Click += CancelActionButtonClicked;
			// 
			// NewFileSelectionPrompt
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(234, 111);
			Controls.Add(CancelActionButton);
			Controls.Add(OkActionButton);
			Controls.Add(FileTypeLabel);
			Controls.Add(FileTypeComboBox);
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximumSize = new Size(250, 150);
			MinimumSize = new Size(250, 150);
			Name = "NewFileSelectionPrompt";
			Text = "New File";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private ComboBox FileTypeComboBox;
		private Label FileTypeLabel;
		private Button OkActionButton;
		private Button CancelActionButton;
	}
}