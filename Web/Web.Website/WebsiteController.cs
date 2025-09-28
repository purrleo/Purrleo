//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp.Models;
using Purrleo.Core.WebApp;
using Purrleo.Core.Web.API.Models;
using Purrleo.Database.Models.FoundationData;
using Purrleo.Extensions.DateTime;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.Guid;
using Purrleo.Extensions.JObject;
using Purrleo.Web.Website.Models;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System;
using System.IO;

namespace Purrleo.Web.Website
{
	/// <summary>
	/// Implements base controller functionality for website controllers.
	/// </summary>
	public abstract partial class WebsiteController : WebController
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the WebsiteController class.
		/// </summary>
		/// <param name="websiteObject">WebsiteObject</param>
		/// <param name="context">HttpContext</param>
		public WebsiteController(WebsiteObject websiteObject, HttpContext context) : base(websiteObject, context)
		{
			WebsiteObject = websiteObject;
		}

		#endregion

		#region properties

		/// <summary>
		/// Gets or sets the ClientType as string.
		/// </summary>
		public string ClientTypeString
		{
			get
			{
				return ClientType.ToStringValue();
			}
			protected set
			{
				ClientType = EnumExtensions.FromStringValue<ClientType>(value);
			}
		}

		/// <summary>
		/// Gets or sets the ClientType.
		/// </summary>
		public ClientType ClientType
		{
			get
			{
				string? cookieClientType = GetCookie(Key.ClientType);
				if (string.IsNullOrEmpty(cookieClientType))
				{
					ClientType environmentClientType = ClientType.Desktop;
					string userAgent = Request.Headers["User-Agent"].ToString().ToLower();
					if (userAgent.Contains("mobile") || userAgent.Contains("android") || userAgent.Contains("iphone") || userAgent.Contains("ipad"))
					{
						environmentClientType = ClientType.Mobile;
					}
					SetCookie(Key.ClientType, environmentClientType.ToStringValue());
					return environmentClientType;
				}
				return EnumExtensions.FromStringValue<ClientType>(cookieClientType);
			}
			protected set
			{
				SetCookie(Key.ClientType, value.ToStringValue());
			}
		}

		/// <summary>
		/// Gets or sets the Language as string.
		/// </summary>
		public string LanguageString
		{
			get
			{
				return Language.ToStringValue();
			}
			protected set
			{
				Language = EnumExtensions.FromStringValue<Language>(value);
			}
		}

		/// <summary>
		/// Gets or sets the Language.
		/// </summary>
		public Language Language
		{
			get
			{
				string? cookieLanguage = GetCookie(Key.Language);
				if (cookieLanguage != null)
				{
					return EnumExtensions.FromStringValue<Language>(cookieLanguage);
				}
				Language environmentLanguage = Language.English;
				try
				{
					var languages = Request.GetTypedHeaders().AcceptLanguage?.OrderByDescending(x => x.Quality ?? 1).Select(x => x.Value.ToString()).ToList() ?? new List<string>();
					foreach (string language in languages)
					{
						switch (language.Substring(0, 2))
						{
							case "en": environmentLanguage = Language.English; break;
							case "de": environmentLanguage = Language.German; break;
						}
					}
					SetCookie(Key.Language, environmentLanguage.ToStringValue());
				}
				catch (Exception ex)
				{
					_ = WebsiteObject.ErrorHandler.Log(ex);
					environmentLanguage = Language.English;
				}
				return environmentLanguage;
			}
			protected set
			{
				SetCookie(Key.Language, value.ToStringValue());
			}
		}

