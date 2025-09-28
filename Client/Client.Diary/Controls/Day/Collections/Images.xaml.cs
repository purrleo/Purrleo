//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Views.Layout;

namespace Purrleo.Applications.Diary.Controls.Day.Collections
{
	/// <summary>
	/// Implements the Images specific functionality.
	/// </summary>
	public partial class Images : Collection
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Images class.
		/// </summary>
		/// <param name="dayEntry">The containing DayView</param>
		public Images(DayEntry dayEntry) : base(dayEntry)
		{
			InitializeComponent();
			_dayEntry = dayEntry;
			BindingContext = _dayEntry.DayEntryViewModel;
			Build();
		}

		#endregion

		#region members

		/// <summary>DayEntry view</summary>
		private DayEntry _dayEntry;
		/// <summary>Collection Title</summary>
		public override string Title => "Images";

		#endregion

		#region methods

		/// <summary>
		/// Insert a new Image.
		/// </summary>
		public override async void Insert()
		{
			var result = await FilePicker.Default.PickAsync();
			if (result != null)
			{
				_dayEntry.DayEntryViewModel.InsertImage(result.FullPath);
				Build();
			}
		}
		/// <summary>
		/// Build the collection.
		/// </summary>
		public override void Build()
		{
			Collection.Clear();
			foreach (var vm in _dayEntry.DayEntryViewModel.Images)
			{
				Collection.Add(new Items.Image(this, vm));
			}
		}

		#endregion

	}
}