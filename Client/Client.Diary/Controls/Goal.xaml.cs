//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels.Goals;
using Purrleo.Applications.Diary.Views.Layout;

namespace Purrleo.Applications.Diary.Controls
{
	/// <summary>
	/// Implements Goal specific functionality.
	/// </summary>
	public partial class Goal : ContentView
	{

		#region constructors

		/// <summary>
		/// Initialize a new class of the Goal class.
		/// </summary>
		/// <param name="goals"></param>
		/// <param name="viewModel"></param>
		public Goal(Goals collection, GoalViewModel viewModel)
		{
			InitializeComponent();
			_collection = collection;
			_viewModel = viewModel;
			BindingContext = _viewModel;
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private GoalViewModel _viewModel;
		/// <summary>Containing Collection</summary>
		private Goals _collection;

		#endregion

		#region methods

		/// <summary>
		/// Query the deletion of the goal.
		/// </summary>
		private async void QueryDelete(object? sender, EventArgs e)
		{
			bool delete = await Application.Current!.MainPage!.DisplayAlert("Delete", "Do you want to delete this item permanently?", "Yes", "No");
			if (delete)
			{
				_viewModel.Delete();
				_collection.Rebuild();
			}
		}

		#endregion

	}
}