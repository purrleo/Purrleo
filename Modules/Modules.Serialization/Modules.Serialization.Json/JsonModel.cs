//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.DateTime;
using Purrleo.Extensions.Guid;
using Purrleo.Modules.Serialization.Json.Attributes;
using Newtonsoft.Json.Linq;
using System.Reflection;
using System;

namespace Purrleo.Modules.Serialization.Json
{
	/// <summary>
	/// Implements model json serialization functionality
	/// </summary>
	/// <typeparam name="T">Serialized Type</typeparam>
	public class JsonModel<T> where T : JsonModel<T>, new()
	{

		#region methods

		/// <summary>
		/// Creates a model instance from a <see cref="JObject"/>.
		/// </summary>
		public static T FromJson(JObject jsonObject)
		{
			T instance = new T();
			PropertyInfo[] properties = typeof(T).GetProperties();
			foreach (PropertyInfo property in properties)
			{
				if (!IsAllowedType(property.PropertyType))
				{
					throw new InvalidOperationException($"The type '{property.PropertyType}' is not allowed for serialization/deserialization.");
				}
				JsonPropertyAttribute? jsonPropertyAttribute = property.GetCustomAttribute<JsonPropertyAttribute>();
				if (jsonPropertyAttribute != null)
				{
					JToken? token = jsonObject[jsonPropertyAttribute.Key];
					if (token != null)
					{
						if (property.PropertyType == typeof(DateTime))
						{
							string? dateTimeString = (string?)token.ToObject(property.PropertyType);
							if (dateTimeString != null)
							{
								property.SetValue(instance, DateTimeExtensions.FromFormatString(dateTimeString));
							}
							else
							{
								property.SetValue(instance, null);
							}
						}
						else if (property.PropertyType == typeof(Guid))
						{
							string? guidString = (string?)token.ToObject(property.PropertyType);
							if (guidString != null)
							{
								property.SetValue(instance, GuidExtensions.FromFormatString(guidString));
							}
							else
							{
								property.SetValue(instance, null);
							}
						}
						else
						{
							object? value = token.ToObject(property.PropertyType);
							property.SetValue(instance, value);
						}
					}
				}
			}
			return instance;
		}

		/// <summary>
		/// Creates a model instance from a json string representation.
		/// </summary>
		public static T FromString(string jsonString)
		{
			return FromJson(JObject.Parse(jsonString));
		}

		/// <summary>
		/// Converts the model to a <see cref="JObject"/>.
		/// </summary>
		public JObject ToJson()
		{
			JObject jsonObject = new JObject();
			PropertyInfo[] properties = GetType().GetProperties();
			foreach (PropertyInfo property in properties)
			{
				if (!IsAllowedType(property.PropertyType))
				{
					throw new InvalidOperationException($"The type '{property.PropertyType}' is not allowed for serialization/deserialization.");
				}
				JsonPropertyAttribute? jsonPropertyAttribute = property.GetCustomAttribute<JsonPropertyAttribute>();
				if (jsonPropertyAttribute != null && IsAllowedType(property.PropertyType))
				{
					
					if (property.PropertyType == typeof(DateTime) || property.PropertyType == typeof(DateTime?))
					{
						DateTime? dateTime = (DateTime?)property.GetValue(this);
						jsonObject[jsonPropertyAttribute.Key] = dateTime?.ToFormatString();
					}
					else if (property.PropertyType == typeof(Guid) || property.PropertyType == typeof(Guid?))
					{
						Guid? guid = (Guid?)property.GetValue(this);
						jsonObject[jsonPropertyAttribute.Key] = guid?.ToFormatString();
					}
					else
					{
						object? value = property.GetValue(this);
						jsonObject[jsonPropertyAttribute.Key] = value != null ? JToken.FromObject(value) : null;
					}
				}
			}
			return jsonObject;
		}

		/// <summary>
		/// Converts to json string representation.
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return ToJson().ToString();
		}

		/// <summary>
		/// Determines if a property type is allowed for serialization/deserialization
		/// </summary>
		private static bool IsAllowedType(Type type)
		{
			if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
			{
				Type? underlyingType = Nullable.GetUnderlyingType(type);
				if (underlyingType != null)
				{
					return JsonPropertyAttribute.AllowedTypes.Contains(underlyingType);
				}
				return false;
			}
			return JsonPropertyAttribute.AllowedTypes.Contains(type);
		}

		#endregion

	}
}