//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.FileExplorer.Controls
{
	partial class StringEditorPrompt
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StringEditorPrompt));
			CaptionLabel = new Label();
			StringEditorRichTextBox = new RichTextBox();
			OkEditButton = new Button();
			CancelEditButton = new Button();
			SuspendLayout();
			// 
			// CaptionLabel
			// 
			CaptionLabel.AutoSize = true;
			CaptionLabel.Location = new Point(12, 12);
			CaptionLabel.Margin = new Padding(3);
			CaptionLabel.Name = "CaptionLabel";
			CaptionLabel.Size = new Size(56, 15);
			CaptionLabel.TabIndex = 0;
			CaptionLabel.Text = "#Caption";
			// 
			// StringEditorRichTextBox
			// 
			StringEditorRichTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			StringEditorRichTextBox.Location = new Point(12, 33);
			StringEditorRichTextBox.Name = "StringEditorRichTextBox";
			StringEditorRichTextBox.Size = new Size(560, 187);
			StringEditorRichTextBox.TabIndex = 1;
			StringEditorRichTextBox.Text = "";
			// 
			// OkEditButton
			// 
			OkEditButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			OkEditButton.Location = new Point(497, 226);
			OkEditButton.Name = "OkEditButton";
			OkEditButton.Size = new Size(75, 23);
			OkEditButton.TabIndex = 2;
			OkEditButton.Text = "Ok";
			OkEditButton.UseVisualStyleBackColor = true;
			OkEditButton.Click += OkEditButtonClicked;
			// 
			// CancelEditButton
			// 
			CancelEditButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
			CancelEditButton.Location = new Point(416, 226);
			CancelEditButton.Name = "CancelEditButton";
			CancelEditButton.Size = new Size(75, 23);
			CancelEditButton.TabIndex = 3;
			CancelEditButton.Text = "Cancel";
			CancelEditButton.UseVisualStyleBackColor = true;
			CancelEditButton.Click += CancelEditButtonClicked;
			// 
			// StringEditorPrompt
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(584, 261);
			Controls.Add(CancelEditButton);
			Controls.Add(OkEditButton);
			Controls.Add(StringEditorRichTextBox);
			Controls.Add(CaptionLabel);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "StringEditorPrompt";
			Text = "StringEditorPrompt";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label CaptionLabel;
		private RichTextBox StringEditorRichTextBox;
		private Button OkEditButton;
		private Button CancelEditButton;
	}
}