//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Controls.Day.Items
{
	/// <summary>
	/// Implement the Text specific functionality.
	/// </summary>
	public partial class Text : Item
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Text class.
		/// </summary>
		/// <param name="collection">The containing DayView collection</param>
		/// <param name="viewModel">The managing ViewModel</param>
		public Text(Collection collection, EntityViewModel viewModel) : base(collection, viewModel)
		{
			InitializeComponent();
		}

		#endregion

	}
}