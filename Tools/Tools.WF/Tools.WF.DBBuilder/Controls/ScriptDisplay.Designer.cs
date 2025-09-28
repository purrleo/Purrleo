//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Drawing;
using System.Windows.Forms;

namespace Purrleo.Tools.WF.DBBuilder.Controls
{
	partial class ScriptDisplay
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ScriptDisplay));
			NameLabel = new Label();
			LayoutTable = new TableLayoutPanel();
			PathLabel = new Label();
			SortNoNumericUpDown = new NumericUpDown();
			RemoveImageButton = new PictureBox();
			LayoutTable.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)SortNoNumericUpDown).BeginInit();
			((System.ComponentModel.ISupportInitialize)RemoveImageButton).BeginInit();
			SuspendLayout();
			// 
			// NameLabel
			// 
			NameLabel.AutoSize = true;
			NameLabel.BackColor = SystemColors.Window;
			NameLabel.Dock = DockStyle.Fill;
			NameLabel.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			NameLabel.Location = new Point(62, 1);
			NameLabel.Margin = new Padding(0);
			NameLabel.Name = "NameLabel";
			NameLabel.Padding = new Padding(7);
			NameLabel.Size = new Size(178, 33);
			NameLabel.TabIndex = 0;
			NameLabel.Text = "Script.sql";
			// 
			// LayoutTable
			// 
			LayoutTable.BackColor = Color.White;
			LayoutTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
			LayoutTable.ColumnCount = 4;
			LayoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
			LayoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.59107F));
			LayoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.4089355F));
			LayoutTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35F));
			LayoutTable.Controls.Add(NameLabel, 1, 0);
			LayoutTable.Controls.Add(PathLabel, 2, 0);
			LayoutTable.Controls.Add(SortNoNumericUpDown, 0, 0);
			LayoutTable.Controls.Add(RemoveImageButton, 3, 0);
			LayoutTable.Dock = DockStyle.Fill;
			LayoutTable.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
			LayoutTable.Location = new Point(0, 0);
			LayoutTable.Margin = new Padding(0);
			LayoutTable.Name = "LayoutTable";
			LayoutTable.RowCount = 1;
			LayoutTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			LayoutTable.Size = new Size(500, 35);
			LayoutTable.TabIndex = 2;
			// 
			// PathLabel
			// 
			PathLabel.AutoSize = true;
			PathLabel.BackColor = SystemColors.Window;
			PathLabel.Dock = DockStyle.Fill;
			PathLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
			PathLabel.Location = new Point(241, 1);
			PathLabel.Margin = new Padding(0);
			PathLabel.Name = "PathLabel";
			PathLabel.Padding = new Padding(7);
			PathLabel.Size = new Size(221, 33);
			PathLabel.TabIndex = 2;
			PathLabel.Text = "...";
			// 
			// SortNoNumericUpDown
			// 
			SortNoNumericUpDown.BorderStyle = BorderStyle.None;
			SortNoNumericUpDown.Dock = DockStyle.Fill;
			SortNoNumericUpDown.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
			SortNoNumericUpDown.Location = new Point(1, 4);
			SortNoNumericUpDown.Margin = new Padding(0, 3, 0, 3);
			SortNoNumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
			SortNoNumericUpDown.Name = "SortNoNumericUpDown";
			SortNoNumericUpDown.Size = new Size(60, 29);
			SortNoNumericUpDown.TabIndex = 4;
			SortNoNumericUpDown.ValueChanged += SortingChanged;
			// 
			// RemoveImageButton
			// 
			RemoveImageButton.BackColor = Color.White;
			RemoveImageButton.Dock = DockStyle.Fill;
			RemoveImageButton.Image = (Image)resources.GetObject("RemoveImageButton.Image");
			RemoveImageButton.Location = new Point(463, 1);
			RemoveImageButton.Margin = new Padding(0);
			RemoveImageButton.Name = "RemoveImageButton";
			RemoveImageButton.Size = new Size(36, 33);
			RemoveImageButton.SizeMode = PictureBoxSizeMode.StretchImage;
			RemoveImageButton.TabIndex = 5;
			RemoveImageButton.TabStop = false;
			RemoveImageButton.Click += Remove;
			// 
			// ScriptDisplay
			// 
			AutoScaleDimensions = new SizeF(7F, 15F);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.Indigo;
			Controls.Add(LayoutTable);
			Margin = new Padding(0);
			Name = "ScriptDisplay";
			Size = new Size(500, 35);
			LayoutTable.ResumeLayout(false);
			LayoutTable.PerformLayout();
			((System.ComponentModel.ISupportInitialize)SortNoNumericUpDown).EndInit();
			((System.ComponentModel.ISupportInitialize)RemoveImageButton).EndInit();
			ResumeLayout(false);
		}

		#endregion

		private Label NameLabel;
		private TableLayoutPanel LayoutTable;
		private Label PathLabel;
		private NumericUpDown SortNoNumericUpDown;
		private PictureBox RemoveImageButton;
	}
}
