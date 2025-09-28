//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Extensions.TimeSpan
{
	/// <summary>
	/// Implements TimeSpan extending functionality.
	/// </summary>
	public static class TimeSpanExtensions
	{

		#region methods

		/// <summary>
		/// Convert a <see cref="System.TimeSpan">TimeSpan</see> to a given string format.
		/// </summary>
		public static string ToFormatString(System.TimeSpan timeSpan, TimeSpanFormat timeSpanFormat = TimeSpanFormat.Days)
		{
			switch (timeSpanFormat)
			{
				case TimeSpanFormat.Hours:
					return
						((int)timeSpan.TotalHours).ToString().PadLeft(2, '0') + ":" +
						(timeSpan.Minutes).ToString().PadLeft(2, '0') + ":" +
						(timeSpan.Seconds).ToString().PadLeft(2, '0');
				case TimeSpanFormat.Days:
					return
						((int)timeSpan.TotalDays).ToString().PadLeft(2, '0') + " " +
						(timeSpan.Hours).ToString().PadLeft(2, '0') + ":" +
						(timeSpan.Minutes).ToString().PadLeft(2, '0') + ":" +
						(timeSpan.Seconds).ToString().PadLeft(2, '0');
				case TimeSpanFormat.DaysTrunc:
					return $"{(int)timeSpan.TotalDays}";
				case TimeSpanFormat.DaysRound:
					return $"{(int)(Math.Round(timeSpan.TotalDays))}";
				default:
					throw new NotImplementedException();
			}
		}

		#endregion

	}
}