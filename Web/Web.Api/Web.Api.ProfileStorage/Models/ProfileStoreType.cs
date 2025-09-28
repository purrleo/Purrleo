//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.API.ProfileStorage.Models
{
	/// <summary>
	/// Enumeration of profile store types.
	/// </summary>
	public enum ProfileStoreType
	{

		/// <summary>
		/// Use for storage of a profiles picture
		/// </summary>
		[StringValue("PROFILE_PICTURE")]
		ProfilePicture,

		/// <summary>
		/// Used for storage of a profiles backup from the DiaryApp
		/// </summary>
		[StringValue("DIARY_STORE")]
		DiaryStorage

	}
}