//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp.Models;
using Purrleo.Core.Web.API.Models;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System;

namespace Purrleo.Core.WebApp
{
	/// <summary>
	/// Implements base controller functionality.
	/// </summary>
	public abstract class WebController : Controller
	{

		#region constants

		/// <summary>
		/// StatusCode indicating success.
		/// </summary>
		protected const int SuccessStatusCode = 200;

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the WebController class.
		/// </summary>
		/// <param name="webAppObject">WebAppObject</param>
		/// <param name="context">HttpContext</param>
		public WebController(WebAppObject webAppObject, HttpContext context)
		{
			WebAppObject = webAppObject;
			ControllerContext = new ControllerContext()
			{
				HttpContext = context 
			};
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the WebAppObject.
		/// </summary>
		private WebAppObject WebAppObject { get; }

		/// <summary>
		/// Sets the ResponseStatusCode.
		/// </summary>
		public HttpStatusCode HttpStatusCode
		{
			set
			{
				Response.StatusCode = (int)value;
			}
		}

		/// <summary>
		/// Sets the MimeType.
		/// </summary>
		public MimeType MimeType
		{
			set
			{
				Response.Headers.ContentType = value.ToEnumKeyValue();
			}
		}

		/// <summary>
		/// Gets the WebControllerInfo
		/// </summary>
		public WebControllerInfo WebControllerInfo
		{
			get
			{
				return WebControllerInfo.FromController(this);
			}
		}

		#endregion

		#region controller methods

		/// <summary>
		/// Gets the Content-Type.
		/// </summary>
		/// <param name="mimeType">MimeType</param>
		/// <returns>Content-Type string</returns>
		protected string GetContentType(MimeType mimeType)
		{
			return mimeType.ToEnumKeyValue();
		}

		#endregion

		#region response methods

		/// <summary>
		/// Sets the Response-Header.
		/// </summary>
		/// <param name="httpStatusCode">HttpStatusCodeparam>
		/// <param name="mimeType">MimeType</param>
		protected void SetHeader(HttpStatusCode httpStatusCode, MimeType mimeType, int contentLength)
		{
			HttpStatusCode = httpStatusCode;
			MimeType = mimeType;
		}

		/// <summary>
		/// Writes a file of given content type to the response.
		/// </summary>
		/// <param name="file">Raw File Content</param>
		/// <param name="mimeType">MimeType</param>
		public async Task WriteFileResponseAsync(byte[] file, MimeType mimeType, HttpStatusCode httpStatusCode = HttpStatusCode.OK)
		{
			SetHeader(httpStatusCode, mimeType, file.Length);
			await HttpContext.Response.Body.WriteAsync(file, 0, file.Length);
		}

		/// <summary>
		/// Writes a json as response with given State.
		/// </summary>
		/// <param name="state">State to write in the response</param>
		public async Task WriteJsonResponseAsync(APIState state)
		{
			JObject response = new JObject();
			response.SetEnum(APIKey.State, state.ToStringValue());
			await WriteTextResponseAsync(response.ToString());
		}

		/// <summary>
		/// Writes a json as response.
		/// </summary>
		/// <param name="response">Result Json</param>
		public async Task WriteJsonResponseAsync(JObject response)
		{
			await WriteTextResponseAsync(response.ToString(), MimeType.Json);
		}

		/// <summary>
		/// Writes a <see cref="FileHandler"/> to the response.
		/// </summary>
		/// <param name="fileHandler">Message</param>
		public async Task WritePLMResponseAsync(FileHandler fileHandler, HttpStatusCode httpStatusCode = HttpStatusCode.OK)
		{
			byte[] messageBytes = fileHandler.Raw.ToArray();
			SetHeader(httpStatusCode, MimeType.Plm, messageBytes.Length);
			await HttpContext.Response.Body.WriteAsync(messageBytes, 0, messageBytes.Length);
		}

		/// <summary>
		/// Writes a <see cref="APIState"/> into a json <see cref="FileHandler"/> and to the response.
		/// </summary>
		/// <param name="state">State to write in the response</param>
		public async Task WritePLMResponseAsync(APIState state)
		{
			JObject response = new JObject();
			response.SetEnum(APIKey.State, state.ToStringValue());
			FileHandler fileHandler = FileHandler.FromJson(DateTime.Now, response);
			await WritePLMResponseAsync(fileHandler);
		}

		/// <summary>
		/// Writes a cached generic HttpStatus-Html-Response.
		/// </summary>
		/// <param name="httpStatusCode">HttpStatus to write</param>
		public async Task WriteStateResponseAsync(HttpStatusCode httpStatusCode)
		{
			byte[] stateResponseBytes = WebAppObject.WebResponseCache.GetStateResponse(httpStatusCode);
			SetHeader(httpStatusCode, MimeType.Html, stateResponseBytes.Length);
			await HttpContext.Response.Body.WriteAsync(stateResponseBytes, 0, stateResponseBytes.Length);
		}

		/// <summary>
		/// Writes a text of given content type to the reponse.
		/// </summary>
		/// <param name="text">Text</param>
		/// <param name="mimeType">MimeType</param>
		public async Task WriteTextResponseAsync(string text, MimeType mimeType = MimeType.Plain, HttpStatusCode httpStatusCode = HttpStatusCode.OK)
		{
			byte[] textBytes = System.Text.Encoding.UTF8.GetBytes(text);
			SetHeader(httpStatusCode, mimeType, textBytes.Length);
			await HttpContext.Response.Body.WriteAsync(textBytes, 0, textBytes.Length);
		}

		#endregion

	}
}