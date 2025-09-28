//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.Web.API;
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.API.Access
{
	/// <summary>
	/// Implements access service API access.
	/// </summary>
	public sealed partial class AccessAPIObject : APIObject
	{
		/// <summary>
		/// Enumeration of AccessAPI endpoints.
		/// </summary>
		public enum Path
		{

			/// <summary>
			/// CheckDatabase api endpoint.
			/// </summary>
			[StringValue("access/check-database")]
			CheckDatabase,

			/// <summary>
			/// CheckWebSession api endpoint.
			/// </summary>
			[StringValue("access/check-web-session")]
			CheckWebSession,

			/// <summary>
			/// CreateWebSession api endpoint.
			/// </summary>
			[StringValue("access/create-web-session")]
			CreateWebSession,

			/// <summary>
			/// Login api endpoint.
			/// </summary>
			[StringValue("access/login")]
			Login,

			/// <summary>
			/// Login api endpoint.
			/// </summary>
			[StringValue("access/logout-web-session")]
			LogoutWebSession

		}
	}
}