//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Tools;
using System.ComponentModel;
using System.Windows.Input;

namespace Purrleo.Applications.Diary.ViewModels.Layout.Calendar
{
	/// <summary>
	/// ViewModel for a cell in the calendar view.
	/// </summary>
	public class CalendarDayGridCellViewModel : INotifyPropertyChanged
	{

		#region constructors

		/// <summary>
		/// Initialize an instance of the CalendarDayGridCellViewModel class.
		/// </summary>
		/// <param name="calendarViewModel"></param>
		public CalendarDayGridCellViewModel(CalendarViewModel calendarViewModel)
		{
			_calendarViewModel = calendarViewModel;
		}

		#endregion

		#region members

		/// <summary>
		/// Managing CalendarViewModel.
		/// </summary>
		private CalendarViewModel _calendarViewModel;
		/// <summary>
		/// Cell Date.
		/// </summary>
		private DateTime _date;
		/// <summary>
		/// PropertyChanged EventHandler.
		/// </summary>
		public event PropertyChangedEventHandler? PropertyChanged;
		/// <summary>
		/// Bindable Cell Command.
		/// </summary>
		public ICommand Command => new Command(() => { _calendarViewModel.DayGridDay = Date; });
		/// <summary>
		/// Expose Cell Date.
		/// </summary>
		public DateTime Date
		{
			get => _date;
			set
			{
				_date = value;
				OnPropertyChangedForAll();
			}
		}
		/// <summary>
		/// Bindable Cell Style.
		/// </summary>
		public Style? HeaderStyle
		{
			get
			{
				if (Date.Month == _calendarViewModel.DayGridDay.Month)
				{
					return (Style?)Resources.GetMergedResourceValue("CalendarDayGridCellHeaderFocus");
				}
				return (Style?)Resources.GetMergedResourceValue("CalendarDayGridCellHeader");
			}
		}
		/// <summary>
		/// Bindable Cell Style.
		/// </summary>
		public Style? BorderStyle
		{
			get
			{
				if (Date == _calendarViewModel.DayGridDay)
				{
					return (Style?)Resources.GetMergedResourceValue("CalendarDayGridCellBorderStrong");
				}
				if (Date.Month == _calendarViewModel.DayGridDay.Month)
				{
					return (Style?)Resources.GetMergedResourceValue("CalendarDayGridCellBorder");
				}
				return (Style?)Resources.GetMergedResourceValue("CalendarDayGridCellBorderWeak");
			}
		}
		/// <summary>
		/// Bindable Cell Text.
		/// </summary>
		public string Text => Date.Day.ToString();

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

		#endregion

	}
}
