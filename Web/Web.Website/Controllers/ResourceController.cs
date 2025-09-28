//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp.Models;
using Purrleo.Extensions.Enum;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Purrleo.Web.Website.Controllers
{
	/// <summary>
	/// Implements website resource access endpoints.
	/// </summary>
	public sealed partial class ResourceController : WebsiteController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Resources class.
		/// </summary>
		/// <param name="websiteObject">WebsiteObject</param>
		/// <param name="context">HttpContext</param>
		public ResourceController(WebsiteObject websiteObject, HttpContext context) : base(websiteObject, context) { }

		#endregion

		#region methods

		/// <summary>
		/// Retrieves the specified resource from the server.
		/// </summary>
		public async Task GetResource()
		{
			string? filename = Request.Query["file"];
			string? filetype = Request.Query["type"];
			bool replaceUTF8 = bool.Parse((string?)Request.Query["replace-utf8"] ?? "False");
			bool requireLanguage = bool.Parse((string?)Request.Query["require-language"] ?? "False");
			if (filename == null || filetype == null)
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			MimeType mimeType;
			try
			{
				mimeType = EnumExtensions.FromEnumKey<MimeType>(filetype);
			}
			catch
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			string path;
			if (requireLanguage)
			{
				path = System.IO.Path.Combine(WebsiteObject.ResourceDirectory, filetype, $"{filename}.{Language.ToStringValue()}.{filetype}");
			}
			else
			{
				path = System.IO.Path.Combine(WebsiteObject.ResourceDirectory, filetype, $"{filename}.{filetype}");
			}
			Debug.WriteLine(path);
			if (!System.IO.Path.Exists(path))
			{
				await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				return;
			}
			if (replaceUTF8)
			{
				try
				{
					string utf8File = System.IO.File.ReadAllText(path);
					ReplaceItem(ref utf8File, "Resource.Domain", WebsiteObject.Domain);
					ReplaceItem(ref utf8File, "Resource.Version", WebsiteObject.Version);
					await WriteTextResponseAsync(utf8File, mimeType);
				}
				catch
				{
					await WriteStateResponseAsync(HttpStatusCode.BadRequest);
				}
			}
			else
			{
				try
				{
					byte[] file = System.IO.File.ReadAllBytes(path);
					await WriteFileResponseAsync(file, mimeType);
				}
				catch
				{
					await WriteStateResponseAsync(HttpStatusCode.InternalServerError);
				}
			}
		}

		#endregion

	}
}