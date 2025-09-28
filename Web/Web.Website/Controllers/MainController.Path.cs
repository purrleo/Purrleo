//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.Website.Controllers
{
	/// <summary>
	/// Implements main website endpoints.
	/// </summary>
	public sealed partial class MainController : WebsiteController
	{
		/// <summary>
		/// Enumeration of implemented endpoints.
		/// </summary>
		public enum Path
		{

			/// <summary>
			/// Checks a websession.
			/// </summary>
			[StringValue("/check-web-session")]
			CheckWebSession,

			/// <summary>
			/// Submits login credentials for authentication.
			/// </summary>
			[StringValue("/create-web-session")]
			CreateWebSession,

			/// <summary>
			/// Retrieves the form for a specific action.
			/// </summary>
			[StringValue("/get-form")]
			GetForm,

			/// <summary>
			/// Gets a dynamic layout view.
			/// </summary>
			[StringValue("/get-layout-view")]
			GetLayoutView,

			/// <summary>
			/// Gets the Layout.
			/// </summary>
			[StringValue("/get-layout")]
			GetLayout,

			/// <summary>
			/// Index.
			/// </summary>
			[StringValue("/")]
			Index,

			/// <summary>
			/// Logs the user out of the current profile session.
			/// </summary>
			[StringValue("/logout")]
			Logout

		}
	}
}