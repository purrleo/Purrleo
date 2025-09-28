//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Core.WebApp.Models
{
	/// <summary>
	/// Enumeration of registered mime types.
	/// </summary>
	public enum MimeType
	{

		/// <summary>
		/// Plain text file.
		/// </summary>
		[EnumKeyValuePair("txt", "text/plain")]
		Plain,

		/// <summary>
		/// Hyper Text Markup Language file.
		/// </summary>
		[EnumKeyValuePair("html", "text/html")]
		Html,

		/// <summary>
		/// Class Stylesheet file.
		/// </summary>
		[EnumKeyValuePair("css", "text/css")]
		Css,

		/// <summary>
		/// Javascript file.
		/// </summary>
		[EnumKeyValuePair("js", "application/javascript")]
		Js,

		/// <summary>
		/// Typescript file.
		/// </summary>
		[EnumKeyValuePair("js", "application/typescript")]
		Ts,

		/// <summary>
		/// Portable Network Graphic file.
		/// </summary>
		[EnumKeyValuePair("png", "image/png")]
		Png,

		/// <summary>
		/// Joint Photographic Experts Group file.
		/// </summary>
		[EnumKeyValuePair("jpg", "image/jpeg")]
		Jpg,

		/// <summary>
		/// Icon File.
		/// </summary>
		[EnumKeyValuePair("ico", "image/x-icon")]
		Icon,

		/// <summary>
		/// Portable Document Format file.
		/// </summary>
		[EnumKeyValuePair("pdf", "application/pdf")]
		Pdf,

		/// <summary>
		/// Extensible Markup Language file.
		/// </summary>
		[EnumKeyValuePair("xml", "application/xml")]
		Xml,

		/// <summary>
		/// Javascript Object Notation file.
		/// </summary>
		[EnumKeyValuePair("json", "application/json")]
		Json,

		/// <summary>
		/// True Type Font file.
		/// </summary>
		[EnumKeyValuePair("ttf", "font/ttf")]
		Ttf,

		/// <summary>
		/// Purrleo Message file.
		/// </summary>
		[EnumKeyValuePair("plm", "application/plm")]
		Plm,

		/// <summary>
		/// Scalable Vector Graphics file.
		/// </summary>
		[EnumKeyValuePair("svg", "image/svg+xml")]
		Svg

	}
}