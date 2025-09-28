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
		/// Enumeration of keys commonly used keys in the header of a Purrleo Message File.
		/// </summary>
		public enum HeaderKey
		{

			/// <summary>
			/// Created header Key
			/// </summary>
			[StringValue("CREATED")]
			Created,

			/// <summary>
			/// File-type header key
			/// </summary>
			[StringValue("TYPE")]
			Type,

		}
	}
}
