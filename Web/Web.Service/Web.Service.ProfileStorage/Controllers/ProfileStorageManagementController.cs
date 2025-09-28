//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Database.Models.InternalObjects;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Purrleo.Web.Service.ProfileStorage.Controllers
{
	/// <summary>
	/// Implements access endpoints.
	/// </summary>
	public sealed class ProfileStorageManagementController : ProfileStorageServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Access class.
		/// </summary>
		/// <param name="profileStorageServiceObject">ProfileStorageServiceObject</param>
		/// <param name="context">HttpContext</param>
		public ProfileStorageManagementController(ProfileStorageServiceObject profileStorageServiceObject, HttpContext context) : base(profileStorageServiceObject, context) { }

		#endregion

		#region methods

		/// <summary>
		/// Delete a specified storage from the database.
		/// </summary>
		public async Task DeleteProfileStores()
		{
			await ProfileStorageServiceObject.ExecuteJsonProcedure(this, Program.PURR002520);
		}
		
		/// <summary>
		/// Request a information about all of a given profiles storages from the database.
		/// </summary>
		public async Task GetProfileStoreInfo()
		{
			await ProfileStorageServiceObject.ExecuteJsonProcedure(this, Program.PURR002510);
		}

		#endregion

	}
}