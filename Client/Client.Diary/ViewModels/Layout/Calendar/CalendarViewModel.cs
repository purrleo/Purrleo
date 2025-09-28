//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.ViewModels.Entities.Day;
using System.ComponentModel;

namespace Purrleo.Applications.Diary.ViewModels.Layout.Calendar
{
	/// <summary>
	/// ViewModel for the calendar view.
	/// </summary>
	public class CalendarViewModel : INotifyPropertyChanged
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the CalendarViewModel class.
		/// </summary>
		/// <param name="dayChanged">EventHandler for responding to changed calendar day.</param>
		public CalendarViewModel(EventHandler? dayChanged)
		{
			_dayChanged = dayChanged;
			_dayGridDay = DateTime.Today;
			_dayEntryViewModel = new DayEntryViewModel(_dayGridDay);
			var origin = GetDayGridOrigin();
			CalendarDayGridCellViewModels = new CalendarDayGridCellViewModel[DayGridRows][];
			for (int i0 = 0; i0 < DayGridRows; i0++)
			{
				CalendarDayGridCellViewModels[i0] = new CalendarDayGridCellViewModel[DayGridColumns];
				for (int i1 = 0; i1 < DayGridColumns; i1++)
				{
					CalendarDayGridCellViewModels[i0][i1] = new CalendarDayGridCellViewModel(this) { Date = origin.AddDays(i0 * DayGridColumns + i1) };
				}
			}
		}

		#endregion

		#region members

		/// <summary>
		/// The amount of DayGrid columns.
		/// </summary>
		private const int DayGridColumns = 7;
		/// <summary>
		/// The amount of DayGrid rows.
		/// </summary>
		private const int DayGridRows = 6;
		/// <summary>
		/// EventHandler for responding to changed calendar day.
		/// </summary>
		private EventHandler? _dayChanged;
		/// <summary>
		/// The day selected in the DayGrid.
		/// </summary>
		private DateTime _dayGridDay;
		/// <summary>
		/// Managed DayEntryViewModel of the selected day.
		/// </summary>
		private DayEntryViewModel _dayEntryViewModel;
		/// <summary>
		/// PropertyChanged EventHandler.
		/// </summary>
		public event PropertyChangedEventHandler? PropertyChanged;
		/// <summary>
		/// ViewModels for the DayGrid cells.
		/// </summary>
		public CalendarDayGridCellViewModel[][] CalendarDayGridCellViewModels { get; private set; }
		/// <summary>
		/// Expose the day selected in the DayGrid.
		/// </summary>
		public DateTime DayGridDay
		{
			get => _dayGridDay;
			set
			{
				_dayGridDay = value;
				var origin = GetDayGridOrigin();
				for (int i0 = 0; i0 < CalendarDayGridCellViewModels.Length; i0++)
				{
					for (int i1 = 0; i1 < CalendarDayGridCellViewModels[i0].Length; i1++)
					{
						CalendarDayGridCellViewModels[i0][i1].Date = origin.AddDays(i0 * DayGridColumns + i1);
					}
				}
				DayEntryViewModel.Save();
				DayEntryViewModel = new DayEntryViewModel(value);
				OnPropertyChangedForAll();
			}
		}
		/// <summary>
		/// String Representation of the month being displayed.
		/// </summary>
		public string Month => _dayGridDay.ToString("MM-yyyy");
		/// <summary>
		/// Expose the managed DayEntryViewModel of the selected day.
		/// </summary>
		public DayEntryViewModel DayEntryViewModel
		{ 
			get => _dayEntryViewModel;
			set
			{
				_dayEntryViewModel = value;
				_dayChanged?.Invoke(this, EventArgs.Empty);
			}
		}

		#endregion

		#region methods

		/// <summary>
		/// Signal PropertyChanged to the bound xaml layout for single property.
		/// </summary>
		/// <param name="PropertyName">PropertyName</param>
		private void OnPropertyChanged(string PropertyName)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
		}
		/// <summary>
		/// Signal PropertyChanged to the bound xaml layout for all properties.
		/// </summary>
		private void OnPropertyChangedForAll()
		{
			foreach (var property in GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
			{
				if (property.CanRead)
				{
					OnPropertyChanged(property.Name);
				}
			}
		}
		/// <summary>
		/// Get the first day displayed of a given months DayGrid.
		/// </summary>
		/// <returns></returns>
		private DateTime GetDayGridOrigin()
		{
			int[] weekDays = { 6, 0, 1, 2, 3, 4, 5 };
			var fistOfMonth = new DateTime(_dayGridDay.Year, _dayGridDay.Month, 1);
			return fistOfMonth.AddDays(-weekDays[(int)fistOfMonth.DayOfWeek]);
		}

		#endregion

	}
}