//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Web.Manager.Models;
using Purrleo.Web.Manager.ViewModels;
using System.Collections.Generic;
using System.Windows;
using System;


namespace Purrleo.Web.Manager.Views
{
	/// <summary>
	/// Implements main window functionality.
	/// </summary>
	public partial class MainWindow : Window
	{

		#region contructors

		/// <summary>
		/// Initializes a new instance of the MainWindow class.
		/// </summary>
		public MainWindow()
		{
			InstanceViews = new List<InstanceView>();
			ViewModel = new MainWindowViewModel();
			InitializeComponent();
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the InstanceViews.
		/// </summary>
		public List<InstanceView> InstanceViews { get; }

		/// <summary>
		/// Gets or sets the ViewModel
		/// </summary>
		public MainWindowViewModel ViewModel
		{
			get
			{
				return (MainWindowViewModel)DataContext;
			}
			private set
			{
				DataContext = value;
			}
		}

		#endregion

		#region util methods

		/// <summary>
		/// Remove an  
		/// </summary>
		/// <param name="view"></param>
		public void RemoveInstance(InstanceView view)
		{
			InstanceViews.Remove(view);
			InstanceWrapPanel.Children.Remove(view);
			ViewModel.RemoveInstance(view.ViewModel);
		}

		#endregion

		#region input methods

		/// <summary>
		/// Prompts the user to add an instance to the current loadout.
		/// </summary>
		private void AddInstance(object? sender, EventArgs e)
		{
			var window = new AddInstanceWindow(this);
			bool? dialogResult = window.ShowDialog();
			InstanceType? result = window.Result;
			if (dialogResult == true && result != null)
			{
				var vm = ViewModel.AddInstance((InstanceType)result);
				var view = new InstanceView(this, vm);
				InstanceViews.Add(view);
				InstanceWrapPanel.Children.Add(view);
			}
		}

		/// <summary>
		/// Prompts the user to load an instance profile.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void LoadInstanceProfile(object? sender, EventArgs e)
		{
			var window = new LoadInstanceProfileWindow();
			bool? dialogResult = window.ShowDialog();
			var profile = window.Result;
			if (dialogResult == true && profile != null)
			{
				ViewModel.SetProfile(profile);
			}
		}

		/// <summary>
		/// Prompts the user to save an instance profile.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void SaveInstanceProfile(object? sender, EventArgs e)
		{
			var window = new SaveInstanceProfileWindow(ViewModel.GetProfile());
			bool? dialogResult = window.ShowDialog();
		}

		/// <summary>
		/// Starts all instances.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void StartAllInstances(object? sender, EventArgs e)
		{
			foreach (InstanceViewModel vm in ViewModel.InstanceViewModels)
			{
				if (vm.CanStart)
				{
					vm.StartThread();
				}
			}
		}

		/// <summary>
		/// Stops all instances.
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void StopAllInstances(object? sender, EventArgs e)
		{
			foreach (InstanceViewModel vm in ViewModel.InstanceViewModels)
			{
				if (vm.CanStart)
				{
					_ = vm.StopThread();
				}
			}
		}

		#endregion

	}
}

