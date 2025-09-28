//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Interfaces;

namespace Purrleo.Applications.Diary.Controls.Day.Collections
{
	/// <summary>
	/// Implements the Tasks specific functionality.
	/// </summary>
	public partial class Tasks : Collection
	{
		#region constructors

		/// <summary>
		/// Initialize a new instance of the Tasks class.
		/// </summary>
		/// <param name="dayView">The containing DayView</param>
		public Tasks(IDayView dayView) : base(dayView)
		{
			InitializeComponent();
			_dayView = dayView;
			BindingContext = _dayView.DayViewModel;
			Build();
		}

		#endregion

		#region members

		/// <summary>Collection Title</summary>
		public override string Title => "Tasks";

		#endregion

		#region methods

		/// <summary>
		/// Insert a new Task.
		/// </summary>
		public override void Insert()
		{
			_dayView.DayViewModel.InsertTask();
			Build();
		}
		/// <summary>
		/// Build the collection.
		/// </summary>
		public override void Build()
		{
			Collection.Clear();
			foreach (var vm in _dayView.DayViewModel.Tasks)
			{
				Collection.Add(new Items.Task(this, vm));
			}
		}

		#endregion

	}
}