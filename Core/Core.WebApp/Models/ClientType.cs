//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Core.WebApp.Models
{
	/// <summary>
	/// Enumeration of registered client device types.
	/// </summary>
	public enum ClientType
	{

		/// <summary>
		/// Desktop viewport.
		/// </summary>
		[StringValue("desktop")]
		Desktop,

		/// <summary>
		/// Mobile viewport.
		/// </summary>
		[StringValue("mobile")]
		Mobile

	}
}