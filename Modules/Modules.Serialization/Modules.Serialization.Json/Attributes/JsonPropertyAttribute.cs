//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Collections.Generic;
using System;

namespace Purrleo.Modules.Serialization.Json.Attributes
{
	/// <summary>
	/// Implements json-property attribute functionality
	/// </summary>
	[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
	public sealed class JsonPropertyAttribute : Attribute
	{

		#region constants

		/// <summary>
		/// Allowed property types
		/// </summary>
		public static readonly HashSet<Type> AllowedTypes = new HashSet<Type> { typeof(string), typeof(int), typeof(float), typeof(double), typeof(decimal), typeof(bool), typeof(DateTime), typeof(Guid) };

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the JsonPropertyAttribute class
		/// </summary>
		/// <param name="key">Key</param>
		public JsonPropertyAttribute(string key)
		{
			Key = key;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Key
		/// </summary>
		public string Key { get; }

		#endregion

	}
}
