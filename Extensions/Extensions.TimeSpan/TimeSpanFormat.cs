//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
namespace Purrleo.Extensions.TimeSpan
{
	/// <summary>
	/// Enumeration of all TimeSpan formats.
	/// </summary>
	public enum TimeSpanFormat
	{

		/// <summary>
		/// Hours Format [hhhhh:mm:ss]
		/// </summary>
		Hours,

		/// <summary>
		/// Days Format [ddddd hh:mm:ss]
		/// </summary>
		Days,

		/// <summary>
		/// Truncated Days Format [ddddd]
		/// </summary>
		DaysTrunc,

		/// <summary>
		/// Rounded Days Format [ddddd]
		/// </summary>
		DaysRound,

	}
}