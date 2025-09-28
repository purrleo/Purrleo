//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Extensions.Enum
{
	/// <summary>
	/// Implements functionality to map enums to string values.
	/// </summary>
	[AttributeUsage(AttributeTargets.Field, Inherited = false)]
	public class EnumKeyValuePair : Attribute
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the EnumKeyValuePair class.
		/// </summary>
		/// <param name="key">Key</param>
		/// <param name="value">Value</param>
		public EnumKeyValuePair(string key, string value)
		{
			Key = key;
			Value = value;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Key
		/// </summary>
		public string Key { get; }

		/// <summary>
		/// Gets the Key
		/// </summary>
		public string Value { get; }

		#endregion

	}
}