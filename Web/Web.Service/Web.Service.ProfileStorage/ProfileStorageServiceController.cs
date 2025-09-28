//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Microsoft.AspNetCore.Http;

namespace Purrleo.Web.Service.ProfileStorage
{
	/// <summary>
	/// Implements controller functionality for ProfileStorageService controllers.
	/// </summary>
	public class ProfileStorageServiceController : ServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ProfileStorageServiceController class.
		/// </summary>
		/// <param name="profileStorageServiceObject">ProfileStorageServiceObject</param>
		/// <param name="context">HttpContext</param>
		public ProfileStorageServiceController(ProfileStorageServiceObject profileStorageServiceObject, HttpContext context) : base(profileStorageServiceObject, context) { }

		#endregion

	}
}
