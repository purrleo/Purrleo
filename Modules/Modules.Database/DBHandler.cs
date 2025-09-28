//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Extensions.Enum;
using MySqlConnector;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System;
using Program = Purrleo.Database.Models.InternalObjects.Program;
using Purrleo.Modules.Database.Extensions;

namespace Purrleo.Modules.Database
{
	/// <summary>
	/// Implements database access functionality.
	/// </summary>
	public sealed partial class DBHandler
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the DBHandler class.
		/// </summary>
		/// <param name="config">Implemented resource configuration</param>
		public DBHandler(IDBConfig config)
		{
			DBPool = new DBPool($"Server={config.DBAddress};Uid={config.DBUsername};Pwd={config.DBPassword};Database={config.DBSchema};Allow User Variables=True", config.DBVolume);
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the DBPool
		/// </summary>
		public DBPool DBPool { get; }

		#endregion

		#region methods

		/// <summary>
		/// Execute a json database procedure taking a string output parameter and no input parameters.
		/// </summary>
		/// <param name="procedure">The procedure</param>
		/// <returns>The string output parameter</returns>
		public string ExecuteGetProcedure(Program procedure)
		{
			MySqlConnection connection = DBPool.Aquire();
			string result;
			try
			{
				MySqlCommand cmd = new MySqlCommand(procedure.ToStringValue(), connection) { CommandType = System.Data.CommandType.StoredProcedure };
				cmd.AddEnumParameter(ParameterType.Output, new MySqlParameter()
				{
					Direction = System.Data.ParameterDirection.Output,
					MySqlDbType = MySqlDbType.LongText
				});
				cmd.ExecuteNonQuery();
				result = cmd.GetEnumParameterValue<string>(ParameterType.Output);
			}
			finally
			{
				DBPool.Release(connection);
			}
			return result;
		}

		/// <summary>
		/// Execute a json database procedure taking a json input and a string output parameter.
		/// </summary>
		/// <param name="procedure">The procedure</param>
		/// <param name="jsonInput">The json input parameter</param>
		/// <returns>The string output parameter</returns>
		public string ExecuteJsonProcedureC(Program procedure, string jsonInput)
		{
			MySqlConnection connection = DBPool.Aquire();
			string result;
			try
			{
				MySqlCommand cmd = new MySqlCommand(procedure.ToStringValue(), connection) { CommandType = System.Data.CommandType.StoredProcedure };
				cmd.AddEnumParameter(ParameterType.Input, new MySqlParameter()
				{
					Direction = System.Data.ParameterDirection.Input,
					MySqlDbType = MySqlDbType.LongText,
					Value = jsonInput
				});
				cmd.AddEnumParameter(ParameterType.Output, new MySqlParameter()
				{
					Direction = System.Data.ParameterDirection.Output,
					MySqlDbType = MySqlDbType.LongText
				});
				cmd.ExecuteNonQuery();
				result = cmd.GetEnumParameterValue<string>(ParameterType.Output);
			}
			finally
			{
				DBPool.Release(connection);
			}
			return result;
		}

		/// <summary>
		/// Executes a query file as loaded utf-8 stream.
		/// </summary>
		/// <param name="queryStream">UTF-8 file stream</param>
		/// <returns>Result reader</returns>
		public MySqlDataReader ExecuteReaderQuery(Stream queryStream, MySqlConnection connection)
		{
			using (StreamReader reader = new StreamReader(queryStream, Encoding.UTF8))
			{
				string queryText = reader.ReadToEnd();
				MySqlCommand cmd = new MySqlCommand(queryText, connection);
				return cmd.ExecuteReader();
			}
		}

		/// <summary>
		/// Execute a scalar database query.
		/// </summary>
		/// <typeparam name="T">Datatype the query returns</typeparam>
		/// <param name="query">SQL Query</param>
		/// <param name="parameters">Parameter Dictionary</param>
		/// <returns>Scalar result</returns>
		public T ExecuteScalarQuery<T>(string query, Dictionary<string, object> parameters)
		{
			MySqlConnection connection = DBPool.Aquire();
			try
			{
				var cmd = new MySqlCommand(query, connection);
				foreach (string key in parameters.Keys)
				{
					cmd.Parameters.AddWithValue(key, parameters[key]);
				}
				return cmd.ExecuteScalar<T>();
			}
			finally
			{
				DBPool.Release(connection);
			}
		}

		/// <summary>
		/// Get a <see href="https://en.wikipedia.org/wiki/Universally_unique_identifier">UUID</see> from the database.
		/// </summary>
		/// <returns>A new UUID</returns>
		public Guid NewGuid()
		{
			MySqlConnection connection = DBPool.Aquire();
			try
			{
				MySqlCommand cmd = new MySqlCommand(Program.PURR002103.ToStringValue(), connection) { CommandType = System.Data.CommandType.StoredProcedure };
				MySqlParameter returnParam = new MySqlParameter() { Direction = System.Data.ParameterDirection.ReturnValue };
				cmd.Parameters.Add(returnParam);
				cmd.ExecuteNonQuery();
				return Guid.Parse((string)returnParam.Value!);
			}
			finally
			{
				DBPool.Release(connection);
			}
		}

		#endregion

	}
}
