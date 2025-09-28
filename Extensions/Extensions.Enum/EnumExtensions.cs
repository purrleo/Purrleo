//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System.Reflection;
using System;

namespace Purrleo.Extensions.Enum
{
	/// <summary>
	/// Implements <see cref="System.Enum">Enum</see> extending functionality.
	/// </summary>
	public static class EnumExtensions
	{

		#region string value methods

		/// <summary>
		/// From a string value get an enumeration of given enum by matching to <see cref="StringValue"/> attribute.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="value">String Value</param>
		/// <returns>Matched enum value of given type</returns>
		public static T FromStringValue<T>(string value) where T : System.Enum
		{
			foreach (FieldInfo? field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static))
			{
				if (field != null)
				{
					StringValue? attribute = field.GetCustomAttribute<StringValue>();
					if (attribute != null && attribute.Text == value)
					{
						return (T)field.GetValue(null)!;
					}
				}
			}
			throw new NotImplementedException($"Value '{value}' could not be matched to enumeration with '{typeof(StringValue)}' attribute of enum-type '{typeof(T)}'!");
		}
		
		/// <summary>
		/// From an enumeration of given enum type get the Text property of the StringValue attribute class.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="enumValue">Enumeration</param>
		/// <returns>String value</returns>
		public static string ToStringValue<T>(this T enumValue) where T : System.Enum
		{
			var field = typeof(T).GetField(enumValue.ToString());
			if (field != null)
			{
				StringValue? attribute = field.GetCustomAttribute<StringValue>();
				if (attribute != null)
				{
					return attribute.Text;
				}
			}
			throw new NotImplementedException($"Enumeration '{enumValue}' of enum-type '{typeof(T)}' does not implement the '{typeof(StringValue)}' attribute!");
		}

		#endregion

		#region database value methods

		/// <summary>
		/// From an object value get an enumeration of given enum by matching <see cref="DBValue"/> atrribute.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="value">Object Value</param>
		/// <returns>Matched enum value of given type</returns>
		public static T FromDBValue<T>(object value) where T : System.Enum
		{
			foreach (FieldInfo? field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static))
			{
				if (field != null)
				{
					DBValue? attribute = field.GetCustomAttribute<DBValue>();
					if (attribute != null && attribute.Value == value)
					{
						return (T)field.GetValue(null)!;
					}
				}
			}
			throw new NotImplementedException($"Value '{value}' could not be matched to enumeration with '{typeof(DBValue)}' attribute of enum-type '{typeof(T)}'!");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="enumValue">Enumeration</param>
		/// <returns>Matched enum value of given type</returns>
		public static object ToDBValue<T>(this T enumValue) where T : System.Enum
		{
			var field = typeof(T).GetField(enumValue.ToString());
			if (field != null)
			{
				DBValue? attribute = field.GetCustomAttribute<DBValue>();
				if (attribute != null)
				{
					return attribute.Value;
				}
			}
			throw new NotImplementedException($"Enumeration '{enumValue}' of enum-type '{typeof(T)}' does not implement the '{typeof(StringValue)}' attribute!");
		}

		#endregion

		#region enum key-value methods

		/// <summary>
		/// From an object value get an enumeration of given enum by matching to <see cref="EnumKeyValuePair"/> attribute.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="value">Object Value</param>
		/// <returns>Matched enumeration</returns>
		/// <exception cref="NotImplementedException">NotImplementedException</exception>
		public static T FromEnumKey<T>(string key)
		{
			foreach (FieldInfo? field in typeof(T).GetFields(BindingFlags.Public | BindingFlags.Static))
			{
				if (field != null)
				{
					EnumKeyValuePair? attribute = field.GetCustomAttribute<EnumKeyValuePair>();
					if (attribute != null && attribute.Key == key)
					{
						return (T)field.GetValue(null)!;
					}
				}
			}
			throw new NotImplementedException($"Key '{key}' could not be matched to enumeration with '{typeof(EnumKeyValuePair)}' attribute of enum-type '{typeof(T)}'!");
		}

		/// <summary>
		/// From an enumeration of given enum type get the Value property of the <see cref="EnumKeyValuePair"/> attribute class.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="enumValue">Enumeration</param>
		/// <returns>Value</returns>
		/// <exception cref="NotImplementedException">NotImplementedException is thrown if the field does not implement the <see cref="EnumKeyValuePair"/> attribute.</exception>
		public static string ToEnumKeyValue<T>(this T enumeration) where T : System.Enum
		{
			var field = typeof(T).GetField(enumeration.ToString());
			if (field != null)
			{
				EnumKeyValuePair? attribute = field.GetCustomAttribute<EnumKeyValuePair>();
				if (attribute != null)
				{
					return attribute.Value;
				}
			}
			throw new NotImplementedException($"Enumeration '{enumeration}' of enum-type '{typeof(T)}' does not implement the '{typeof(EnumKeyValuePair)}' attribute!");
		}

		/// <summary>
		/// From an object key return the matched value associated by the given enum types <see cref="EnumKeyValuePair"/> attribute class.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="key">Key</param>
		/// <returns>Value</returns>
		/// <exception cref="NotImplementedException">NotImplementedException is thrown if the field does not implement the <see cref="EnumKeyValuePair"/> attribute.</exception>
		public static string ToEnumKeyValue<T>(string key) where T : System.Enum
		{
			T enumValue = FromEnumKey<T>(key);
			var field = typeof(T).GetField(enumValue.ToString());
			if (field != null)
			{
				EnumKeyValuePair? attribute = field.GetCustomAttribute<EnumKeyValuePair>();
				if (attribute != null)
				{
					return attribute.Value;
				}
			}
			throw new NotImplementedException($"Enumeration '{enumValue}' of enum-type '{typeof(T)}' does not implement the '{typeof(EnumKeyValuePair)}' attribute!");
		}

		/// <summary>
		/// From an enumeration of given enum type get the Key property of the <see cref="EnumKeyValuePair"/> attribute class.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="enumValue">Enumeration</param>
		/// <returns>Value</returns>
		/// <exception cref="NotImplementedException">NotImplementedException</exception>
		public static object ToEnumKey<T>(this T enumValue) where T : System.Enum
		{
			var field = typeof(T).GetField(enumValue.ToString());
			if (field != null)
			{
				EnumKeyValuePair? attribute = field.GetCustomAttribute<EnumKeyValuePair>();
				if (attribute != null)
				{
					return attribute.Key;
				}
			}
			throw new NotImplementedException($"Enumeration '{enumValue}' of enum-type '{typeof(T)}' does not implement the '{typeof(EnumKeyValuePair)}' attribute!");
		}

		#endregion

	}
}