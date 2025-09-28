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
    /// Interaction logic for InstanceProfilesWindow.xaml
    /// </summary>
    public partial class LoadInstanceProfileWindow : Window
    {

        #region constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LoadInstanceProfileWindow"/> class.
        /// </summary>
        public LoadInstanceProfileWindow()
        {
			ViewModel = new LoadInstanceProfileViewModel();
			InitializeComponent();
        }

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the Result.
		/// </summary>
		public InstanceProfile? Result { get; private set; }

		/// <summary>
		/// Gets or sets the ViewModel.
		/// </summary>
		public LoadInstanceProfileViewModel ViewModel
        {
            get
            {
                return (LoadInstanceProfileViewModel)DataContext;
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