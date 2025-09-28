//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.Service;
using Purrleo.Database.Models.InternalObjects;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Purrleo.Web.Service.Access.Controllers
{
	/// <summary>
	/// Implements profile action endpoints.
	/// </summary>
	public class AccessController : AccessServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="AccessController"/> class.
		/// </summary>
		/// <param name="accessServiceObject">AccessServiceObject</param>
		/// <param name="context">HttpContext</param>
		public AccessController(AccessServiceObject accessServiceObject, HttpContext context) : base(accessServiceObject, context) { }

		#endregion

		#region methods

		/// <summary>
		/// Check the database.
		/// </summary>
		public async Task CheckDatabase()
		{
			await ServiceObject.ExecuteGetProcedure(Application.Service, this, Program.PURR002314);
		}

		/// <summary>
		/// Check a websession by given Profile-Id and Guid.
		/// </summary>
		public async Task CheckWebSession()
		{
			await AccessServiceObject.ExecuteJsonProcedure(this, Program.PURR002313);
		}

		/// <summary>
		/// Create a new websession of given type.
		/// </summary>
		public async Task CreateWebSession()
		{
			await AccessServiceObject.ExecuteJsonProcedure(this, Program.PURR002312);
		}

		/// <summary>
		/// Login using a given method.
		/// </summary>
		public async Task Login()
		{
			await AccessServiceObject.ExecuteJsonProcedure(this, Program.PURR002304);
		}

		/// <summary>
		/// Logout an existing websession.
		/// </summary>
		public async Task LogoutWebSession()
		{
			await AccessServiceObject.ExecuteJsonProcedure(this, Program.PURR002316);
		}

		#endregion

	}
}