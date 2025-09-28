//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WPFApp;
using Purrleo.Web.Manager.ViewModels;
using System.Windows.Controls;
using System;

namespace Purrleo.Web.Manager.Views
{
	/// <summary>
	/// Interaction logic for InstanceView.xaml
	/// </summary>
	public partial class InstanceView : UserControl
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="InstanceView"/> class.
		/// </summary>
		/// <param name="mainWindow">The parent MainWindow</param>
		/// <param name="viewModel">The viewmodel</param>
		public InstanceView(MainWindow mainWindow, InstanceViewModel viewModel)
		{
			MainWindow = mainWindow;
			ViewModel = viewModel;
			InitializeComponent();
		}

		#endregion

		#region members

		public MainWindow MainWindow { get; }

		/// <summary>
		/// Gets the ViewModel.
		/// </summary>
		public InstanceViewModel ViewModel
		{
			get
			{
				return (InstanceViewModel)DataContext;
			}
			private set
			{
				DataContext = value;
			}
		}

		#endregion

		#region input methods

		/// <summary>
		/// Starts the instance.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		public void Start(object? sender, EventArgs e)
		{
			ViewModel.WriteLog(WPFApp.GetResourceText("Message.StartInstance"));
			ViewModel.StartThread();
		}

		/// <summary>
		/// Stops the instance.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		public void Stop(object? sender, EventArgs e)
		{
			ViewModel.WriteLog(WPFApp.GetResourceText("Message.StopInstance"));
			_ = ViewModel.StopThread();
		}

		/// <summary>
		/// Opens a detailed instance view.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		public void Open(object? sender, EventArgs e)
		{
			var window = new InstanceWindow(ViewModel);
			bool? result = window.ShowDialog();
		}

		/// <summary>
		/// Removes the instance from the current profile.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		public void Remove(object? sender, EventArgs e)
		{
			MainWindow.RemoveInstance(this);
		}

		#endregion

	}
}
