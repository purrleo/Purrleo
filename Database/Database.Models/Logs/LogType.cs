//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.Logs
{
	/// <summary>
	/// Enumeration of LogTypes.
	/// </summary>
	public enum LogType
	{

		/// <summary>
		/// Session Log for the ProfileService
		/// </summary>
		[StringValue("PROSERV_SESSION")]
		[DBValue("PROSERV_SESSION")]
		ProfileServiceSession,

		/// <summary>
		/// Session Log for the ProfileService
		/// </summary>
		[StringValue("PROSTOSERV_SESSION")]
		[DBValue("PROSTOSERV_SESSION")]
		ProfileStorageServiceSession,

		/// <summary>
		/// Session Log for the Website
		/// </summary>
		[StringValue("WEBSITE_SESSION")]
		[DBValue("WEBSITE_SESSION")]
		WebsiteSession

	}
}
