//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Extensions.Guid
{
	/// <summary>
	/// Enumeration of supported GUID formats.
	/// </summary>
	public enum GuidFormat
	{

		/// <summary>
		/// Default UUID format "00000000-0000-0000-0000-000000000000".
		/// </summary>
		[StringValue("D")]
		Default,

		/// <summary>
		/// Default UUID format "00000000000000000000000000000000".
		/// </summary>
		[StringValue("N")]
		NoHyphens

	}
}
