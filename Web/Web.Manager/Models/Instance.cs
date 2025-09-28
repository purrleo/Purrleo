//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App.Hostable;
using System.Threading.Tasks;

namespace Purrleo.Web.Manager.Models
{
	/// <summary>
	/// Datamodel for an instance.
	/// </summary>
    public class Instance
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="Instance"> class.
		/// </summary>
		public Instance(InstanceType type, HostableAppConfig config)
		{
			Config = config;
			Type = type;
		}

		#endregion

		#region members

		/// <summary>
		/// Hosted Object instances cofiguration.
		/// </summary>
        public HostableAppConfig Config { get; set; }

		/// <summary>
		/// Gets or sets the Log.
		/// </summary>
		public string? Log { get; set; }

		/// <summary>
		/// Hosted Object instance.
		/// </summary>
		public HostableAppObject? Object { get; set; }

		/// <summary>
		/// Enumeration of ínstancetype.
		/// </summary>
		public InstanceType Type { get; set; }

		/// <summary>
		/// Gets or sets the instance task.
		/// </summary>
		public Task? Task { get; set; }

		#endregion

	}
}