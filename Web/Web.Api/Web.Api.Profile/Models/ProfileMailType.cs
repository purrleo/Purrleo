//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.API.Profile.Models
{
	/// <summary>
	/// Enumeration of profile mail types in the database.
	/// </summary>
	public enum ProfileMailType
	{

		/// <summary>
		/// Profile Created Mail
		/// </summary>
		[StringValue("PRO_CREATED")]
		ProfileCreated,

		/// <summary>
		/// Profile Deleted Mail
		/// </summary>
		[StringValue("PRO_DELETED")]
		ProfileDeleted,

		/// <summary>
		/// Password Reset Mail
		/// </summary>
		[StringValue("PASSWORD_RESET")]
		PasswordReset,

		/// <summary>
		/// Email Changed Mail
		/// </summary>
		[StringValue("EMAIL_CHANGED")]
		EmailChange
	}
}