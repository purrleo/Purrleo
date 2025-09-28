//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Core.Web.API.Models;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Web.API.ProfileStorage.Models;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Purrleo.Web.API.ProfileStorage
{
	/// <summary>
	/// Implements API access to the profile storage service.
	/// </summary>
	public sealed partial class ProfileStorageAPIObject : APIObject
	{

		#region methods

		/// <summary>
		/// Request to delete profile stores of given type.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <param name="profileStoreType">ProfileStoreType</param>
		/// <param name="pstNo">Sorting number</param>
		/// <returns>Success state</returns>
		public async Task<APIState> DeleteProfileStores(string username, string password, ProfileStoreType profileStoreType, int? pstNo = null)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			request.SetEnum(Key.DtpSDesc, profileStoreType.ToDBValue());
			request.SetEnum(Key.DetNo, pstNo);
			return await PostStateAsync(Path.DeleteProfileStores, request);
		}

		/// <summary>
		/// Request to a profile store information for a given store type.
		/// </summary>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <param name="profileStoreType">ProfileStoreType</param>
		/// <returns>Store info enumeration</returns>
		public async Task<IEnumerable<ProfileStoreInfo>?> GetProfileStoreInfo(string username, string password, ProfileStoreType profileStoreType)
		{
			JObject request = new JObject();
			SetLogin(request, username, password);
			request.SetEnum(Key.DtpSDesc, profileStoreType.ToDBValue());
			JObject result = await PostAsync(Path.GetProfileStoreInfo, request);
			if (GetAPIState(result) == APIState.Ok)
			{
				List<ProfileStoreInfo> profileStoreInfos = new List<ProfileStoreInfo>();
				JArray? stores = result.GetEnum<JArray, Key>(Key.Stores);
				if (stores != null)
				{
					foreach (JObject store in stores)
					{
						profileStoreInfos.Add(ProfileStoreInfo.FromJson(store));
					}
				}
				return profileStoreInfos;
			}
			return null;
		}

		#endregion

	}
}