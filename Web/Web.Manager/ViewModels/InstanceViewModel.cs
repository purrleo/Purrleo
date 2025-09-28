//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Hostable;
using Purrleo.Extensions.DateTime;
using Purrleo.Web.Manager.Attributes;
using Purrleo.Web.Manager.Models;
using Microsoft.OpenApi.Extensions;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Purrleo.Web.Manager.ViewModels
{
	/// <summary>
	/// Implements viewmodel functionality for the instance data-model.
	/// </summary>
	public class InstanceViewModel
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the InstanceViewModel class.
		/// </summary>
		/// <param name="type">Type of the managed instance</param>
		public InstanceViewModel(InstanceType type)
		{
			InstanceAttribute attr = type.GetAttributeOfType<InstanceAttribute>();
			if (attr == null)
			{
				throw new InvalidOperationException($"InstanceType {type} is missing InstanceAttribute.");
			}
			HostableAppConfig config = (HostableAppConfig)Activator.CreateInstance(attr.ConfigType)!;
			Instance = new Instance(type, config);
			CreateObject();
		}

		#endregion

		#region members

		/// <summary>The settings of the instance.</summary>
		private string _settings;

		/// <summary>
		/// Gets the Active state.
		/// </summary>
		public bool Active
		{
			get
			{
				if (Instance.Object == null)
				{
					return false;
				}
				return Instance.Object.Active;
			}
		}

		/// <summary>
		/// Gets the CanStop state.
		/// </summary>
		public bool CanStart
		{
			get
			{
				return !Active;
			}
		}

		/// <summary>
		/// Gets the CanStop state.
		/// </summary>
		public bool CanStop
		{
			get
			{
				return Active;
			}
		}

		/// <summary>
		/// Gets the CanStop state.
		/// </summary>
		public bool CanOpen
		{
			get
			{
				return !Active;
			}
		}

		/// <summary>
		/// Gets the CanStop state.
		/// </summary>
		public bool CanRemove
		{
			get
			{
				return !Active;
			}
		}

		/// <summary>
		/// Gets the Instance model.
		/// </summary>
		public Instance Instance { get; }

		/// <summary>
		/// Gets the Name.
		/// </summary>
		public string? Name
		{
			get
			{
				return Instance.Object?.Name;
			}
		}

		/// <summary>
		/// Gets or sets the settings.
		/// </summary>
		public string Settings
		{
			get
			{
				if (_settings == null)
				{
					_settings = Encoding.UTF8.GetString(Instance.Config.SettingsFile);
				}
				return _settings;
			}
			set
			{
				Instance.Config.SettingsFile = Encoding.UTF8.GetBytes(value);
			}
		}

		/// <summary>
		/// Gets the StartedString.
		/// </summary>
		public string StartedString
		{
			get
			{
				return Started?.ToFormatString() ?? "-";
			}
		}

		/// <summary>
		/// Gets the Started DateTime.
		/// </summary>
		public DateTime? Started
		{
			get
			{
				return Instance.Object?.Started;
			}
		}

		/// <summary>
		/// Gets the StartedString.
		/// </summary>
		public string StoppedString
		{
			get
			{
				return Started?.ToFormatString() ?? "-";
			}
		}

		/// <summary>
		/// Gets the Stopped DateTime.
		/// </summary>
		public DateTime? Stopped
		{
			get
			{
				return Instance.Object?.Stopped;
			}
		}

		#endregion

		#region methods

		/// <summary>
		/// Creates a new instance-object of given type.
		/// </summary>
		/// <exception cref="InvalidOperationException"></exception>
		public void CreateObject()
		{
			InstanceAttribute attr = Instance.Type.GetAttributeOfType<InstanceAttribute>();
			if (attr == null)
			{
				throw new InvalidOperationException($"InstanceType {Instance.Type} is missing InstanceAttribute.");
			}
			Instance.Object = (HostableAppObject)Activator.CreateInstance(attr.ObjectType, [ Instance.Config ])!;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public bool SaveSettings()
		{
			return false;
		}

		/// <summary>
		/// Start hosting the Instance.
		/// </summary>
		/// <exception cref="InvalidOperationException"></exception>
		public void StartThread()
		{
			if (Instance.Object == null)
			{
				throw new InvalidOperationException("Instance-Object has not been initialized!");
			}
			if (Instance.Object.Active)
			{
				throw new InvalidOperationException("Instance has already been started!");
			}
			Instance.Task = Task.Run(async () =>
			{
				 try
				 {
					 await Instance.Object.StartHostAsync();
				 }
				 catch (Exception ex)
				 {
					 Console.WriteLine($"Caught exception: {ex.Message}");
				 }
			});
		}

		/// <summary>
		/// Stop hosting the instance.
		/// </summary>
		/// <exception cref="InvalidOperationException"></exception>
		public async Task StopThread()
		{
			if (Instance.Object == null)
			{
				throw new InvalidOperationException($"Instance-Object has not been initialized!");
			}
			await Instance.Object.StopHostAsync();
			CreateObject();
		}

		/// <summary>
		/// Write a line to the instance's log.
		/// </summary>
		/// <param name="line">The line to write.</param>
		public void WriteLog(string line)
		{
			string log = Instance.Log;
			if (log == string.Empty)
			{
				log = $"[{DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.fffff")}] {line}";
			}
			else
			{
				log = log + "\n" + $"[{DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss.fffff")}] {line}"; ;
			}
		}

		#endregion

	}
}
