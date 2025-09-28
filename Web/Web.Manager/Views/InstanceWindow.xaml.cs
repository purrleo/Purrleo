//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Web.Manager.ViewModels;
using System.Windows;
using System;

namespace Purrleo.Web.Manager.Views
{
	/// <summary>
	/// Interaction logic for InstanceWindow.xaml
	/// </summary>
	public partial class InstanceWindow : Window
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="InstanceWindow"/> class.
		/// </summary>
		/// <param name="viewModel">The viewmodel</param>
		public InstanceWindow(InstanceViewModel viewModel)
		{
			DataContext = viewModel;
			InitializeComponent();
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the ViewModel.
		/// </summary>
		public InstanceViewModel ViewModel
		{
			get
			{
				return (InstanceViewModel)DataContext;
			}
		}

		#endregion

		#region

		/// <summary>
		/// 
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Cancel(object? sender, EventArgs e)
		{

		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Submit(object? sender, EventArgs e)
		{

		}

		#endregion

	}
}
