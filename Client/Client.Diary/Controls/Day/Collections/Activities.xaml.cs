//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Controls.Day.Items;
using Purrleo.Applications.Diary.Interfaces;

namespace Purrleo.Applications.Diary.Controls.Day.Collections
{
	/// <summary>
	/// Implements the Activities specific functionality.
	/// </summary>
	public partial class Activities : Collection
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Activities class.
		/// </summary>
		/// <param name="dayView">The containing DayView</param>
		public Activities(IDayView dayView) : base(dayView)
		{
			InitializeComponent();
			_dayView = dayView;
			BindingContext = _dayView.DayViewModel;
			Build();
		}

		#endregion

		#region members

		/// <summary>Collection Title</summary>
		public override string Title => "Activities";

		#endregion

		#region methods

		/// <summary>
		/// Insert a new Activity.
		/// </summary>
		public override void Insert()
		{
			_dayView.DayViewModel.InsertActivity();
			Build();
		}
		/// <summary>
		/// Build the collection.
		/// </summary>
		public override void Build()
		{
			System.Diagnostics.Debug.WriteLine("BUILD ACTIVITIES!!!");
			Collection.Clear();
			foreach (var vm in _dayView.DayViewModel.Activities)
			{
				Collection.Add(new Activity(this, vm));
			}
		}

		#endregion

	}
}