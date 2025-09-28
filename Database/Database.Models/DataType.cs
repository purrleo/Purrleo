//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;

namespace Purrleo.Database.Models
{
	/// <summary>
	/// Enumeration of data type flags.
	/// </summary>
	public enum DataType
	{

		/// <summary>
		/// Integer value
		/// </summary>
		[StringValue("I")]
		[DBValue("I")]
		Integer,

		/// <summary>
		/// Varchar value
		/// </summary>
		[StringValue("C")]
		[DBValue("C")]
		Varchar,

		/// <summary>
		/// NUmeric value
		/// </summary>
		[StringValue("N")]
		[DBValue("N")]
		Numeric,

		/// <summary>
		/// Datetime value
		/// </summary>
		[StringValue("D")]
		[DBValue("D")]
		Datetime,

		/// <summary>
		/// Text (char large object) value
		/// </summary>
		[StringValue("T")]
		[DBValue("T")]
		Text,

		/// <summary>
		/// Binary large object value
		/// </summary>
		[StringValue("B")]
		[DBValue("B")]
		Blob,

		/// <summary>
		/// List of Values value
		/// </summary>
		[StringValue("L")]
		[DBValue("L")]
		LovValue

	}
}
