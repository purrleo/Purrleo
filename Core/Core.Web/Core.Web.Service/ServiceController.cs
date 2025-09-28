//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp;
using Microsoft.AspNetCore.Http;

namespace Purrleo.Core.Web.Service
{
	/// <summary>
	/// Implements basic service controller functionaltiy.
	/// </summary>
	public abstract class ServiceController : WebController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ServiceController class.
		/// </summary>
		/// <param name="serviceObject">ServiceObject</param>
		/// <param name="context">HttpContext</param>
		public ServiceController(ServiceObject serviceObject, HttpContext context) : base(serviceObject, context) { }

		#endregion

	}
}