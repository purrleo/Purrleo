//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Extensions.Enum
{
	/// <summary>
	/// Implements functionality to map enums to string values.
	/// </summary>
	[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	public sealed class StringValue : Attribute
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Value attribute class.
		/// </summary>
		/// <param name="text">Text</param>
		public StringValue(string text)
		{
			Text = text;
		}

		#endregion

		#region members

		/// <summary>
		/// Text
		/// </summary>
		public string Text { get; }

		#endregion

	}
}
