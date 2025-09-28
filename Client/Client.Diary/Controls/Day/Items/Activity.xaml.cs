//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Controls.Day.Items
{
	/// <summary>
	/// Implement the Activity specific functionality.
	/// </summary>
	public partial class Activity : Item
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Activity class.
		/// </summary>
		/// <param name="collection">The containing DayView collection</param>
		/// <param name="viewModel">The managing ViewModel</param>
		public Activity(Collection collection, EntityViewModel viewModel) : base(collection, viewModel)
		{
			InitializeComponent();
		}

		#endregion

	}
}