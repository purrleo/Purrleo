//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Web.Website.Controllers
{
	/// <summary>
	/// Implements website resource access endpoints.
	/// </summary>
	public sealed partial class ResourceController
	{
		/// <summary>
		/// Enumeration of implemented endpoints.
		/// </summary>
		public enum Path
		{

			/// <summary>
			/// Fetches a resource.
			/// </summary>
			[StringValue("/get-resource")]
			GetResource,

			/// <summary>
			/// Fetches the Fav-Icon.
			/// </summary>
			[StringValue("/favicon.ico")]
			GetFavIcon

		}
	}
}