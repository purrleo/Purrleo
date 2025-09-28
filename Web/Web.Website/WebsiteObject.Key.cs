//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp;
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.Website
{
	/// <summary>
	/// Implements Website application handling functionality.
	/// </summary>
	public sealed partial class WebsiteObject : WebAppObject
	{

		#region key enumeration

		/// <summary>
		/// Enumeration of commonly used data keys.
		/// </summary>
		public enum Key
		{
			
			/// <summary>
			/// WesGuid data key.
			/// </summary>
			[StringValue("WESGUID")]
			WesGuid,

			/// <summary>
			/// WesIPAddress data key.
			/// </summary>
			[StringValue("WESIPADDRESS")]
			WesIPAddress,

			/// <summary>
			/// WstSDesc data key.
			/// </summary>
			[StringValue("WSTSDESC")]
			WstSDesc,

		}

		#endregion

	}
}