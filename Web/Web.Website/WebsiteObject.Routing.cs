//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp;
using Purrleo.Extensions.Enum;
using Purrleo.Web.Website.Controllers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Purrleo.Web.Website
{
	/// <summary>
	/// Implements Website application handling functionality.
	/// </summary>
	public sealed partial class WebsiteObject : WebAppObject
	{

		#region routing methods

		/// <summary>
		/// Route the application enpoints.
		/// </summary>
		/// <param name="app">AspNetCore WebApplication</param>
		protected override void Route(WebApplication app)
		{
			base.Route(app);

			// MainController.cs
			app.MapGet(MainController.Path.CheckWebSession.ToStringValue(), async (HttpContext context) => { await CallAsync<MainController>(context, "CheckWebSession"); });
			app.MapPut(MainController.Path.CreateWebSession.ToStringValue(), async (HttpContext context) => { await CallAsync<MainController>(context, "CreateWebSession"); });
			app.MapGet(MainController.Path.GetForm.ToStringValue(), async (HttpContext context) => { await CallAsync<MainController>(context, "GetForm"); });
			app.MapGet(MainController.Path.GetLayoutView.ToStringValue(), async (HttpContext context) => { await CallAsync<MainController>(context, "GetLayoutView"); });
			app.MapGet(MainController.Path.GetLayout.ToStringValue(), async (HttpContext context) => { await CallAsync<MainController>(context, "GetLayout"); });
			app.MapGet(MainController.Path.Index.ToStringValue(), async (HttpContext context) => { await CallAsync<MainController>(context, "GetLayout"); });
			app.MapPost(MainController.Path.Logout.ToStringValue(), async (HttpContext context) => { await CallAsync<MainController>(context, "Logout"); });

			// ProfileController.cs
			app.MapPost(ProfileController.Path.ChangeProfileEmail.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "ChangeProfileEmail"); });
			app.MapPost(ProfileController.Path.ChangeProfilePassword.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "ChangeProfilePassword"); });
			app.MapPut(ProfileController.Path.CreateProfile.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "CreateProfile"); });
			app.MapPost(ProfileController.Path.DeleteProfile.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "DeleteProfile"); });
			app.MapGet(ProfileController.Path.GetProfileData.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "GetProfileData"); });
			app.MapPost(ProfileController.Path.RequestResetProfilePassword.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "RequestResetProfilePassword"); });
			app.MapPost(ProfileController.Path.UpdateProfileData.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "UpdateProfileData"); });
			app.MapGet(ProfileController.Path.RestoreProfile.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "RestoreProfile"); });
			app.MapPost(ProfileController.Path.SubmitResetProfilePassword.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "SubmitResetProfilePassword"); });
			app.MapGet(ProfileController.Path.VerifyProfileEmail.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileController>(context, "VerifyProfileEmail"); });

			// ResourceController.cs
			app.MapGet(ResourceController.Path.GetResource.ToStringValue(), async (HttpContext context) => { await CallAsync<ResourceController>(context, "GetResource"); });
			app.MapGet(ResourceController.Path.GetFavIcon.ToStringValue(), async (HttpContext context) =>
			{
				QueryString queryString = new QueryString("?file=favicon&type=ico");
				context.Request.QueryString = queryString;
				await CallAsync<ResourceController>(context, "GetResource");
			});
		}

		#endregion

	}
}