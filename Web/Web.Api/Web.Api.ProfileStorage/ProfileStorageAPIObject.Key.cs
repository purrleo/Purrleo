//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.API.ProfileStorage
{
	/// <summary>
	/// Implements storage service API access.
	/// </summary>
	public sealed partial class ProfileStorageAPIObject : APIObject
	{
		/// <summary>
		/// Enumeration of commonly used ProfileStorageAPI data keys.
		/// </summary>
		public enum Key
		{

			/// <summary>
			/// DetLmDate data key.
			/// </summary>
			[StringValue("DETLMDATE")]
			DetLmDate,

			/// <summary>
			/// DetNo data key.
			/// </summary>
			[StringValue("DETNO")]
			DetNo,

			/// <summary>
			/// DetSize data key.
			/// </summary>
			[StringValue("DETSIZE")]
			DetSize,

			/// <summary>
			/// DtpSDesc data key.
			/// </summary>
			[StringValue("DTPSDESC")]
			DtpSDesc,

			/// <summary>
			/// FtyKey data key.
			/// </summary>
			[StringValue("FTYKEY")]
			FtyKey,

			/// <summary>
			/// ProEmail data key.
			/// </summary>
			[StringValue("PROEMAIL")]
			ProEmail,

			/// <summary>
			/// Stores data key.
			/// </summary>
			[StringValue("STORES")]
			Stores

		}
	}
}