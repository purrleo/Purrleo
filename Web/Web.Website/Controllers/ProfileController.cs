//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.WebApp.Extensions;
using Purrleo.Extensions.JObject;
using Purrleo.Web.API.Profile;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Threading.Tasks;


namespace Purrleo.Web.Website.Controllers
{
	/// <summary>
	/// Implements profile controller functionality.
	/// </summary>
	public sealed partial class ProfileController : WebsiteController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Profile class.
		/// </summary>
		/// <param name="websiteObject">WebsiteObject</param>
		/// <param name="context">HttpContext</param>
		public ProfileController(WebsiteObject websiteObject, HttpContext context) : base (websiteObject, context) { }

		#endregion

		#region members

		/// <summary>
		/// Gets the ProfileAPI.
		/// </summary>
		private ProfileAPIObject ProfileAPI
		{ 
			get
			{
				return WebsiteObject.GetAPI<ProfileAPIObject>();
			}
		}

		#endregion

		#region methods

		/// <summary>
		/// Execute a profile api post method and write the response.
		/// </summary>
		/// <param name="path">Path</param>
		/// <param name="request">Json Post Request</param>
		private async Task Post(ProfileAPIObject.Path path, JObject request)
		{
			SetSessionData(request);
			JObject result = await ProfileAPI.PostAsync(path, request);
			await WriteJsonResponseAsync(result);
		}

		/// <summary>
		/// Execute a profile api put method and write the response.
		/// </summary>
		/// <param name="path">Path</param>
		/// <param name="request">Json Put Request</param>
		private async Task Put(ProfileAPIObject.Path path, JObject request)
		{
			SetSessionData(request);
			JObject result = await ProfileAPI.PutAsync(path, request);
			await WriteJsonResponseAsync(result);
		}

		#endregion

		#region profile management endpoints

		/// <summary>
		/// Execute a ChangeProfileEmail post-action.
		/// </summary>
		public async Task ChangeProfileEmail()
		{
			await Post(ProfileAPIObject.Path.ChangeProfileEmail, await Request.ReadBodyToJson());
		}

		/// <summary>
		/// Execute a ChangeProfilePassword post-action.
		/// </summary>
		public async Task ChangeProfilePassword()
		{
			await Post(ProfileAPIObject.Path.ChangeProfilePassword, await Request.ReadBodyToJson());
		}

		/// <summary>
		/// Execute a CreateProfile put-action.
		/// </summary>
		public async Task CreateProfile()
		{
			await Put(ProfileAPIObject.Path.CreateProfile, await Request.ReadBodyToJson());
		}

		/// <summary>
		/// Execute a DeleteProfile post-action.
		/// </summary>
		public async Task DeleteProfile()
		{
			await Post(ProfileAPIObject.Path.DeleteProfile, await Request.ReadBodyToJson());
		}

		/// <summary>
		/// Execute a GetProfileData post-action.
		/// </summary>
		public async Task GetProfileData()
		{
			await Post(ProfileAPIObject.Path.GetProfileData, new JObject());
		}

		/// <summary>
		/// Execute a RequestResetProfilePassword post-action.
		/// </summary>
		public async Task RequestResetProfilePassword()
		{
			await Post(ProfileAPIObject.Path.RequestResetProfilePassword, await Request.ReadBodyToJson());
		}

		/// <summary>
		/// Execute a UpdateProfileData post-action.
		/// </summary>
		public async Task UpdateProfileData()
		{
			await Post(ProfileAPIObject.Path.UpdateProfileData, await Request.ReadBodyToJson());
		}

		#endregion

		#region profile action endpoints

		/// <summary>
		/// Get the query-parameters from a action request.
		/// </summary>
		/// <param name="actionKey">Action key</param>
		/// <returns>Read success state</returns>
		private bool GetActionParameters(out string actionKey)
		{
			string? actionKeyString = GetQueryParameter(Key.ActionKey);
			if (actionKeyString == null)
			{
				actionKey = string.Empty;
				return false;
			}
			actionKey = actionKeyString;
			return true;
		}

		/// <summary>
		/// Restore a profile.
		/// </summary>
		public async Task RestoreProfile()
		{
			if (!GetActionParameters(out string actionKey))
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			JObject request = new JObject();
			request.SetEnum(ProfileAPIObject.Key.PfaActionKey, actionKey);
			APIState result = await ProfileAPI.PostStateAsync(ProfileAPIObject.Path.RestoreProfile, request);
			if (result == APIState.Ok)
			{
				await WriteViewResponseAsync(LoadForm("forms/restore-profile-success"));
			}
			else
			{
				await WriteViewResponseAsync(LoadForm("forms/restore-profile-failure"));
			}
		}

		/// <summary>
		/// Reset a profiles password.
		/// </summary>
		public async Task SubmitResetProfilePassword()
		{
			if (!GetActionParameters(out string actionKey))
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			JObject request = await Request.ReadBodyToJson();
			request.SetEnum(ProfileAPIObject.Key.PfaActionKey, actionKey);
			APIState result = await ProfileAPI.PostStateAsync(ProfileAPIObject.Path.SubmitResetProfilePassword, request);
			await WriteJsonResponseAsync(result);
		}

		/// <summary>
		/// Verify profile email.
		/// </summary>
		public async Task VerifyProfileEmail()
		{
			if (!GetActionParameters(out string actionKey))
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			JObject request = new JObject();
			request.SetEnum(ProfileAPIObject.Key.PfaActionKey, actionKey);
			APIState result = await ProfileAPI.PostStateAsync(ProfileAPIObject.Path.VerifyProfileEmail, request);
			if (result == APIState.Ok)
			{
				await WriteViewResponseAsync(LoadForm("verify-profile-email-success"));
			}
			else
			{
				await WriteViewResponseAsync(LoadForm("verify-profile-email-failure"));
			}
		}

		#endregion

	}
}