//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Purrleo.Extensions.Enum;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Path = Purrleo.Web.API.Access.AccessAPIObject.Path;
using Purrleo.Web.Service.Access.Controllers;

namespace Purrleo.Web.Service.Access
{
	/// <summary>
	/// Implements API ProfileService functionality.
	/// </summary>
	public sealed partial class AccessServiceObject : ServiceObject
	{

		#region routing methods

		/// <summary>
		/// Route the application endpoints.
		/// </summary>
		/// <param name="app">AspNetCore WebApplication</param>
		protected override void Route(WebApplication app)
		{
			base.Route(app);
			app.MapGet(Path.CheckDatabase.ToStringValue(), async (HttpContext context) => { await CallAsync<AccessController>(context, "CheckDatabase"); });
			app.Map(Path.CheckWebSession.ToStringValue(), async (HttpContext context) => { await CallAsync<AccessController>(context, "CheckWebSession"); });
			app.MapPut(Path.CreateWebSession.ToStringValue(), async (HttpContext context) => { await CallAsync<AccessController>(context, "CreateWebSession"); });
			app.Map(Path.Login.ToStringValue(), async (HttpContext context) => { await CallAsync<AccessController>(context, "Login"); });
			app.Map(Path.LogoutWebSession.ToStringValue(), async (HttpContext context) => { await CallAsync<AccessController>(context, "LogoutWebSession"); });
		}

		#endregion

	}
}