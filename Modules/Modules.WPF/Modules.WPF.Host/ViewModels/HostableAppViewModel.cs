//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Hostable;
using Purrleo.Core.WPFApp.DataAccess;
using Purrleo.Core.WPFApp.Extensions.Controls;
using Purrleo.Core.WPFApp.Input;
using Purrleo.Modules.WPF.Host.Models;
using System.Threading.Tasks;
using System.Windows.Media;
using System;

namespace Purrleo.Modules.WPF.Host.ViewModels
{
    /// <summary>
    /// Implements generic viewmodel functionality for hosted applications.
    /// </summary>
    public abstract class HostableAppViewModel : DynamicViewModel
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the HostableViewModel class.
		/// </summary>
		public HostableAppViewModel()
		{
			InputPermitted = true;
		}

		#endregion

		#region members

		/// <summary>
		/// Lock object for controlled access to host processing.
		/// </summary>
		private object _hostLock = new object();

		/// <summary>
		/// Should the application be restarted after an exception.
		/// </summary>
		private bool _restartOnException;

		/// <summary>
		/// Hosted application as generic <see cref="Core.App.Hostable.HostableAppObject">HostableAppObject</see>
		/// </summary>
		public HostableAppObject HostableAppObject => HostableAppModel.HostableAppObject;

		/// <summary>
		/// Data model as generic HostableAppModel.
		/// </summary>
		public abstract HostableAppModel HostableAppModel { get; }

		#endregion

		#region bindable properties

		/// <summary>
		/// Gets a string representing the time the application has been running for.
		/// </summary>
		public TimeSpan? ActiveTime
		{
			get
			{
				if (Started != null)
				{
					return DateTime.Now - HostableAppObject.Started;
				}
				return null;
			}
		}

		/// <summary>
		/// Gets a string representing the creation time of the instance.
		/// </summary>
		public DateTime Created => HostableAppModel.Created;

		/// <summary>
		/// Gets the HostableApp icon.
		/// </summary>
		public ImageSource Icon
		{
			get
			{
				return ImageExtensions.FromBytes(HostableAppObject.Icon);
			}
		}

		/// <summary>
		/// Is the ViewModel locked for input.
		/// </summary>
		public bool InputPermitted { get; private set; }

		/// <summary>
		/// Gets the name of the HostableApp
		/// </summary>
		public string Name => HostableAppObject.Name;

		/// <summary>
		/// Gets the publisher of the HostableApp
		/// </summary>
		public string Publisher => HostableAppObject.Publisher;

		/// <summary>
		/// Gets or sets RestartOnException
		/// </summary>
		public bool RestartOnException
		{
			get
			{
				return _restartOnException;
			}
			set
			{
				_restartOnException = value;
				OnPropertyChanged(nameof(RestartOnException));
			}
		}

		/// <summary>
		/// Can the instance be started.
		/// </summary>
		public bool Startable => InputPermitted && !HostableAppObject.Active;

		/// <summary>
		/// Gets a command to start the hosted application.
		/// </summary>
		public Command StartCommand => new Command(x => _ = ProcessHost(() => HostableAppObject.StartHostAsync(), false));

		/// <summary>
		/// When was the instance started, null if not started.
		/// </summary>
		public DateTime? Started => HostableAppObject.Started;

		/// <summary>
		/// Can the instance be started.
		/// </summary>
		public bool Stoppable => InputPermitted && HostableAppObject.Active;

		/// <summary>
		/// Gets a command to stop the hosted application.
		/// </summary>
		public Command StopCommand => new Command(x => _ = ProcessHost(async () => await HostableAppObject.StopHostAsync()));

		/// <summary>
		/// When was the instance stopped, null if not stopped.
		/// </summary>
		public DateTime? Stopped => HostableAppObject.Stopped;

		#endregion

		#region methods

		/// <summary>
		/// Process the hosting of the application with the provided asynchronous call.
		/// </summary>
		/// <param name="taskFunc">Asynchronous call to run</param>
		protected async Task ProcessHost(Func<Task> taskFunc, bool wait = true)
		{
			lock (_hostLock)
			{
				if (!InputPermitted)
				{
					return;
				}
				InputPermitted = false;
				OnPropertyChangedForAll();
			}
			try
			{
				if (wait)
				{
					await taskFunc();
				}
				else
				{
					_ = taskFunc();
				}
			}
			catch (Exception ex)
			{
				_ = HostableAppObject.ErrorHandler?.Log(ex);
			}
			finally
			{
				InputPermitted = true;
				OnPropertyChangedForAll();
			}
		}

		/// <summary>
		/// Process the hosting of the application with the provided call.
		/// </summary>
		/// <param name="action">Call to run</param>
		protected Task ProcessHost(Action action)
		{
			lock (_hostLock)
			{
				if (!InputPermitted)
				{
					return Task.CompletedTask;
				}
				InputPermitted = false;
				OnPropertyChangedForAll();
			}
			try
			{
				action.Invoke();
			}
			catch (Exception ex)
			{
				_ = HostableAppObject.ErrorHandler?.Log(ex);
			}
			finally
			{
				InputPermitted = true;
				OnPropertyChangedForAll();
			}
			return Task.CompletedTask;
		}

		#endregion

	}
}