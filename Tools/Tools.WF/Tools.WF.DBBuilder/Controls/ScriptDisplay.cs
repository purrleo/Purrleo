//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Exceptions;
using Purrleo.Tools.WF.DBBuilder.Models;
using System.Windows.Forms;
using System;

namespace Purrleo.Tools.WF.DBBuilder.Controls
{
	/// <summary>
	/// Implements Script display functionality.
	/// </summary>
	internal partial class ScriptDisplay : UserControl
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ScriptDisplay class.
		/// </summary>
		/// <param name="script">Script data model</param>
		/// <param name="sortingChangedHandler">EventHandler to be invoked on the Sorting Number change of a script</param>
		/// <param name="scriptRemovedHandler">EventHandler to be invoked on a Script being removed</param>
		public ScriptDisplay(Script script, EventHandler sortingChangedHandler, EventHandler scriptRemovedHandler)
		{
			Script = script;
			InitializeComponent();
			SortNoNumericUpDown.Value = Script.SortNo;
			NameLabel.Text = Script.Name;
			PathLabel.Text = Script.Path;
			SortingChangedHandler = sortingChangedHandler;
			ScriptRemovedHandler = scriptRemovedHandler;
		}

		#endregion

		#region members

		/// <summary>
		/// Script Model.
		/// </summary>
		public Script Script { get; }
		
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
		/// EventHandler to be called on the Sorting Number changing.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void SortingChanged(object sender, EventArgs e)
		{
			Script.SortNo = (int)SortNoNumericUpDown.Value;
			SortingChangedHandler?.Invoke(this, e);
		}

		/// <summary>
		/// EventHandler to remove the displayed script from the colleciton.
		/// </summary>
		/// <param name="sender">Sender</param>
		/// <param name="e">EventArgs</param>
		private void Remove(object sender, EventArgs e)
		{
			if (Application.DBBuilderObject != null)
			{
				Application.DBBuilderObject.ScriptCollection.Remove(Script);
				ScriptRemovedHandler?.Invoke(this, e);
			}
			else
			{
				throw new NotInitializedException();
			}
		}

		#endregion

	}
}