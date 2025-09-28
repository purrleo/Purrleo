//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Controls.Day.Items;
using Purrleo.Applications.Diary.Views.Layout;

namespace Purrleo.Applications.Diary.Controls.Day.Collections
{
	/// <summary>
	/// Implements the Texts specific functionality.
	/// </summary>
	public partial class Texts : Collection
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Texts class.
		/// </summary>
		/// <param name="dayEntry">The containing DayView</param>
		public Texts(DayEntry dayEntry) : base(dayEntry)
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
		public override string Title => "Texts";

		#endregion

		#region methods

		/// <summary>
		/// Insert a new Text.
		/// </summary>
		public override void Insert()
		{
			_dayEntry.DayEntryViewModel.InsertText();
			Build();
		}
		/// <summary>
		/// Build the collection.
		/// </summary>
		public override void Build()
		{
			Collection.Clear();
			foreach (var vm in _dayEntry.DayEntryViewModel.Texts)
			{
				Collection.Add(new Text(this, vm));
			}
		}

		#endregion

	}
}