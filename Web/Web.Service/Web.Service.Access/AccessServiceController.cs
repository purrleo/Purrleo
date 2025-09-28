//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Microsoft.AspNetCore.Http;

namespace Purrleo.Web.Service.Access
{
	/// <summary>
	/// Implements controller functionality for AccessService controllers.
	/// </summary>
	public class AccessServiceController : ServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the AccessServiceController class.
		/// </summary>
		/// <param name="accessServiceObject">AccessServiceObject</param>
		/// <param name="context">HttpContext</param>
		public AccessServiceController(AccessServiceObject accessServiceObject, HttpContext context) : base(accessServiceObject, context) { }

		#endregion

	}
}