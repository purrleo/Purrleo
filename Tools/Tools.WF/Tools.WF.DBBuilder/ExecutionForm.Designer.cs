//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.DBBuilder
{
	partial class ExecutionForm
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ExecutionForm));
			OutputTextbox = new RichTextBox();
			SuspendLayout();
			// 
			// OutputTextbox
			// 
			OutputTextbox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			OutputTextbox.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			OutputTextbox.Location = new Point(12, 12);
			OutputTextbox.Name = "OutputTextbox";
			OutputTextbox.Size = new Size(776, 426);
			OutputTextbox.TabIndex = 1;
			OutputTextbox.Text = "";
			// 
			// ExecutionForm
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(OutputTextbox);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "ExecutionForm";
			Text = "Execute";
			FormClosing += ExecutionClosing;
			Shown += Execute;
			ResumeLayout(false);
		}

		#endregion
		private RichTextBox OutputTextbox;
	}
}