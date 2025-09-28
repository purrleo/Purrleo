//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Purrleo.Extensions.Enum;
using Purrleo.Web.Service.Profile.Controllers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Path = Purrleo.Web.API.Profile.ProfileAPIObject.Path;

namespace Purrleo.Web.Service.Profile
{
	/// <summary>
	/// Implements API ProfileService functionality.
	/// </summary>
	public sealed partial class ProfileServiceObject : ServiceObject
	{

		#region routing methods

		/// <summary>
		/// Route the application endpoints.
		/// </summary>
		/// <param name="app">AspNetCore WebApplication</param>
		protected override void Route(WebApplication app)
		{
			base.Route(app);

			// Profile Management
			app.Map(Path.ChangeProfileEmail.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileManagementController>(context, "ChangeProfileEmail"); });
			app.Map(Path.ChangeProfilePassword.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileManagementController>(context, "ChangeProfilePassword"); });
			app.MapPut(Path.CreateProfile.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileManagementController>(context, "CreateProfile"); });
			app.Map(Path.DeleteProfile.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileManagementController>(context, "DeleteProfile"); });
			app.Map(Path.GetProfileData.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileManagementController>(context, "GetProfileData"); });
			app.Map(Path.RequestResetProfilePassword.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileManagementController>(context, "RequestResetProfilePassword"); });
			app.Map(Path.UpdateProfileData.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileManagementController>(context, "UpdateProfileData"); });

			// Profile Actions
			app.Map(Path.RestoreProfile.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileActionController>(context, "RestoreProfile"); });
			app.Map(Path.SubmitResetProfilePassword.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileActionController>(context, "SubmitResetProfilePassword"); });
			app.Map(Path.VerifyProfileEmail.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileActionController>(context, "VerifyProfileEmail"); });
		}

		#endregion

	}
}