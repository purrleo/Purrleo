//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Core.Web.API.Models
{
	/// <summary>
	/// Enumeration of commonly used api-data keys.
	/// </summary>
	public enum APIKey
	{

		/// <summary>
		/// IPAddress key
		/// </summary>
		[StringValue("IPADDRESS")]
		IpAddress,

		/// <summary>
		/// Password key
		/// </summary>
		[StringValue("PWD")]
		Password,

		/// <summary>
		/// Path key
		/// </summary>
		[StringValue("PATH")]
		Path,

		/// <summary>
		/// State key
		/// </summary>
		[StringValue("STATE")]
		State,

		/// <summary>
		/// Username key
		/// </summary>
		[StringValue("USE")]
		Username,

		/// <summary>
		/// GUID key
		/// </summary>
		[StringValue("GUID")]
		Guid,

		/// <summary>
		/// ProId key
		/// </summary>
		[StringValue("PROID")]
		ProId,

		/// <summary>
		/// LoginType data key.
		/// </summary>
		[StringValue("LOGINTYPE")]
		LoginType

	}
}