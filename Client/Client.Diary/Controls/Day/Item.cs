//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Controls.Day
{
	/// <summary>
	/// Base class for an item contained by a DayView.
	/// </summary>
	public class Item : ContentView
	{
		#region constructors

		/// <summary>
		/// Initialize a new instance of the Item class.
		/// </summary>
		/// <param name="collection">The containing DayView collection</param>
		/// <param name="viewModel">The managing ViewModel</param>
		public Item(Collection collection, EntityViewModel viewModel)
		{
			_collection = collection;
			_viewModel = viewModel;
			BindingContext = _viewModel;
		}

		#endregion

		#region members

		/// <summary>Containing Collection</summary>
		protected Collection _collection;
		/// <summary>ViewModel</summary>
		protected EntityViewModel _viewModel;

		#endregion

		#region methods

		/// <summary>
		/// Query the deletion of the item.
		/// </summary>
		public async void QueryDelete(object? sender, EventArgs e)
		{
			bool delete = await Application.Current!.MainPage!.DisplayAlert("Delete", "Do you want to delete this item permanently?", "Yes", "No");
			if (delete)
			{
				_viewModel.Delete();
				_collection.DayView.Rebuild();
			}
		}

		#endregion

	}
}