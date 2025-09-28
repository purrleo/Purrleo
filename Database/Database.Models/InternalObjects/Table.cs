//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.InternalObjects
{
	/// <summary>
	/// Enumeration of all tables stored in the database.
	/// </summary>
	public enum Table
	{

		/// <summary>
		/// PurrInternalObjects
		/// </summary>
		[StringValue("PurrInternalObjects")]
		[DBValue("PURRINTERNALOBJECTS")]
		PURR001000,

		/// <summary>
		/// PurrErrorLog
		/// </summary>
		[StringValue("PurrErrorLog")]
		[DBValue("PURRERRORLOG")]
		PURR001100,

		/// <summary>
		/// PurrLanguages
		/// </summary>
		[StringValue("PurrLanguages")]
		[DBValue("PURRLANGUAGES")]
		PURR001200,

		/// <summary>
		/// PurrFileTypes
		/// </summary>
		[StringValue("PurrFileTypes")]
		[DBValue("PURRFILETYPES")]
		PURR001201,

		/// <summary>
		/// PurrLogTypes
		/// </summary>
		[StringValue("PurrLogTypes")]
		[DBValue("PURRLOGTYPES")]
		PURR001202,

		/// <summary>
		/// PurrLogs
		/// </summary>
		[StringValue("PurrLogs")]
		[DBValue("PURRLOGS")]
		PURR001203,

		/// <summary>
		/// PurrLovs
		/// </summary>
		[StringValue("PurrLovs")]
		[DBValue("PURRLOVS")]
		PURR001204,

		/// <summary>
		/// PurrLovValues
		/// </summary>
		[StringValue("PurrLovValues")]
		[DBValue("PURRLOVVALUES")]
		PURR001205,

		/// <summary>
		/// PurrDetailScopes
		/// </summary>
		[StringValue("PurrDetailScopes")]
		[DBValue("PURRDETAILSCOPES")]
		PURR001300,

		/// <summary>
		/// PurrDetailTypeGroups
		/// </summary>
		[StringValue("PurrDetailTypeGroups")]
		[DBValue("PURRDETAILTYPEGROUPS")]
		PURR001301,

		/// <summary>
		/// PurrDetailTypes
		/// </summary>
		[StringValue("PurrDetailTypes")]
		[DBValue("PURRDETAILTYPES")]
		PURR001302,

		/// <summary>
		/// PurrDetails
		/// </summary>
		[StringValue("PurrDetails")]
		[DBValue("PURRDETAILS")]
		PURR001303,

		/// <summary>
		/// PurrEventScopes
		/// </summary>
		[StringValue("PurrEventScopes")]
		[DBValue("PURREVENTSCOPES")]
		PURR001400,

		/// <summary>
		/// PurrEventTypes
		/// </summary>
		[StringValue("PurrEventTypes")]
		[DBValue("PURREVENTTYPES")]
		PURR001401,

		/// <summary>
		/// PurrEventStates
		/// </summary>
		[StringValue("PurrEventStates")]
		[DBValue("PURREVENTSTATES")]
		PURR001402,

		/// <summary>
		/// PurrEvents
		/// </summary>
		[StringValue("PurrEvents")]
		[DBValue("PURREVENTS")]
		PURR001403,

		/// <summary>
		/// PurrMailSenders
		/// </summary>
		[StringValue("PurrMailSenders")]
		[DBValue("PURRMAILSENDERS")]
		PURR001500,

		/// <summary>
		/// PurrMailTypes
		/// </summary>
		[StringValue("PurrMailTypes")]
		[DBValue("PURRMAILTYPES")]
		PURR001501,

		/// <summary>
		/// PurrMails
		/// </summary>
		[StringValue("PurrMails")]
		[DBValue("PURRMAILS")]
		PURR001502,

		/// <summary>
		/// PurrProfileTypes
		/// </summary>
		[StringValue("PurrProfileTypes")]
		[DBValue("PURRPROFILETYPES")]
		PURR001600,

		/// <summary>
		/// PurrProfiles
		/// </summary>
		[StringValue("PurrProfiles")]
		[DBValue("PURRPROFILES")]
		PURR001601,

		/// <summary>
		/// PurrProfileActionTypes
		/// </summary>
		[StringValue("PurrProfileActionTypes")]
		[DBValue("PURRPROFILEACTIONTYPES")]
		PURR001602,

		/// <summary>
		/// PurrProfileActions
		/// </summary>
		[StringValue("PurrProfileActions")]
		[DBValue("PURRPROFILEACTIONS")]
		PURR001603,

		/// <summary>
		/// PurrWebSessionTypes
		/// </summary>
		[StringValue("PurrWebSessionTypes")]
		[DBValue("PURRWEBSSESSIONTYPES")]
		PURR001700,

		/// <summary>
		/// PurrWebSessions
		/// </summary>
		[StringValue("PurrWebSessions")]
		[DBValue("PURRWEBSSESSIONS")]
		PURR001701

	}
}