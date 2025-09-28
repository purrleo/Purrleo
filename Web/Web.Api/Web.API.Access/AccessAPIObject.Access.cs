//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.Web.API;
using Purrleo.Extensions.JObject;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;

namespace Purrleo.Web.API.Access
{
	/// <summary>
	/// Implements access service API access.
	/// </summary>
	public sealed partial class AccessAPIObject : APIObject
	{

		#region methods

		/// <summary>
		/// Check the database.
		/// </summary>
		/// <returns>Success state</returns>
		public async Task<APIState> CheckDatabase()
		{
			return await GetStateAsync(Path.CheckDatabase);
		}

		/// <summary>
		/// Checks a given web session guid.
		/// </summary>
		/// <returns></returns>
		public async Task<APIState> CheckWebSession(string guid)
		{
			JObject request = new JObject();
			request.SetEnum(APIKey.Guid, guid);
			return await PostStateAsync(Path.CheckWebSession, request);
		}

		/// <summary>
		/// Create a new WebSession
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <returns>Success state</returns>
		public async Task<APIState> CreateWebSession(string username, string password)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			return await PostStateAsync(Path.CreateWebSession, request);
		}

		/// <summary>
		/// Login using a username and password.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <returns>Success state</returns>
		public async Task<APIState> Login(string username, string password)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			request.SetEnum(APIKey.LoginType, APILoginType.UsernamePassword);
			return await PostStateAsync(Path.Login, request);
		}

		/// <summary>
		/// Login using a websession guid.
		/// </summary>
		/// <param name="guid">Guid</param>
		/// <returns>Success state</returns>
		public async Task<APIState> Login(string guid)
		{
			JObject request = new JObject();
			request.SetEnum(APIKey.LoginType, APILoginType.WebSessionGuid);
			request.SetEnum(APIKey.Guid, guid);
			return await PostStateAsync(Path.CheckWebSession, request);
		}

		/// <summary>
		/// Logout an existing websession.
		/// </summary>
		/// <param name="guid">Guid</param>
		/// <returns>Success state</returns>
		public async Task<APIState> LogoutWebSession(string guid)
		{
			JObject request = new JObject();
			request.SetEnum(APIKey.Guid, guid);
			return await PostStateAsync(Path.LogoutWebSession, request);
		}

		#endregion

	}
}
