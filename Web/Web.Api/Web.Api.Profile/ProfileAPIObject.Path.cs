//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.API.Profile
{
	/// <summary>
	/// Implements profile service API access.
	/// </summary>
	public sealed partial class ProfileAPIObject : APIObject
	{
		/// <summary>
		/// Enumeration of ProfileAPI endpoints.
		/// </summary>
		public enum Path
		{

			/// <summary>
			/// ChangeProfileEmail api endpoint.
			/// </summary>
			[StringValue("profile-management/change-profile-email")]
			ChangeProfileEmail,

			/// <summary>
			/// ChangeProfilePassword api endpoint.
			/// </summary>
			[StringValue("profile-management/change-profile-password")]
			ChangeProfilePassword,

			/// <summary>
			/// CreateProfile api endpoint.
			/// </summary>
			[StringValue("profile-management/create-profile")]
			CreateProfile,

			/// <summary>
			/// DeleteProfile api endpoint.
			/// </summary>
			[StringValue("profile-management/delete-profile")]
			DeleteProfile,

			/// <summary>
			/// GetProfileData api endpoint.
			/// </summary>
			[StringValue("profile-management/get-profile-data")]
			GetProfileData,

			/// <summary>
			/// RequestResetProfilePassword api endpoint.
			/// </summary>
			[StringValue("profile-management/request-reset-profile-password")]
			RequestResetProfilePassword,

			/// <summary>
			/// RestoreProfile api endpoint.
			/// </summary>
			[StringValue("profile-action/restore-profile")]
			RestoreProfile,

			/// <summary>
			/// SubmitResetProfilePassword api endpoint.
			/// </summary>
			[StringValue("profile-action/submit-reset-profile-password")]
			SubmitResetProfilePassword,

			/// <summary>
			/// UpdateProfileData api endpoint.
			/// </summary>
			[StringValue("profile-management/update-profile-data")]
			UpdateProfileData,

			/// <summary>
			/// VerifyProfileEmail api endpoint.
			/// </summary>
			[StringValue("profile-action/verify-profile-email")]
			VerifyProfileEmail

		}
	}
}