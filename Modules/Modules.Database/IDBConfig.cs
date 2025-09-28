//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
namespace Purrleo.Modules.Database
{
	/// <summary>
	/// ResourceProvider interface for implementing projects.
	/// </summary>
	public interface IDBConfig
	{

		#region members

		/// <summary>
		/// Database Url
		/// </summary>
		public string DBAddress { get; }
		
		/// <summary>
		/// User name
		/// </summary>
		public string DBUsername { get; }
		
		/// <summary>
		/// User password
		/// </summary>
		public string DBPassword { get; }
		
		/// <summary>
		/// Database schema
		/// </summary>
		public string DBSchema { get; }
		
		/// <summary>
		/// Database Port
		/// </summary>
		public int DBPort { get; }
		
		/// <summary>
		/// Connection volume
		/// </summary>
		public int DBVolume { get; }

		#endregion

	}
}