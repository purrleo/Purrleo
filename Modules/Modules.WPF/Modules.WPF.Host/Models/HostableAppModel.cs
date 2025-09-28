//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Hostable;
using System;

namespace Purrleo.Modules.WPF.Host.Models
{
    /// <summary>
    /// Implements data model functionality for hosted applications.
    /// </summary>
    public abstract class HostableAppModel
    {

		#region contructors

		/// <summary>
		/// Initializes a new instance of the HostableModel class.
		/// </summary>
		public HostableAppModel()
        {
			Created = DateTime.Now;
		}

		#endregion

		#region members

		/// <summary>
		/// When was the instance created.
		/// </summary>
		public DateTime Created { get; }

		/// <summary>
		/// Hosted application as generic <see cref="Core.App.Hostable.HostableAppObject">HostableAppObject</see>
		/// </summary>
		public abstract HostableAppObject HostableAppObject { get; }

		/// <summary>
		/// Should the instance be restarted after an exception occurs.
		/// </summary>
		public bool RestartOnException { get; set; }

		#endregion

	}
}