//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.API.ProfileStorage
{
	/// <summary>
	/// Implements storage service API access.
	/// </summary>
	public sealed partial class ProfileStorageAPIObject : APIObject
	{
		/// <summary>
		/// Enumeration of ProfileStorageAPI endpoints.
		/// </summary>
		public enum Path
		{

			/// <summary>
			/// DeleteProfileStores api endpoint.
			/// </summary>
			[StringValue("profile-storage-management/delete-profile-stores")]
			DeleteProfileStores,

			/// <summary>
			/// DownloadProfileStore api endpoint.
			/// </summary>
			[StringValue("profile-storage-transfer/download-profile-store")]
			DownloadProfileStore,

			/// <summary>
			/// GetProfileStoreInfo api endpoint.
			/// </summary>
			[StringValue("profile-storage-management/get-profile-store-info")]
			GetProfileStoreInfo,

			/// <summary>
			/// UploadProfileStore api endpoint.
			/// </summary>
			[StringValue("profile-storage-transfer/upload-profile-store")]
			UploadProfileStore

		}
	}
}