//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Modules.WPF.Host.ViewModels;
using System.Windows.Controls;

namespace Purrleo.Modules.WPF.Host.Views
{
	/// <summary>
	/// Implements display functionality for hostable apps.
	/// </summary>
	public abstract class HostableAppDisplay : UserControl
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the HostableAppDisplay class.
		/// </summary>
		public HostableAppDisplay() { }

		#endregion

		#region

		/// <summary>
		/// Gets the ViewModel as generic HostableAppViewModel
		/// </summary>
		public abstract HostableAppViewModel HostableAppViewModel { get; }

		#endregion

	}
}