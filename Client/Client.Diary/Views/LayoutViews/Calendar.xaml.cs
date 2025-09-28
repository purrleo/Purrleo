//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Controls.Calendar;
using Purrleo.Applications.Diary.Controls.Day.Collections;
using Purrleo.Applications.Diary.Interfaces;
using Purrleo.Applications.Diary.ViewModels.Calendar;
using Purrleo.Applications.Diary.ViewModels.Day;
using Purrleo.Applications.Diary.ViewModels;

namespace Purrleo.Applications.Diary.Views.Layout
{
	/// <summary>
	/// Implement Calendar specific functionality.
	/// </summary>
	public partial class Calendar : LayoutView, IDayView
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Calendar class.
		/// </summary>
		/// <param name="layout">The this view containing Layout.</param>
		public Calendar(Pages.Layout layout) : base(layout)
		{
			InitializeComponent();
			DayChanged += BuildTaskPreview;
			_viewModel = new CalendarViewModel(DayChanged);
			DayViewModel.ItemsChanged += ItemsChanged;
			BindingContext = _viewModel;
			BuildDayGrid();
		}

		#endregion

		#region members

		/// <summary>ViewModel</summary>
		private CalendarViewModel _viewModel;
		/// <summary>ViewTitle</summary>
		public override string Title => "Calendar";
		/// <summary>
		/// Expose the managed DayEntryViewModel as DayViewModel.
		/// </summary>
		public DayViewModel DayViewModel => _viewModel.DayEntryViewModel;
		/// <summary>
		/// Eventhandler for responding to changed calendar day.
		/// </summary>
		private EventHandler? DayChanged { get; set; }

		#endregion

		#region methods

		/// <summary>
		/// Rebuild the Calendar managed DayEntry and contained collections.
		/// </summary>
		public void Rebuild()
		{
			_viewModel.DayEntryViewModel.Save();
			_viewModel.DayEntryViewModel = new DayEntryViewModel(_viewModel.DayGridDay);
			DayViewModel.ItemsChanged += ItemsChanged;
			BuildTaskPreview(this, EventArgs.Empty);
		}
		/// <summary>
		/// Call Rebuild.
		/// </summary>
		public void ItemsChanged(object? sender, EventArgs e)
		{
			Rebuild();
		}
		/// <summary>
		/// Build the day grid.
		/// </summary>
		private void BuildDayGrid()
		{
			const int DayGridColumns = 7;
			const int DayGridRows = 6;
			for (int i0 = 0; i0 < DayGridRows; i0++)
			{
				for (int i1 = 0; i1 < DayGridColumns; i1++)
				{
					int row = i0; int column = i1;
					DayGridCell dayGridCell = new DayGridCell();
					dayGridCell.BindingContext = _viewModel.CalendarDayGridCellViewModels[i0][i1];
					CalendarDayGrid.Add(dayGridCell, column, row);
				}
			}
		}
		/// <summary>
		/// Build the task preview of the current day.
		/// </summary>
		private void BuildTaskPreview(object? sender, EventArgs e)
		{
			TaskPreview.Content = new Tasks(this);
		}
		/// <summary>
		/// Push a the DayEntry view of the current day.
		/// </summary>
		private void OpenDayEntry(object? sender, EventArgs e)
		{
			_viewModel.DayEntryViewModel.Save();
			_layout.PushView(new DayEntry(_layout, _viewModel.DayGridDay));
		}
		/// <summary>
		/// Display the next month.
		/// </summary>
		private void DisplayNextMonth(object? sender, EventArgs e)
		{
			_viewModel.DayGridDay = _viewModel.DayGridDay.AddMonths(1);
		}
		/// <summary>
		/// Display the last month.
		/// </summary>
		private void DisplayLastMonth(object? sender, EventArgs e)
		{
			_viewModel.DayGridDay = _viewModel.DayGridDay.AddMonths(-1);
		}
		/// <summary>
		/// Save all pending changes to the managed DayEntry.
		/// </summary>
		public override void OnPopFrom()
		{
			_viewModel.DayEntryViewModel.Save();
		}
		/// <summary>
		/// Rebuild the calendar.
		/// </summary>
		public override void OnPopTo()
		{
			_viewModel.DayEntryViewModel = new DayEntryViewModel(_viewModel.DayGridDay);
			BuildTaskPreview(this, EventArgs.Empty);
		}
		/// <summary>
		/// Save all pending changes to the managed DayEntry.
		/// </summary>
		public override void OnPush()
		{
			_viewModel.DayEntryViewModel.Save();
		}

		#endregion

	}
}