		public string? SessionGuidString
		{
			get
			{
				return GetCookie(Key.Guid);
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					DeleteCookie(Key.Guid);
					return;
				}
				SetCookie(Key.Guid, value);
			}
		}

		/// <summary>
		/// Gets or sets the Guid.
		/// </summary>
		public Guid? SessionGuid
		{
			get
			{
				string? guidString = SessionGuidString;
                if (guidString != null)
                {
					return GuidExtensions.FromFormatString(guidString, GuidFormat.NoHyphens);
				}
				return null;
			}
			set
			{
				if (value != null)
				{
					SessionGuidString = ((Guid)value).ToFormatString();
				}
				else
				{
					SessionGuidString = null;
					DeleteCookie(Key.Guid);
				}
				
			}
		}

		/// <summary>
		/// Gets or sets the Theme as string.
		/// </summary>
		public string ThemeString
		{
			get
			{
				return Theme.ToStringValue();
			}
			set
			{
				Theme = EnumExtensions.FromStringValue<Theme>(value);
			}
		}

		/// <summary>
		/// Gets or sets the Theme.
		/// </summary>
		protected Theme Theme
		{
			get
			{
				string? cookieTheme = GetCookie(Key.Theme);
				if (string.IsNullOrEmpty(cookieTheme))
				{
					SetCookie(Key.Theme, Theme.Light.ToStringValue());
					return Theme.Light;
				}
				return EnumExtensions.FromStringValue<Theme>(cookieTheme);
			}
			set
			{
				SetCookie(Key.Theme, value.ToStringValue());
			}
		}

		/// <summary>
		/// Gets the WebsiteObject.
		/// </summary>
		protected WebsiteObject WebsiteObject { get; }

		#endregion

		#region util methods

		/// <summary>
		/// Gets a value from the query.
		/// </summary>
		/// <param name="key">Query Key</param>
		/// <returns>Url Query Value</returns>
		protected string? GetQueryParameter(Key key)
		{
			return Request.Query[key.ToStringValue()];
		}

		/// <summary>
		/// Set the session fields of a json request.
		/// </summary>
		/// <param name="request">Json Request</param>
		protected void SetSessionData(JObject request)
		{
			request.SetEnum(APIKey.LoginType, APILoginType.WebSessionGuid.ToStringValue());
			request.SetEnum(APIKey.Guid, GetCookie(Key.Guid, false));
		}

		/// <summary>
		/// Write a view to the HttpResponse.
		/// </summary>
		/// <param name="view">Loaded view-html</param>
		protected async Task WriteViewResponseAsync(string view)
		{
			await WriteTextResponseAsync(view, MimeType.Html);
		}

		#endregion

		#region cookie methods

		/// <summary>
		/// Deletes a cookie with the given properties from the response.
		/// </summary>
		/// <param name="key">CookieKey</param>
		/// <param name="path">Path</param>
		/// <param name="valid">Valid</param>
		protected void DeleteCookie(Key key, string path, DateTime? valid)
		{
			Response.Cookies.Delete(key.ToString(), new CookieOptions
			{
				Domain = WebsiteObject.CookieDomain,
				Expires = valid,
				IsEssential = true,
				HttpOnly = false,
				Path = path,
				SameSite = SameSiteMode.None,
				Secure = WebsiteObject.SecureCookie
			});
		}

		/// <summary>
		/// Deletes a cookie with the default properties from the response.
		/// </summary>
		/// <param name="key">Key enumeration</param>
		protected void DeleteCookie(Key key)
		{
			DeleteCookie(key, "/", null);
		}

		/// <summary>
		/// Gets a cookie from the request.
		/// </summary>
		/// <param name="key">Key enumeration</param>
		/// <returns>Cookie value</returns>
		protected string? GetCookie(Key key, bool decryptAES = false)
		{
			return Request.Cookies[key.ToString()];
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="key">Key enumeration</param>
		/// <param name="decryptAES"></param>
		/// <returns></returns>
		protected int? GetIntCookie(Key key, bool decryptAES = false)
		{
			string? intString = GetCookie(key, decryptAES);
            if (intString == null)
            {
				return null;
            }
            return int.Parse(intString);
		}

		/// <summary>
		/// Sets a cookie with the given properties in the response.
		/// </summary>
		/// <param name="key">Key enumeration</param>
		/// <param name="path">Path</param>
		/// <param name="valid">Valid</param>
		/// <param name="value">Value</param>
		protected void SetCookie(Key key, string path, DateTime? valid, string value, bool encryptAES = false)
		{
			string cookieValue = encryptAES ? WebsiteObject.AESHandler.Encrypt(value) : value;
			Response.Cookies.Append(key.ToString(), cookieValue, new CookieOptions
			{
				Domain = WebsiteObject.CookieDomain,
				Expires = valid,
				IsEssential = true,
				HttpOnly = false,
				Path = path,
				SameSite = SameSiteMode.None,
				Secure = WebsiteObject.SecureCookie
			});
		}

		/// <summary>
		/// Sets a cookie with the default properties in the response.
		/// </summary>
		/// <param name="key">Key enumeration</param>
		/// <param name="value">Value</param>
		protected void SetCookie(Key key, string value, bool encryptAES = false)
		{
			SetCookie(key, "/", null, value, encryptAES);
		}

		/// <summary>
		/// Sets a cookie with the given properties in the response.
		/// </summary>
		/// <typeparam name="T">Value type</typeparam>
		/// <param name="key">Key enumeration</param>
		/// <param name="path">Cookie path</param>
		/// <param name="valid">Valid-To date</param>
		/// <param name="value">Int value</param>
		/// <param name="encryptAES">Encrypt int string representation</param>
		protected void SetCookie(Key key, string path, DateTime? valid, int value, bool encryptAES = false)
		{
			string stringValue = value.ToString();
			if (stringValue == null)
			{
				return;
			}
			SetCookie(key, path, valid, stringValue, encryptAES);
		}

		/// <summary>
		/// Sets a cookie with the default properties in the response.
		/// </summary>
		/// <typeparam name="T">Value type</typeparam>
		/// <param name="key">Key enumeration</param>
		/// <param name="value">Int value</param>
		/// <param name="encryptAES">Encrypt int string representation</param>
		protected void SetCookie(Key key, int value, bool encryptAES = false)
		{
			SetCookie(key, "/", null, value, encryptAES);
		}

		#endregion

		#region html builder methods

		/// <summary>
		/// Gets a view file.
		/// </summary>
		/// <param name="file">File subpath with out extension.</param>
		/// <returns>File content as string.</returns>
		protected string GetHtml(string file)
		{
			string path = Path.Combine(WebsiteObject.ViewDirectory, $"{file}.{MimeType.Html.ToEnumKey()}");
			return System.IO.File.ReadAllText(path);
		}

		/// <summary>
		/// Gets a views localization file.
		/// </summary>
		/// <param name="file">File subpath with out extension.</param>
		/// <returns>File content parsed to <see cref="JObject"/>.</returns>
		protected JObject GetLocalization(string file)
		{
			string path = Path.Combine(WebsiteObject.ViewDirectory, $"{file}.{Language.ToStringValue()}.{MimeType.Json.ToEnumKey()}");
			try
			{
				string fileContent = System.IO.File.ReadAllText(path);
				return JObject.Parse(fileContent);
			}
			catch (FileNotFoundException)
			{
				return new JObject();
			}
		}

		/// <summary>
		/// Loads a document and replaces its parameters.
		/// </summary>
		/// <param name="documentName">File subpath with out extension.</param>
		/// <returns>Document html as string.</returns>
		protected string LoadDocument(string documentName)
		{
			string html = GetHtml($"documents/{documentName}");
			ReplaceHtmlItems(ref html, GetLocalization($"documents/{documentName}"));
			return html;
		}

		/// <summary>
		/// Loads a form and replaces its parameters.
		/// </summary>
		/// <param name="formName">File subpath with out extension.</param>
		/// <returns>Form html as string.</returns>
		protected string LoadForm(string formName)
		{
			string html = GetHtml($"forms/{formName}");
			ReplaceHtmlItems(ref html, GetLocalization($"forms/{formName}"));
			return html;
		}

		/// <summary>
		/// Replace a html's items.
		/// </summary>
		/// <param name="view">View</param>
		/// <param name="localization">Json Localization</param>
		protected void ReplaceHtmlItems(ref string view, JObject localization)
		{
			// Environment Fields...
			string? actionKey = GetQueryParameter(Key.ActionKey);
			string? actionType = GetQueryParameter(Key.ActionType);
			string? redirect = GetQueryParameter(Key.Redirect);
			ReplaceItem(ref view, "Environment.ActionKey", actionKey != null ? actionKey : string.Empty);
			ReplaceItem(ref view, "Environment.ActionType", actionType != null ? actionType : string.Empty);
			ReplaceItem(ref view, "Environment.ClientType", ClientTypeString);
			ReplaceItem(ref view, "Environment.Domain", WebsiteObject.Domain);
			ReplaceItem(ref view, "Environment.Language", LanguageString);
			ReplaceItem(ref view, "Environment.Redirect", redirect ?? string.Empty);
			ReplaceItem(ref view, "Environment.RedirectEncoded", redirect != null ? WebUtility.UrlEncode(redirect) : string.Empty);
			ReplaceItem(ref view, "Environment.Theme", ThemeString);
			ReplaceItem(ref view, "Environment.Version", WebsiteObject.Version);
			ReplaceItem(ref view, "Environment.Year", DateTime.Now.ToFormatString(DateTimeFormat.Year));
			
			// Localization Fields...
			foreach (JProperty property in localization.Properties())
			{
				ReplaceItem(ref view, $"Localization.{property.Name}", property.Value.ToString());
			}
		}

		/// <summary>
		/// Replace a string parameter!
		/// </summary>
		/// <param name="view">View</param>
		/// <param name="key">Parameter Key</param>
		/// <param name="value">Replacement Value</param>
		protected void ReplaceItem(ref string view, string key, string value)
		{
			view = view.Replace("{Item!" + key + "}", value);
		}

		#endregion

	}
}