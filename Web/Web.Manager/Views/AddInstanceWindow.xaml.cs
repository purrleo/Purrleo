//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Web.Manager.Models;
using Purrleo.Web.Manager.ViewModels;
using System.Windows;
using System;

namespace Purrleo.Web.Manager.Views
{
	/// <summary>
	/// Interaction logic for AddInstanceWindow.xaml
	/// </summary>
	public partial class AddInstanceWindow : Window
	{

		/// <summary>
		/// Initializes a new instance of the <see cref="AddInstanceWindow"/> class.
		/// </summary>
		/// <param name="mainWindowViewModel"></param>
		public AddInstanceWindow(MainWindow mainWindow)
		{
			ViewModel = new AddInstanceViewModel(mainWindow.ViewModel);
			InitializeComponent();
		}

		#region members

		/// <summary>
		/// Gets or sets the Result.
		/// </summary>
		public InstanceType? Result { get; private set; }

		/// <summary>
		/// Gets or sets the ViewModel.
		/// </summary>
		public AddInstanceViewModel ViewModel
		{
			get
			{
				return (AddInstanceViewModel)DataContext;
			}
			private set
			{
				DataContext = value;
			}
		}

		#endregion

		#region methods

		/// <summary>
		/// Cancel the selection.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Cancel(object? sender, EventArgs e)
		{
			DialogResult = false;
			Close();
		}

		/// <summary>
		/// Submit the selection.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void Ok(object? sender, EventArgs e)
		{
			Result = ViewModel.SelectedValue;
			DialogResult = true;
			Close();
		}

		#endregion

	}
}