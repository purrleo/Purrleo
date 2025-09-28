//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Controls.Day.Items
{
	/// <summary>
	/// Implement the Image specific functionality.
	/// </summary>
	public partial class Image : Item
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Image class.
		/// </summary>
		/// <param name="collection">The containing DayView collection</param>
		/// <param name="viewModel">The managing ViewModel</param>
		public Image(Collection collection, EntityViewModel viewModel) : base(collection, viewModel)
		{
			InitializeComponent();
		}

		#endregion

	}
}