//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Files.Message
{
	/// <summary>
	/// Implements functionality to handle the purrleo message file type.
	/// </summary>
	public sealed partial class FileHandler
	{
		/// <summary>
		/// Enumeration of the type of content wrapped by a Purrleo Message File.
		/// </summary>
		public enum ContentType
		{

			/// <summary>
			/// Raw binary data with no specification.
			/// </summary>
			[StringValue("RAW")]
			RAW = 0,

			/// <summary>
			/// Json string encoded to binary data.
			/// </summary>
			[StringValue("JSON")]
			JSON = 1,

			/// <summary>
			/// Xml string encoded to binary data.
			/// </summary>
			[StringValue("XML")]
			XML = 2

		}
	}
}
