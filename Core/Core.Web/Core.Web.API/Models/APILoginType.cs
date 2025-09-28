//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Core.Web.API.Models
{
	/// <summary>
	/// Enumeration of login types.
	/// </summary>
	public enum APILoginType
	{

		/// <summary>
		/// Login using a username and a password.
		/// </summary>
		[StringValue("USEPWD")]
		UsernamePassword,

		/// <summary>
		/// Login using a websession guid.
		/// </summary>
		[StringValue("WEBSESSION")]
		WebSessionGuid

	}
}
