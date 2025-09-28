//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Core.Web.API.Models;
using Purrleo.Database.Models.FoundationData;
using Purrleo.Database.Models.Profiles;
using Purrleo.Extensions.DateTime;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Purrleo.Web.API.Profile
{
	/// <summary>
	/// Implements API access to the profile service.
	/// </summary>
	public sealed partial class ProfileAPIObject : APIObject
	{

		#region methods

		/// <summary>
		/// Create an email verification action.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <param name="newEmail">New Email</param>
		/// <returns>Success State</returns>
		public async Task<APIState> ChangeProfileEmail(string username, string password, string newEmail)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			request.SetEnum(Key.PfaValueC, newEmail);
			return await PostStateAsync(Path.ChangeProfileEmail, request);
		}

		/// <summary>
		/// Change a profiles password.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <param name="proPassword">New Password</param>
		/// <returns>Success State</returns>
		public async Task<APIState> ChangeProfilePassword(string username, string password, string proPassword)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			request.SetEnum(Key.ProPassword, proPassword);
			return await PostStateAsync(Path.ChangeProfilePassword, request);
		}

		/// <summary>
		/// Create a new profile.
		/// </summary>
		/// <param name="profile">Profile Model</param>
		/// <param name="password">Password</param>
		/// <returns>Success State</returns>
		public async Task<APIState> CreateProfile(Database.Models.Profiles.Profile profile, string password)
		{
			JObject request = new JObject();
			SetLogin(request, profile.Email, password);
			request.SetEnum(Key.ProName1, profile.Name1);
			request.SetEnum(Key.ProName2, profile.Name2);
			request.SetEnum(Key.ProBorn, profile.Born.ToFormatString());
			request.SetEnum(Key.LanCode, profile.Language.ToStringValue());
			request.SetEnum(Key.PtySDesc, profile.ProfileType.ToStringValue());
			return await PutStateAsync(Path.CreateProfile, request);
		}

		/// <summary>
		/// Delete a profile.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <returns>Success State</returns>
		public async Task<APIState> DeleteProfile(string username, string password)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			APIState result = await PostStateAsync(Path.DeleteProfile, request);
			return result;
		}

		/// <summary>
		/// Request a profiles immediate data as json.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <returns>Profile Data Json</returns>
		public async Task<JObject> GetProfileData(string username, string password)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			JObject result = await PostAsync(Path.GetProfileData, request);
			if (GetAPIState(result) == APIState.Ok)
			{
				return result;
			}
			throw new HttpRequestException("Failed to retrieve profile data. The request was not successful.");
		}

		/// <summary>
		/// Request a profiles immediate data as dedicated data model.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <returns>Profile Model</returns>
		public async Task<Database.Models.Profiles.Profile> GetProfile(string username, string password)
		{
			JObject response = await GetProfileData(username, password);
			Database.Models.Profiles.Profile result = new Database.Models.Profiles.Profile
			(
				response.GetEnum<string, Key>(Key.ProEmail)!,
				response.GetEnum<string, Key>(Key.ProName1)!,
				response.GetEnum<string, Key>(Key.ProName2)!,
				DateTimeExtensions.FromFormatString(response.GetEnum<string, Key>(Key.ProBorn)!),
				EnumExtensions.FromDBValue<Language>(response.GetEnum<string, Key>(Key.LanCode)!),
				EnumExtensions.FromDBValue<ProfileType>(response.GetEnum<string, Key>(Key.PtySDesc)!)
			);
			return result;
		}

		/// <summary>
		/// Create a password reset action.
		/// </summary>
		/// <param name="email">Email</param>
		/// <returns>Success State</returns>
		public async Task<APIState> RequestResetProfilePassword(string email)
		{
			JObject request = new JObject();
			request.SetEnum(Key.ProEmail, email);
			return await PostStateAsync(Path.RequestResetProfilePassword, request);
		}
		
		/// <summary>
		/// Overwrite a profile's immediate data.
		/// </summary>
		/// <param name="profile"></param>
		/// <param name="password">Password</param>
		/// <returns>Success State</returns>
		public async Task<APIState> UpdateProfileData(Database.Models.Profiles.Profile profile, string password)
		{
			JObject request = new JObject();
			SetLogin(request, profile.Email, password);
			request.SetEnum(Key.ProName1, profile.Name1);
			request.SetEnum(Key.ProName2, profile.Name2);
			request.SetEnum(Key.ProBorn, profile.Born.ToFormatString());
			request.SetEnum(Key.LanCode, profile.Language.ToStringValue());
			return await PostStateAsync(Path.UpdateProfileData, request);
		}

		#endregion

	}
}