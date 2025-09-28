//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;
using System.Threading;
using System.Windows.Forms;
using System;

namespace Purrleo.Tools.WF.DBBuilder
{
	/// <summary>
	/// Implements the ExecutionFrom functionality.
	/// </summary>
	public partial class ExecutionForm : Form
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ExecutionFrom class.
		/// </summary>
		public ExecutionForm()
		{
			InitializeComponent();
			CancellationTokenSource = new CancellationTokenSource();
		}

		#endregion

		#region members

		/// <summary>
		/// CancellationTokenSource
		/// </summary>
		private CancellationTokenSource CancellationTokenSource;

		#endregion

		#region methods

		/// <summary>
		/// Call on premature closing of the form.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void ExecutionClosing(object sender, FormClosingEventArgs e)
		{
			if (e.CloseReason == CloseReason.UserClosing)
			{
				DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Cancel Execution", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
				if (result == DialogResult.No)
				{
					e.Cancel = true;
					return;
				}
				CancellationTokenSource.Cancel();
			}
		}

		/// <summary>
		/// Call to start the execution.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private async void Execute(object sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				Action<string> logCallback = message => OutputTextbox.AppendText(message);
				await Application.DBBuilderObject.Execute(logCallback, CancellationTokenSource.Token);
			}
			else
			{
				throw new NotInitializedException();
			}

		}

		#endregion

	}
}