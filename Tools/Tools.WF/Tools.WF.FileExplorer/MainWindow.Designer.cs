//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.FileExplorer
{
	partial class MainWindow
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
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
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
			RibbonPanel = new Panel();
			OpenRibbonButton = new Button();
			CallRibbonButton = new Button();
			SaveAsRibbonButton = new Button();
			SaveRibbonButton = new Button();
			NewRibbonButton = new Button();
			FileEditorTabControl = new TabControl();
			OpenEditorFileDialog = new OpenFileDialog();
			RibbonPanel.SuspendLayout();
			SuspendLayout();
			// 
			// RibbonPanel
			// 
			RibbonPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			RibbonPanel.BackColor = SystemColors.ControlLightLight;
			RibbonPanel.Controls.Add(OpenRibbonButton);
			RibbonPanel.Controls.Add(CallRibbonButton);
			RibbonPanel.Controls.Add(SaveAsRibbonButton);
			RibbonPanel.Controls.Add(SaveRibbonButton);
			RibbonPanel.Controls.Add(NewRibbonButton);
			RibbonPanel.Dock = DockStyle.Top;
			RibbonPanel.Location = new Point(0, 0);
			RibbonPanel.Margin = new Padding(0);
			RibbonPanel.Name = "RibbonPanel";
			RibbonPanel.Size = new Size(829, 80);
			RibbonPanel.TabIndex = 0;
			// 
			// OpenRibbonButton
			// 
			OpenRibbonButton.BackColor = SystemColors.Control;
			OpenRibbonButton.BackgroundImageLayout = ImageLayout.Zoom;
			OpenRibbonButton.Cursor = Cursors.Hand;
			OpenRibbonButton.Image = (Image)resources.GetObject("OpenRibbonButton.Image");
			OpenRibbonButton.Location = new Point(60, 0);
			OpenRibbonButton.Margin = new Padding(5);
			OpenRibbonButton.Name = "OpenRibbonButton";
			OpenRibbonButton.RightToLeft = RightToLeft.No;
			OpenRibbonButton.Size = new Size(60, 80);
			OpenRibbonButton.TabIndex = 4;
			OpenRibbonButton.UseVisualStyleBackColor = false;
			OpenRibbonButton.Click += OpenFile;
			// 
			// CallRibbonButton
			// 
			CallRibbonButton.BackColor = SystemColors.Control;
			CallRibbonButton.BackgroundImageLayout = ImageLayout.Zoom;
			CallRibbonButton.Cursor = Cursors.Hand;
			CallRibbonButton.Image = (Image)resources.GetObject("CallRibbonButton.Image");
			CallRibbonButton.Location = new Point(240, 0);
			CallRibbonButton.Margin = new Padding(5);
			CallRibbonButton.Name = "CallRibbonButton";
			CallRibbonButton.RightToLeft = RightToLeft.No;
			CallRibbonButton.Size = new Size(60, 80);
			CallRibbonButton.TabIndex = 3;
			CallRibbonButton.UseVisualStyleBackColor = false;
			CallRibbonButton.Click += WebRequest;
			// 
			// SaveAsRibbonButton
			// 
			SaveAsRibbonButton.BackColor = SystemColors.Control;
			SaveAsRibbonButton.BackgroundImageLayout = ImageLayout.Zoom;
			SaveAsRibbonButton.Cursor = Cursors.Hand;
			SaveAsRibbonButton.Image = (Image)resources.GetObject("SaveAsRibbonButton.Image");
			SaveAsRibbonButton.Location = new Point(180, 0);
			SaveAsRibbonButton.Margin = new Padding(5);
			SaveAsRibbonButton.Name = "SaveAsRibbonButton";
			SaveAsRibbonButton.RightToLeft = RightToLeft.No;
			SaveAsRibbonButton.Size = new Size(60, 80);
			SaveAsRibbonButton.TabIndex = 2;
			SaveAsRibbonButton.UseVisualStyleBackColor = false;
			SaveAsRibbonButton.Click += SaveFileAs;
			// 
			// SaveRibbonButton
			// 
			SaveRibbonButton.BackColor = SystemColors.Control;
			SaveRibbonButton.BackgroundImageLayout = ImageLayout.Zoom;
			SaveRibbonButton.Cursor = Cursors.Hand;
			SaveRibbonButton.Image = (Image)resources.GetObject("SaveRibbonButton.Image");
			SaveRibbonButton.Location = new Point(120, 0);
			SaveRibbonButton.Margin = new Padding(5);
			SaveRibbonButton.Name = "SaveRibbonButton";
			SaveRibbonButton.RightToLeft = RightToLeft.No;
			SaveRibbonButton.Size = new Size(60, 80);
			SaveRibbonButton.TabIndex = 1;
			SaveRibbonButton.UseVisualStyleBackColor = false;
			SaveRibbonButton.Click += SaveFile;
			// 
			// NewRibbonButton
			// 
			NewRibbonButton.BackColor = SystemColors.Control;
			NewRibbonButton.BackgroundImageLayout = ImageLayout.Zoom;
			NewRibbonButton.Cursor = Cursors.Hand;
			NewRibbonButton.Image = (Image)resources.GetObject("NewRibbonButton.Image");
			NewRibbonButton.Location = new Point(0, 0);
			NewRibbonButton.Margin = new Padding(5);
			NewRibbonButton.Name = "NewRibbonButton";
			NewRibbonButton.RightToLeft = RightToLeft.No;
			NewRibbonButton.Size = new Size(60, 80);
			NewRibbonButton.TabIndex = 0;
			NewRibbonButton.UseVisualStyleBackColor = false;
			NewRibbonButton.Click += NewFile;
			// 
			// FileEditorTabControl
			// 
			FileEditorTabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
			FileEditorTabControl.Location = new Point(0, 83);
			FileEditorTabControl.Name = "FileEditorTabControl";
			FileEditorTabControl.SelectedIndex = 0;
			FileEditorTabControl.Size = new Size(829, 425);
			FileEditorTabControl.TabIndex = 1;
			// 
			// OpenEditorFileDialog
			// 
			OpenEditorFileDialog.FileName = "openFileDialog1";
			// 
			// MainWindow
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(829, 505);
			Controls.Add(FileEditorTabControl);
			Controls.Add(RibbonPanel);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "MainWindow";
			Text = "File Explorer";
			RibbonPanel.ResumeLayout(false);
			ResumeLayout(false);
		}

		#endregion

		private Panel RibbonPanel;
		private Button NewRibbonButton;
		private Button SaveAsRibbonButton;
		private Button SaveRibbonButton;
		private Button CallRibbonButton;
		private Button OpenRibbonButton;
		private TabControl FileEditorTabControl;
		private OpenFileDialog OpenEditorFileDialog;
	}
}
