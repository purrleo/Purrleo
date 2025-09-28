//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Modules.Logging
{
	/// <summary>
	/// Implements application logging functionality.
	/// </summary>
	public sealed partial class LoggingHandler
	{

		#region key-enumeration

		/// <summary>
		/// Enumeration of commonly used logging data-keys.
		/// </summary>
		public enum Key
		{

			/// <summary>
			/// LogDate
			/// </summary>
			[StringValue("LOGDATE")]
			LogDate,

			/// <summary>
			/// LtySDesc
			/// </summary>
			[StringValue("LTYSDESC")]
			LtySDesc

		}

		#endregion

	}
}
