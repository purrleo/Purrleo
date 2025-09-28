//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp.Extensions;
using Purrleo.Core.WebApp.Models;
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.Web.API;
using Purrleo.Extensions.JObject;
using Purrleo.Web.API.Access;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System.Net;
using System.Threading.Tasks;
using System;

namespace Purrleo.Web.Website.Controllers
{
	/// <summary>
	/// Implements main website endpoints.
	/// </summary>
	public sealed partial class MainController : WebsiteController
	{

		#region constructor

		/// <summary>
		/// Initializes a new instance of the <see cref="MainController"/> class.
		/// </summary>
		/// <param name="websiteObject">WebsiteObject</param>
		/// <param name="context">HttpContext</param>
		public MainController(WebsiteObject websiteObject, HttpContext context) : base(websiteObject, context) { }

		#endregion

		#region members

		/// <summary>
		/// Gets the AccessAPIObject.
		/// </summary>
		public AccessAPIObject AccessAPIObject
		{
			get
			{
				return WebsiteObject.GetAPI<AccessAPIObject>();
			}
		}

		#endregion

		#region endpoints

		/// <summary>
		/// Checks a websession.
		/// </summary>
		public async Task CheckWebSession()
		{
			JObject request = new JObject();
			string? sessionGuid = SessionGuidString;
			if (sessionGuid == null)
			{
				await WriteJsonResponseAsync(APIState.Invalid);
				return;
			}
			request.SetEnum(APIKey.Guid, GetCookie(Key.Guid, false));
			JObject result = await AccessAPIObject.PutAsync(AccessAPIObject.Path.CheckWebSession, request);
			if (APIObject.GetAPIState(result) != APIState.Ok && !string.IsNullOrEmpty(sessionGuid))
			{
				DeleteCookie(Key.Guid);
			}
			await WriteJsonResponseAsync(result);
		}

		/// <summary>
		/// Create a new websession.
		/// </summary>
		public async Task CreateWebSession()
		{
			JObject request = await Request.ReadBodyToJson();
			JObject result = await AccessAPIObject.PutAsync(AccessAPIObject.Path.CreateWebSession, request);
			if (APIObject.GetAPIState(result) == APIState.Ok)
			{
				string? guid = result.GetEnum<string, APIKey>(APIKey.Guid);
				if (guid == null)
				{
					await WriteStateResponseAsync(HttpStatusCode.InternalServerError);
					return;
				}
				SetCookie(Key.Guid, guid);
				await WriteJsonResponseAsync(APIState.Ok);
				return;
			}
			await WriteJsonResponseAsync(APIState.Error);
		}

		/// <summary>
		/// Request a profile form.
		/// </summary>
		public async Task GetForm()
		{
			string? formName = GetQueryParameter(Key.Form);
			if (string.IsNullOrEmpty(formName))
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			try
			{
				await WriteViewResponseAsync(LoadForm(formName));
			}
			catch (Exception ex)
			{
				_ = WebsiteObject.ErrorHandler.Log(ex);
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
			}
		}

		/// <summary>
		/// Gets a dynamic view for the layout.
		/// </summary>
		public async Task GetLayoutView()
		{
			string? viewName = GetQueryParameter(Key.View);
			if (string.IsNullOrEmpty(viewName))
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			try
			{
				string html = GetHtml($"layout/{viewName}");
				JObject localization = GetLocalization($"layout/{viewName}");
				try
				{
					ReplaceHtmlItems(ref html, localization);
					await WriteTextResponseAsync(html, MimeType.Html);
				}
				catch (Exception ex)
				{
					_ = WebsiteObject.ErrorHandler.Log(ex);
					await WriteStateResponseAsync(HttpStatusCode.InternalServerError);
					return;
				}
			}
			catch (Exception ex)
			{
				_ = WebsiteObject.ErrorHandler.Log(ex);
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
		}

		/// <summary>
		/// Returns the layout for the dynamic views.
		/// </summary>
		public async Task GetLayout()
		{
			string html = GetHtml($"layout");
			ReplaceHtmlItems(ref html, GetLocalization("layout"));
			await WriteViewResponseAsync(html);
		}

		/// <summary>
		/// Logout from the current websession.
		/// </summary>
		public async Task Logout()
		{
			string? guid = GetCookie(Key.Guid);
			if (guid != null)
			{
				APIState state = await AccessAPIObject.LogoutWebSession(guid);
				DeleteCookie(Key.Guid);
			}
			await WriteJsonResponseAsync(APIState.Ok);
		}

		#endregion

	}
}