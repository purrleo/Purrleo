//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Database.Models.FoundationData;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Extensions.DateTime;
using Newtonsoft.Json.Linq;
using System;

namespace Purrleo.Web.API.ProfileStorage.Models
{
	/// <summary>
	/// Implements profile store handling functionality.
	/// </summary>
	public class ProfileStoreInfo
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ProfileStoreInfo class.
		/// </summary>
		/// <param name="detNo">Sorting number</param>
		/// <param name="fileType">FileType</param>
		/// <param name="profileStoreType">ProfileStoreType</param>
		/// <param name="size">Store size</param>
		/// <param name="lmDate">Date of last modification</param>
		public ProfileStoreInfo(int detNo, FileType fileType, ProfileStoreType profileStoreType, int size, DateTime lmDate)
		{
			DetNo = detNo;
			FileType = fileType;
			ProfileStoreType = profileStoreType;
			Size = size;
			LmDate = lmDate;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Sorting number.
		/// </summary>
		public int DetNo { get; }

		/// <summary>
		/// Gets the FileType.
		/// </summary>
		public FileType FileType { get; }

		/// <summary>
		/// Gets the ProfileStoreType.
		/// </summary>
		public ProfileStoreType ProfileStoreType { get; }

		/// <summary>
		/// Gets the Store size.
		/// </summary>
		public int Size { get; }

		/// <summary>
		/// Gets the Date of last modification.
		/// </summary>
		public DateTime LmDate { get; }

		#endregion

		#region methods

		/// <summary>
		/// Create an instance from a json object.
		/// </summary>
		/// <param name="json">Json object</param>
		/// <returns>ProfileStoreInfo</returns>
		public static ProfileStoreInfo FromJson(JObject json)
		{
			return new ProfileStoreInfo
			(
				(int)json.GetEnum(ProfileStorageAPIObject.Key.DetNo)!,
				EnumExtensions.FromDBValue<FileType>((string)json.GetEnum(ProfileStorageAPIObject.Key.FtyKey)!),
				EnumExtensions.FromDBValue<ProfileStoreType>((string)json.GetEnum(ProfileStorageAPIObject.Key.DtpSDesc)!),
				(int)json.GetEnum(ProfileStorageAPIObject.Key.DetSize)!,
				DateTimeExtensions.FromFormatString((string)json.GetEnum(ProfileStorageAPIObject.Key.DetLmDate)!)
			);
		}

		#endregion

	}
}