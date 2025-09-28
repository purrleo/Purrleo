//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Microsoft.AspNetCore.Http;

namespace Purrleo.Web.Service.Profile
{
	/// <summary>
	/// Implements controller functionality for ProfileService controllers.
	/// </summary>
	public abstract class ProfileServiceController : ServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ProfileSerivceController class.
		/// </summary>
		/// <param name="profileServiceObject">ProfileServiceObject</param>
		/// <param name="context">HttpContext</param>
		public ProfileServiceController(ProfileServiceObject profileServiceObject, HttpContext context) : base(profileServiceObject, context) { }

		#endregion

	}
}