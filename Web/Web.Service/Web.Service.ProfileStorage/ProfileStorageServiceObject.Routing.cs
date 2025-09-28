 //-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Purrleo.Extensions.Enum;
using Purrleo.Web.Service.ProfileStorage.Controllers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Path = Purrleo.Web.API.ProfileStorage.ProfileStorageAPIObject.Path;

namespace Purrleo.Web.Service.ProfileStorage
{
	/// <summary>
	/// Implements API ProfileStorageService functionality.
	/// </summary>
	public sealed partial class ProfileStorageServiceObject : ServiceObject
	{

		#region routing methods

		/// <summary>
		/// Route the application enpoints.
		/// </summary>
		/// <param name="app">AspNetCore WebApplication</param>
		protected override void Route(WebApplication app)
		{
			base.Route(app);
			app.Map(Path.DeleteProfileStores.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileStorageManagementController>(context, "DeleteProfileStores"); });
			app.Map(Path.GetProfileStoreInfo.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileStorageManagementController>(context, "GetProfileStoreInfo"); });
			app.Map(Path.DownloadProfileStore.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileStorageTransferController>(context, "DownloadProfileStore"); });
			app.Map(Path.UploadProfileStore.ToStringValue(), async (HttpContext context) => { await CallAsync<ProfileStorageTransferController>(context, "UploadProfileStore"); });
		}

		#endregion

	}
}