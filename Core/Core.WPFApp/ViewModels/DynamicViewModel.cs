//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Windows.Threading;
using System;

namespace Purrleo.Core.WPFApp.ViewModels
{
	/// <summary>
	/// Implements functionally for viewmodels that update with a given interval.
	/// </summary>
	public abstract class DynamicViewModel : ViewModelBase
	{

		#region constants

		/// <summary>
		/// Default Update Interval.
		/// </summary>
		private const double _defaultDispatcherInterval = 1000;

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the DynamicViewModel class.
		/// </summary>
		public DynamicViewModel()
		{
			DispatcherTimer = new DispatcherTimer
			{
				Interval = TimeSpan.FromMilliseconds(DispatcherInterval)
			};
			DispatcherTimer.Tick += UpdateViewModel;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the DispatcherTimer, that manages the threading of the viewmodel update.
		/// </summary>
		protected DispatcherTimer DispatcherTimer { get; private set; }

		/// <summary>
		/// Interval to update the viewmodel in milliseconds.
		/// </summary>
		protected virtual double DispatcherInterval => _defaultDispatcherInterval;

		#endregion

		#region methods

		/// <summary>
		/// Start the updating of the viewmodel.
		/// </summary>
		protected void StartDynamicViewModel()
		{
			DispatcherTimer.Start();
		}

		/// <summary>
		/// Stop the updating of the viewmodel.
		/// </summary>
		protected void StopDynamicViewModel()
		{
			DispatcherTimer.Stop();
		}

		/// <summary>
		/// Implements update behaviour.
		/// </summary>
		/// <param name="sender">Sender Object</param>
		/// <param name="e">EventArgs</param>
		protected abstract void UpdateViewModel(object? sender, EventArgs e);

		#endregion

	}
}