//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;
using System.Globalization;

namespace Purrleo.Extensions.DateTime
{
	/// <summary>
	/// Implements DateTime extending functionality.
	/// </summary>
	public static class DateTimeExtensions
	{

		#region methods

		/// <summary>
		/// Converts a DateTime to formatted display string using a format based on localization.
		/// </summary>
		/// <param name=""></param>
		/// <param name="dateTimeFormat"></param>
		/// <returns></returns>
		public static string ToDisplayString(this System.DateTime dateTime, DateTimeFormat dateTimeFormat = DateTimeFormat.DateTime)
		{
			switch (dateTimeFormat)
			{
				case DateTimeFormat.DateTime:
					return
						dateTime.ToString(CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern) +
						" " +
						dateTime.ToString(CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern);
				case DateTimeFormat.Date:
					return dateTime.ToString(CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern);
				case DateTimeFormat.Time:
					return dateTime.ToString(CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern);
				default:
					return dateTime.ToFormatString(dateTimeFormat);
			}
		}

		/// <summary>
		/// Converts a DateTime to a formatted string using the dedicated <see cref="DateTimeFormat"/> enumeration.
		/// </summary>
		/// <param name="dateTime">DateTime value</param>
		/// <param name="dateTimeFormat">Format enumeration</param>
		/// <returns></returns>
		public static string ToFormatString(this System.DateTime dateTime, DateTimeFormat dateTimeFormat = DateTimeFormat.DateTime)
		{
			return dateTime.ToString(dateTimeFormat.ToStringValue());
		}

		/// <summary>
		/// Converts a formatted string to a <see cref="System.DateTime">DateTime</see> using the dedicated <see cref="DateTimeFormat"/> enumeration.
		/// </summary>
		/// <param name="formatString">String value</param>
		/// <param name="dateTimeFormat">Format enumeration</param>
		/// <returns></returns>
		public static System.DateTime FromFormatString(string formatString, DateTimeFormat dateTimeFormat = DateTimeFormat.DateTime)
		{
			return System.DateTime.ParseExact(formatString, dateTimeFormat.ToStringValue(), null);
		}

		#endregion

	}
}