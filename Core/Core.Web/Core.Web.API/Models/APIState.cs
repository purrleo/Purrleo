//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Core.Web.API.Models
{
	/// <summary>
	/// Enumeration of api-action states.
	/// </summary>
	public enum APIState
	{

		/// <summary>
		/// State result indicating success
		/// </summary>
		[StringValue("OK")]
		Ok,

		/// <summary>
		/// State result indicating failure
		/// </summary>
		[StringValue("ERROR")]
		Error,

		/// <summary>
		/// State result indicating timeout
		/// </summary>
		[StringValue("TIMEOUT")]
		Timeout,

		/// <summary>
		/// State result invalid data
		/// </summary>
		[StringValue("INVALID")]
		Invalid

	}
}