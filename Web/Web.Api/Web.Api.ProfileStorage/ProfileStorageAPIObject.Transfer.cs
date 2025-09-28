//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Core.Web.API.Models;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using Purrleo.Web.API.Profile;
using Purrleo.Web.API.ProfileStorage.Models;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace Purrleo.Web.API.ProfileStorage
{
	/// <summary>
	/// Implements API access to the profile storage service.
	/// </summary>
	public sealed partial class ProfileStorageAPIObject : APIObject
	{

		#region methods

		/// <summary>
		/// Download a ProfileStore from the service.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <param name="profileStoreInfo">ProfileStoreInfo</param>
		/// <returns>ProfileStore</returns>
		public async Task<IEnumerable<byte>?> Download(string username, string password, ProfileStoreInfo profileStoreInfo)
		{
			FileHandler request = FileHandler.FromData(FileHandler.ContentType.RAW, DateTime.Now);
			JObject header = request.Header;
			SetLogin(header, username, password);
			request.Header = header;
			FileHandler response = await PostAsync(Path.DownloadProfileStore, request);
			if (GetAPIState(response) == APIState.Ok)
			{
				return response.Content;
			}
			return null;
		}

		/// <summary>
		/// Upload a ProfileStore to the service.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <param name="profileStoreInfo">ProfileStoreInfo</param>
		/// <param name="profileStore">Stored file</param>
		/// <returns>Success State</returns>
		public async Task<APIState> Upload(string username, string password, ProfileStoreInfo profileStoreInfo, IEnumerable<byte> profileStore)
		{
			FileHandler request = FileHandler.FromData(FileHandler.ContentType.RAW, DateTime.Now, profileStore);
			JObject header = request.Header;
			SetLogin(header, username, password);
			request.Header = header;
			FileHandler response = await PostAsync(Path.UploadProfileStore, request);
			return GetAPIState(response);
		}

		#endregion

	}
}