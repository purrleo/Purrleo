//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.Profiles
{
	/// <summary>
	/// Enumeration of profile type flags.
	/// </summary>
	public enum ProfileType
	{

		/// <summary>
		/// Private Profile
		/// </summary>
		[StringValue("WEBPROFILEPRIV")]
		[DBValue("WEBPROFILEPRIV")]
		Private,

		/// <summary>
		/// Business Profile
		/// </summary>
		[StringValue("WEBPROFILEBUSI")]
		[DBValue("WEBPROFILEBUSI")]
		Business

	}
}