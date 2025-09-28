//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Extensions.Guid
{
	/// <summary>
	/// Implements Guid extending functionality.
	/// </summary>
	public static class GuidExtensions
	{

		#region methods

		/// <summary>
		/// Converts a Guid to a formatted string using the dedicated <see cref="GuidFormat"/> enumeration.
		/// </summary>
		/// <param name="guid">Guid Value</param>
		/// <param name="guidFormat">Format enumeration</param>
		/// <returns>String Value</returns>
		public static string ToFormatString(this System.Guid guid, GuidFormat guidFormat = GuidFormat.Default)
		{
			return guid.ToString(guidFormat.ToStringValue());
		}

		/// <summary>
		/// Converts a formatted string to a <see cref="System.Guid">Guid</see> using the dedicated <see cref="GuidFormat"/> enumeration.
		/// </summary>
		/// <param name="formatString">String Value</param>
		/// <param name="guidFormat">Format enumeration</param>
		/// <returns>Guid Value</returns>
		public static System.Guid FromFormatString(string formatString, GuidFormat guidFormat = GuidFormat.Default)
		{
			return System.Guid.ParseExact(formatString, guidFormat.ToStringValue());
		}

		#endregion

	}
}