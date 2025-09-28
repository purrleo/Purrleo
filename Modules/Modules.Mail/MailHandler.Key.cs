//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Modules.Mail
{
	/// <summary>
	/// Implements mailing automation functionality.
	/// </summary>
	public sealed partial class MailHandler
	{

		#region key-enumeration

		/// <summary>
		/// Enumeration of commonly used mail data-keys.
		/// </summary>
		public enum MailKey
		{

			/// <summary>
			/// ProId data key
			/// </summary>
			[StringValue("PROID")]
			ProId,

			/// <summary>
			/// MtyKey data key
			/// </summary>
			[StringValue("MTYKEY")]
			MtyKey,

			/// <summary>
			/// PatSDesc data key
			/// </summary>
			[StringValue("PATSDESC")]
			PatSDesc,

			/// <summary>
			/// PfaActionKey data key
			/// </summary>
			[StringValue("ACTIONKEY")]
			PfaActionKey,

		}

		#endregion

	}
}