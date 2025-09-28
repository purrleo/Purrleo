//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;
using MySqlConnector;
using System;

namespace Purrleo.Modules.Database.Extensions
{
	/// <summary>
	/// Implements extension functionality for the <see cref="MySqlCommand"/> class.
	/// </summary>
	public static class MySqlCommandExtensions
	{

		#region methods

		/// <summary>
		/// Add a parameter to a database command by given type enumeration.
		/// </summary>
		/// <param name="command">MySqlCommand</param>
		/// <param name="parameterType">Parameter type enumeration</param>
		/// <param name="parameter">Parameter</param>
		public static void AddEnumParameter(this MySqlCommand command, DBHandler.ParameterType parameterType, MySqlParameter parameter)
		{
			parameter.ParameterName = parameterType.ToStringValue();
			command.Parameters.Add(parameter);
		}

		/// <summary>
		/// Get parameters value from a database command by given type enumeration.
		/// </summary>
		/// <typeparam name="T">Expected value type</typeparam>
		/// <param name="command">MySqlCommand</param>
		/// <param name="parameterType">Parameter type enumeration</param>
		/// <returns>Value</returns>
		/// <exception cref="InvalidOperationException"/>
		public static T GetEnumParameterValue<T>(this MySqlCommand command, DBHandler.ParameterType parameterType)
		{
			object? valueObject = command.Parameters[parameterType.ToStringValue()].Value;
			if (valueObject == null)
			{
				throw new InvalidOperationException($"Parameter {parameterType.ToStringValue()} is missing in the command!");
			}
			T? value = (T?)valueObject;
			if (value == null)
			{
				throw new InvalidOperationException($"Parameter {parameterType.ToStringValue()} cant be converted to {typeof(T).FullName}!");
			}
			return value;
		}

		/// <summary>
		/// Execute a scalar command and try to return its result as given type.
		/// </summary>
		/// <typeparam name="T">Expected type</typeparam>
		/// <param name="command">MySqlCommand</param>
		/// <returns>Value</returns>
		/// <exception cref="InvalidOperationException"/>
		public static T ExecuteScalar<T>(this MySqlCommand command)
		{
			object? valueObject = command.ExecuteScalar();
			if (valueObject == null)
			{
				throw new InvalidOperationException("Command does not return any value!");
			}
			T? value = (T?)valueObject;
			if (value == null)
			{
				throw new InvalidOperationException($"Command return value can not be parsed to {typeof(T).FullName}!");
			}
			return value;
		}

		#endregion

	}
}
