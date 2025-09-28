//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Database.Models.InternalObjects;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Purrleo.Web.Service.Profile.Controllers
{
	/// <summary>
	/// Implements profile action endpoints.
	/// </summary>
	public sealed class ProfileActionController : ProfileServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="ProfileActionController"/> class.
		/// </summary>
		/// <param name="profileServiceObject">ProfileServiceObject</param>
		/// <param name="context">HttpContext</param>
		public ProfileActionController(ProfileServiceObject profileServiceObject, HttpContext context) : base(profileServiceObject, context) { }

		#endregion

		#region methods

		/// <summary>
		/// Execute a profile restore action.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task RestoreProfile()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002427);
		}
		
		/// <summary>
		/// Execute a profile password reset action.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task SubmitResetProfilePassword()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002428);
		}
		
		/// <summary>
		/// Execute a profile email verfiy action.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task VerifyProfileEmail()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002429);
		}

		#endregion

	}
}