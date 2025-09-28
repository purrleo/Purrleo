//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Controls.Day.Items
{
	/// <summary>
	/// Implement the Task specific functionality.
	/// </summary>
	public partial class Task : Item
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Activity class.
		/// </summary>
		/// <param name="collection">The containing DayView collection</param>
		/// <param name="viewModel">The managing ViewModel</param>
		public Task(Collection collection, EntityViewModel viewModel) : base(collection, viewModel)
		{
			InitializeComponent();
		}

		#endregion

	}
}