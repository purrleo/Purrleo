//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.Profiles
{
	/// <summary>
	/// Enumeration of profile action types.
	/// </summary>
	public enum ProfileActionType
	{

		/// <summary>
		/// Action Type to verify an email address.
		/// </summary>
		[StringValue("EMAIL_ACTION")]
		[DBValue("EMAIL_ACTION")]
		VerifyEmail,

		/// <summary>
		/// Action Type to reset a password.
		/// </summary>
		[StringValue("RESET_ACTION")]
		[DBValue("RESET_ACTION")]
		ResetPassword,

		/// <summary>
		/// Action Type to restore a profile.
		/// </summary>
		[StringValue("RESTORE_ACTION")]
		[DBValue("RESTORE_ACTION")]
		Restore

	}
}
