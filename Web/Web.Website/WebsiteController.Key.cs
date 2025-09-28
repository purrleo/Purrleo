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
	public abstract partial class WebsiteController : WebController
	{

		#region key enumeration

		/// <summary>
		/// Enumeration of commonly used <see cref="WebController"/> data keys.
		/// </summary>
		public enum Key
		{

			/// <summary>
			/// ActionKey data key.
			/// </summary>
			[StringValue("actionkey")]
			ActionKey,

			/// <summary>
			/// ActionType data key.
			/// </summary>
			[StringValue("actiontype")]
			ActionType,

			/// <summary>
			/// ClientType data key.
			/// </summary>
			[StringValue("clienttype")]
			ClientType,

			/// <summary>
			/// Document data key.
			/// </summary>
			[StringValue("document")]
			Document,

			/// <summary>
			/// Form data key.
			/// </summary>
			[StringValue("form")]
			Form,

			/// <summary>
			/// Session Guid data key.
			/// </summary>
			[StringValue("guid")]
			Guid,

			/// <summary>
			/// Language data key.
			/// </summary>
			[StringValue("language")]
			Language,

			/// <summary>
			/// Redirect data key.
			/// </summary>
			[StringValue("redirect")]
			Redirect,

			/// <summary>
			/// Session Profile Id data key.
			/// </summary>
			[StringValue("theme")]
			Theme,

			/// <summary>
			/// Layout view data key.
			/// </summary>
			[StringValue("view")]
			View

		}

		#endregion

	}
}