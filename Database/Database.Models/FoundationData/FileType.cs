//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models.FoundationData
{
	/// <summary>
	/// Enumeration of availiable filetypes.
	/// </summary>
	public enum FileType
	{

		/// <summary>
		/// No filetype / extension
		/// </summary>
		[DBValue("NONE")]
		[StringValue("")]
		None,

		/// <summary>
		/// Unregistered file type
		/// </summary>
		[DBValue("OTHER")]
		[StringValue("")]
		Other,

		#region data modeling

		/// <summary>
		/// Portable Network Graphic
		/// </summary>
		[DBValue("JSON")]
		[StringValue(".json")]
		Json,

		/// <summary>
		/// Portable Network Graphic
		/// </summary>
		[DBValue("XML")]
		[StringValue(".xml")]
		Xml,

		#endregion

		#region images

		/// <summary>
		/// Portable Network Graphic
		/// </summary>
		[DBValue("PNG")]
		[StringValue(".png")]
		Png,

		/// <summary>
		/// Joint Photographic Experts Group
		/// </summary>
		[DBValue("JPG")]
		[StringValue(".jpg")]
		Jpg,

		/// <summary>
		/// Joint Photographic Experts Group
		/// </summary>
		[DBValue("JPEG")]
		[StringValue(".jpeg")]
		Jpeg,

		#endregion

		#region internal

		/// <summary>
		/// Purrleo Message
		/// </summary>
		[DBValue("PLM")]
		[StringValue(".plm")]
		Plm,

		/// <summary>
		/// Purrleo Compressed
		/// </summary>
		[DBValue("PLC")]
		[StringValue(".plc")]
		Plc,

		#endregion

	}
}