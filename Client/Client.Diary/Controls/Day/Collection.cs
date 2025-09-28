//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Applications.Diary.Interfaces;

namespace Purrleo.Applications.Diary.Controls.Day
{
	/// <summary>
	/// Base class for a collection of items contained by a DayView.
	/// </summary>
	public abstract class Collection : ContentView
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Collection class.
		/// </summary>
		/// <param name="dayView">Containing DayView as IDayView</param>
		public Collection(IDayView dayView)
		{
			_dayView = dayView;
		}

		#endregion

		#region members

		/// <summary>
		/// Containing DayView as IDayView
		/// </summary>
		protected IDayView _dayView;
		/// <summary>
		/// Expose containing DayView
		/// </summary>
		public IDayView DayView => _dayView;
		/// <summary>
		/// Title
		/// </summary>
		public abstract string Title { get; }

		#endregion

		#region methods

		/// <summary>
		/// Insert a new item.
		/// </summary>
		public abstract void Insert();
		/// <summary>
		/// Build the collection.
		/// </summary>
		public abstract void Build();

		#endregion

	}
}