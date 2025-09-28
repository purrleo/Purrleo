//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Threading.Tasks;

namespace Purrleo.Core.WebApp.Extensions
{
	/// <summary>
	/// Implements <see cref="HttpRequest"/> extending functionality.
	/// </summary>
	public static class HttpRequestExtensions
	{

		#region methods

		/// <summary>
		/// Read the body to string.
		/// </summary>
		/// <param name="httpRequest">HttpRequest</param>
		/// <returns>JObject instance</returns>
		public static async Task<string> ReadBodyToString(this HttpRequest httpRequest)
		{
			httpRequest.EnableBuffering();
			httpRequest.Body.Position = 0;
			using (StreamReader reader = new StreamReader(httpRequest.Body, true))
			{
				string body = await reader.ReadToEndAsync();
				httpRequest.Body.Position = 0;
				return body;
			}
		}

		/// <summary>
		/// Parse the body of the request to a <see cref="JObject"/>.
		/// </summary>
		/// <param name="httpRequest">HttpRequest</param>
		/// <returns>JObject instance</returns>
		public static async Task<JObject> ReadBodyToJson(this HttpRequest httpRequest)
		{
			string body = await httpRequest.ReadBodyToString();
			return JObject.Parse(body);
		}

		#endregion

	}
}
