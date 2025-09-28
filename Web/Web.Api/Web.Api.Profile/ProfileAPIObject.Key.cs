//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.API.Profile
{
	/// <summary>
	/// Implements profile service API access.
	/// </summary>
	public sealed partial class ProfileAPIObject : APIObject
	{
		/// <summary>
		/// Enumeration of commonly used ProfileAPI data keys.
		/// </summary>
		public enum Key
		{

			/// <summary>
			/// LanCode data key.
			/// </summary>
			[StringValue("LANCODE")]
			LanCode,

			/// <summary>
			/// NewProPassword data key.
			/// </summary>
			[StringValue("PROPASSWORD")]
			ProPassword,

			/// <summary>
			/// PfaActionKey data key.
			/// </summary>
			[StringValue("ACTIONKEY")]
			PfaActionKey,

			/// <summary>
			/// PfaValueC data key.
			/// </summary>
			[StringValue("PFAVALUEC")]
			PfaValueC,

			/// <summary>
			/// ProBorn data key.
			/// </summary>
			[StringValue("PROBORN")]
			ProBorn,

			/// <summary>
			/// ProEmail data key.
			/// </summary>
			[StringValue("PROEMAIL")]
			ProEmail,

			/// <summary>
			/// ProId data key.
			/// </summary>
			[StringValue("PROID")]
			ProId,

			/// <summary>
			/// ProName1 data key.
			/// </summary>
			[StringValue("PRONAME1")]
			ProName1,

			/// <summary>
			/// ProName2 data key.
			/// </summary>
			[StringValue("PRONAME2")]
			ProName2,

			/// <summary>
			/// PtySDesc data key.
			/// </summary>
			[StringValue("PTYSDESC")]
			PtySDesc,

		}
	}
}