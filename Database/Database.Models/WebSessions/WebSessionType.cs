//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.WebSessions
{
	/// <summary>
	/// Enumeration of WebSessionTypes in the database.
	/// </summary>
	public enum WebSessionType
	{

		/// <summary>
		/// Website web session
		/// </summary>
		[StringValue("WEBSITE_SESSION")]
		[DBValue("WEBSITE_SESSION")]
		WebsiteSession

	}
}