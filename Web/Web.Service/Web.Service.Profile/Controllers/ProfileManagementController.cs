//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Database.Models.InternalObjects;
using Purrleo.Database.Models.Profiles;
using Purrleo.Web.API.Profile.Models;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Purrleo.Web.Service.Profile.Controllers
{
    /// <summary>
    /// Implements profile writing endpoints.
    /// </summary>
	public sealed class ProfileManagementController : ProfileServiceController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Writer class.
		/// </summary>
		/// <param name="profileServiceObject">ProfileServiceObject</param>
		/// <param name="context">HttpContext</param>
		public ProfileManagementController(ProfileServiceObject profileServiceObject, HttpContext context) : base(profileServiceObject, context) { }

		#endregion

		#region methods

		/// <summary>
		/// Create a profile email action in the database and send the corresponding mail.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task ChangeProfileEmail()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002422, ProfileMailType.EmailChange, ProfileActionType.VerifyEmail);
		}
		
		/// <summary>
		/// Update the profiles password.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task ChangeProfilePassword()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002423);
		}
		
		/// <summary>
		/// Create a new profile in the database.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task CreateProfile()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002420, ProfileMailType.ProfileCreated, ProfileActionType.VerifyEmail);
		}
		
		/// <summary>
		/// Delete a profile.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task DeleteProfile()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002421, ProfileMailType.ProfileDeleted, ProfileActionType.Restore);
		}

		/// <summary>
		/// Request a profiles immediate information.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { State "OK" / "ERROR", [Name1], [Name2], [Name3], [Born], [LanCode] }</returns>
		public async Task GetProfileData()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002425);
		}

		/// <summary>
		/// Create a profile reset action in the database and send the corresponding mail.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task RequestResetProfilePassword()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002426, ProfileMailType.PasswordReset, ProfileActionType.ResetPassword);
		}
		
		/// <summary>
		/// Update the profiles immediate data.
		/// </summary>
		/// <returns>Body containing PLM wrapped json { "State":"OK"/"ERROR" }</returns>
		public async Task UpdateProfileData()
		{
			await ProfileServiceObject.ExecuteJsonProcedure(this, Program.PURR002424);
		}

		#endregion

	}
}