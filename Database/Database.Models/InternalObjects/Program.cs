//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.InternalObjects
{
	/// <summary>
	/// Enumeration of all procedures and functions stored in the database sorted by the order of installation.
	/// </summary>
	public enum Program
	{

		/// <summary>
		/// HandleError procedure
		/// </summary>
		[StringValue("HandleError")]
		[DBValue("HANDLEERROR")]
		PURR002001,

		/// <summary>
		/// ThrowError procedure
		/// </summary>
		[StringValue("ThrowError")]
		[DBValue("THROWERROR")]
		PURR002002,

		/// <summary>
		/// MaxDate function
		/// </summary>
		[StringValue("MaxDate")]
		[DBValue("MAXDATE")]
		PURR002101,

		/// <summary>
		/// MinDate function
		/// </summary>
		[StringValue("MinDate")]
		[DBValue("MINDATE")]
		PURR002102,

		/// <summary>
		/// GetUUID function
		/// </summary>
		[StringValue("GetUUID")]
		[DBValue("GETUUID")]
		PURR002103,

		/// <summary>
		/// IsInList function
		/// </summary>
		[StringValue("IsInList")]
		[DBValue("ISINLIST")]
		PURR002104,

		/// <summary>
		/// GetPtyId function
		/// </summary>
		[StringValue("GetPtyId")]
		[DBValue("GETPTYID")]
		PURR002111,

		/// <summary>
		/// GetProId function
		/// </summary>
		[StringValue("GetProId")]
		[DBValue("GETPROID")]
		PURR002112,

		/// <summary>
		/// GetFtyId function
		/// </summary>
		[StringValue("GetFtyId")]
		[DBValue("GETFTYID")]
		PURR002113,

		/// <summary>
		/// GetLtyId function
		/// </summary>
		[StringValue("GetLtyId")]
		[DBValue("GETLTYID")]
		PURR002114,

		/// <summary>
		/// GetLanId function
		/// </summary>
		[StringValue("GetLanId")]
		[DBValue("GETLANID")]
		PURR002115,

		/// <summary>
		/// GetDscId function
		/// </summary>
		[StringValue("GetDscId")]
		[DBValue("GETDSCID")]
		PURR002116,

		/// <summary>
		/// GetDtgId function
		/// </summary>
		[StringValue("GetDtgId")]
		[DBValue("GETDTGID")]
		PURR002117,

		/// <summary>
		/// GetDtpId function
		/// </summary>
		[StringValue("GetDtpId")]
		[DBValue("GETDTPID")]
		PURR002118,

		/// <summary>
		/// GetEscId function
		/// </summary>
		[StringValue("GetEscId")]
		[DBValue("GETESCID")]
		PURR002119,

		/// <summary>
		/// GetEtyId function
		/// </summary>
		[StringValue("GetEtyId")]
		[DBValue("GETETYID")]
		PURR002120,

		/// <summary>
		/// GetWstId function
		/// </summary>
		[StringValue("GetWstId")]
		[DBValue("GETWSTID")]
		PURR002121,

		/// <summary>
		/// CreateLog procedure
		/// </summary>
		[StringValue("CreateLog")]
		[DBValue("CREATELOG")]
		PURR002200,

		/// <summary>
		/// ProfileLoginInternal procedure
		/// </summary>
		[StringValue("ProfileLoginInternal")]
		[DBValue("PROFILELOGININTERNAL")]
		PURR002301,

		/// <summary>
		/// WebSessionLoginInternal procedure
		/// </summary>
		[StringValue("WebSessionLoginInternal")]
		[DBValue("WEBSESSIONLOGININTERNAL")]
		PURR002302,

		/// <summary>
		/// LoginInternal procedure
		/// </summary>
		[StringValue("LoginInternal")]
		[DBValue("LOGININTERNAL")]
		PURR002303,

		/// <summary>
		/// LoginExternal procedure
		/// </summary>
		[StringValue("LoginExternal")]
		[DBValue("LOGINEXTERNAL")]
		PURR002304,

		/// <summary>
		/// CreateWebSessionInternal procedure
		/// </summary>
		[StringValue("CreateWebSessionInternal")]
		[DBValue("CREATEWEBSESSIONINTERNAL")]
		PURR002311,

		/// <summary>
		/// CreateWebSession procedure
		/// </summary>
		[StringValue("CreateWebSession")]
		[DBValue("CREATEWEBSESSION")]
		PURR002312,

		/// <summary>
		/// CheckWebSession procedure
		/// </summary>
		[StringValue("CheckWebSession")]
		[DBValue("CHECKWEBSSESSION")]
		PURR002313,

		/// <summary>
		/// CheckDatabase procedure
		/// </summary>
		[StringValue("CheckDatabase")]
		[DBValue("CHECKDATABASE")]
		PURR002314,

		/// <summary>
		/// CheckDatabase procedure
		/// </summary>
		[StringValue("LogoutWebSessionInternal")]
		[DBValue("LOGOUTWEBSESSIONINTERNAL")]
		PURR002315,

		/// <summary>
		/// CheckDatabase procedure
		/// </summary>
		[StringValue("LogoutWebSession")]
		[DBValue("LOGOUTWEBSESSION")]
		PURR002316,

		/// <summary>
		/// InsertWebLog procedure
		/// </summary>
		[StringValue("InsertWebLog")]
		[DBValue("INSERTWEBLOG")]
		PURR002321,

		/// <summary>
		/// CreateProfileAction procedure
		/// </summary>
		[StringValue("CreateProfileAction")]
		[DBValue("CREATEPROFILEACTION")]
		PURR002410,

		/// <summary>
		/// CreateProfile procedure
		/// </summary>
		[StringValue("CreateProfile")]
		[DBValue("CREATEPROFILE")]
		PURR002420,

		/// <summary>
		/// DeleteProfile procedure
		/// </summary>
		[StringValue("DeleteProfile")]
		[DBValue("DELETEPROFILE")]
		PURR002421,

		/// <summary>
		/// ChangeProfileEmail procedure
		/// </summary>
		[StringValue("ChangeProfileEmail")]
		[DBValue("CHANGEPROFILEEMAIL")]
		PURR002422,

		/// <summary>
		/// ChangeProfilePassword procedure
		/// </summary>
		[StringValue("ChangeProfilePassword")]
		[DBValue("CHANGEPROFILEPASSWORD")]
		PURR002423,

		/// <summary>
		/// UpdateProfileData procedure
		/// </summary>
		[StringValue("UpdateProfileData")]
		[DBValue("UPDATEPROFILEDATA")]
		PURR002424,

		/// <summary>
		/// GetProfileData procedure
		/// </summary>
		[StringValue("GetProfileData")]
		[DBValue("GETPROFILEDATA")]
		PURR002425,

		/// <summary>
		/// RequestResetProfilePassword procedure
		/// </summary>
		[StringValue("RequestResetProfilePassword")]
		[DBValue("REQUESTRESETPROFILEPASSWORD")]
		PURR002426,

		/// <summary>
		/// RestoreProfile procedure
		/// </summary>
		[StringValue("RestoreProfile")]
		[DBValue("RESTOREPROFILE")]
		PURR002427,

		/// <summary>
		/// SubmitResetProfilePassword procedure
		/// </summary>
		[StringValue("SubmitResetProfilePassword")]
		[DBValue("SUBMITRESETPROFILEPASSWORD")]
		PURR002428,

		/// <summary>
		/// VerifyProfileEmail procedure
		/// </summary>
		[StringValue("VerifyProfileEmail")]
		[DBValue("VERIFYPROFILEEMAIL")]
		PURR002429,

		/// <summary>
		/// GenerateProfileEmail procedure
		/// </summary>
		[StringValue("GenerateProfileMail")]
		[DBValue("GENERATEPROFILEMAIL")]
		PURR002430,

		/// <summary>
		/// DownloadProfileStore procedure
		/// </summary>
		[StringValue("DownloadProfileStore")]
		[DBValue("DOWNLOADPROFILESTORE")]
		PURR002501,

		/// <summary>
		/// UploadProfileStore procedure
		/// </summary>
		[StringValue("UploadProfileStore")]
		[DBValue("UPLOADPROFILESTORE")]
		PURR002502,

		/// <summary>
		/// GetProfileStoreInfo procedure
		/// </summary>
		[StringValue("GetProfileStoreInfo")]
		[DBValue("GETPROFILESTOREINFO")]
		PURR002510,

		/// <summary>
		/// DeleteProfileStores procedure
		/// </summary>
		[StringValue("DeleteProfileStores")]
		[DBValue("DELETEPROFILESTORES")]
		PURR002520

	}
}