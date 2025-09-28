//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.Website.Controllers
{
	/// <summary>
	/// Implement profile website endpoints.
	/// </summary>
	public sealed partial class ProfileController : WebsiteController
	{
		/// <summary>
		/// Enumeration of implemented endpoints.
		/// </summary>
		public enum Path
		{

			/// <summary>
			/// Changes a profile's email.
			/// </summary>
			[StringValue("profile/change-profile-email")]
			ChangeProfileEmail,

			/// <summary>
			/// Changes a profile' password.
			/// </summary>
			[StringValue("profile/change-profile-password")]
			ChangeProfilePassword,

			/// <summary>
			/// Creates a new profile.
			/// </summary>
			[StringValue("profile/create-profile")]
			CreateProfile,

			/// <summary>
			/// Deletes an existing profile.
			/// </summary>
			[StringValue("profile/delete-profile")]
			DeleteProfile,

			/// <summary>
			/// Gets a profile's data.
			/// </summary>
			[StringValue("profile/get-profile-data")]
			GetProfileData,

			/// <summary>
			/// Request to reset a profile's password.
			/// </summary>
			[StringValue("profile/request-reset-profile-password")]
			RequestResetProfilePassword,

			/// <summary>
			/// Update a profile's data.
			/// </summary>
			[StringValue("profile/update-profile-data")]
			UpdateProfileData,

			/// <summary>
			/// Update a profile's data.
			/// </summary>
			[StringValue("profile/restore-profile")]
			RestoreProfile,

			/// <summary>
			/// Update a profile's data.
			/// </summary>
			[StringValue("profile/submit-reset-profile-password")]
			SubmitResetProfilePassword,

			/// <summary>
			/// Update a profile's data.
			/// </summary>
			[StringValue("profile/verify-profile-email")]
			VerifyProfileEmail

		}
	}
}