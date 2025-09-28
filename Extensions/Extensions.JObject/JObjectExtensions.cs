//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;
using Newtonsoft.Json.Linq;
using System;

namespace Purrleo.Extensions.JObject
{
	/// <summary>
	/// Implements <see cref="Newtonsoft.Json.Linq.JObject">JObject</see> extending functionality.
	/// </summary>
	public static class JObjectExtensions
	{

		#region methods

		/// <summary>
		/// Get a field of a <see cref="Newtonsoft.Json.Linq.JObject"/> indexed by a dedicated <see cref="System.Enum"/>.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="jObject">JObject</param>
		/// <param name="enumeration">Index enumeration</param>
		/// <returns>Field Value</returns>
		public static JToken? GetEnum<T>(this Newtonsoft.Json.Linq.JObject jObject, T enumeration) where T : System.Enum
		{
			return jObject[enumeration.ToStringValue()];
		}

		/// <summary>
		/// Get a field of a <see cref="Newtonsoft.Json.Linq.JObject"/> indexed by a dedicated <see cref="System.Enum"/>.
		/// </summary>
		/// <typeparam name="ReturnT">Return Type</typeparam>
		/// <typeparam name="EnumT">Enum Type</typeparam>
		/// <param name="jObject">JObject</param>
		/// <param name="enumeration">Index enumeration</param>
		/// <returns>Field Value</returns>
		/// <exception cref="Exception"/>
		public static ReturnT? GetEnum<ReturnT, EnumT>(this Newtonsoft.Json.Linq.JObject jObject, EnumT enumeration) where EnumT : System.Enum
		{
			JToken? token = jObject[enumeration.ToStringValue()];
			if (token == null || token.Type == JTokenType.Null)
			{
				return default;
			}
			return token.ToObject<ReturnT>();
		}

		/// <summary>
		/// Set a field of a <see cref="Newtonsoft.Json.Linq.JObject"/> indexed by a dedicated <see cref="System.Enum"/>.
		/// </summary>
		/// <typeparam name="T">Enum Type</typeparam>
		/// <param name="jObject">JObject</param>
		/// <param name="enumeration">Index enumeration</param>
		/// <param name="value">Field Value</param>
		public static void SetEnum<T>(this Newtonsoft.Json.Linq.JObject jObject, T enumeration, object? value) where T : System.Enum
		{
			jObject[enumeration.ToStringValue()] = value != null ? new JValue(value) : null;
		}

		#endregion

	}
}