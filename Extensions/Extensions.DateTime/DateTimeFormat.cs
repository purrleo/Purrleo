//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Extensions.DateTime
{
	/// <summary>
	/// Enumeration of <see href="https://en.wikipedia.org/wiki/ISO_8601">ISO 8601</see> compliant formats.
	/// </summary>
	public enum DateTimeFormat
	{

		/// <summary>
		/// ISO 8601 DateTime format <b>yyyy-MM-ddTHH:mm:ss</b>
		/// </summary>
		[StringValue("yyyy-MM-ddTHH:mm:ss")]
		DateTime,

		/// <summary>
		/// ISO 8601 Date <b>yyyy-MM-dd</b>.
		/// </summary>
		[StringValue("yyyy-MM-dd")]
		Date,

		/// <summary>
		/// ISO 8601 Time <b>HH:mm:ss</b>.
		/// </summary>
		[StringValue("HH:mm:ss")]
		Time,

		/// <summary>
		/// ISO 8601 Timestamp <b>yyyy-MM-ddTHH:mm:ss.fffff</b>.
		/// </summary>
		[StringValue("yyyy-MM-ddTHH:mm:ss.fffff")]
		TimeStamp,

		/// <summary>
		/// ISO 8601 Year <b>yyyy</b>.
		/// </summary>
		[StringValue("yyyy")]
		Year

	}
}