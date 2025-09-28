//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Database.Models.InternalObjects;
using Purrleo.Database.Models.Logs;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.DateTime;
using Purrleo.Extensions.JObject;
using Purrleo.Modules.Database;
using Purrleo.Modules.Database.Exceptions;
using Purrleo.Modules.Database.Extensions;
using MySqlConnector;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System;

namespace Purrleo.Modules.Logging
{
	/// <summary>
	/// Implements application logging functionality.
	/// </summary>
	public sealed partial class LoggingHandler
	{

		#region constants

		/// <summary>
		/// Extension for log files.
		/// </summary>
		private const string _logFileExtension = ".txt";

		#endregion

		#region constructors

		/// <summary>
		/// Initializes a new instance of the LoggingHandler class.
		/// </summary>
		/// <param name="appDataDirectory">Application app data directory</param>
		/// <param name="logSubDirectory">Dedicated log directory</param>
		public LoggingHandler(string appDataDirectory, string logSubDirectory)
		{
			LogDirectory = Path.Combine(appDataDirectory, logSubDirectory);
		}

		/// <summary>
		/// Initializes a new instance of the LoggingHandler class for remote logging.
		/// </summary>
		/// <param name="appDataDirectory">Application app data directory</param>
		/// <param name="logSubDirectory">Dedicated log directory</param>
		/// <param name="logType">LogType</param>
		/// <param name="dBHandler">DBHandler</param>
		public LoggingHandler(string appDataDirectory, string logSubDirectory, LogType logType, DBHandler dBHandler)
		{
			LogDirectory = Path.Combine(appDataDirectory, logSubDirectory);
			DBHandler = dBHandler;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the DBHandler for remote logging.
		/// </summary>
		public DBHandler? DBHandler { get; }

		/// <summary>
		/// Gets the FileQueue for controlled file access.
		/// </summary>
		private SemaphoreSlim FileQueue { get; } = new SemaphoreSlim(1,1);

		/// <summary>
		/// Gets the LogDirectory.
		/// </summary>
		private string LogDirectory { get; }

		/// <summary>
		/// Gets the LogFileName
		/// </summary>
		private string LogFileName
		{
			get
			{
				string file = DateTime.Today.ToFormatString(DateTimeFormat.Date) + _logFileExtension;
				return Path.Combine(LogDirectory, file);
			}
		}

		/// <summary>
		/// Gets the LogType
		/// </summary>
		public LogType LogType { get; } 

		#endregion

		#region methods

		/// <summary>
		/// Log to a local file
		/// </summary>
		/// <param name="text">Log content</param>
		/// <param name="date">Log date</param>
		public async Task LogLocalAsync(string text, DateTime? date)
		{
			await FileQueue.WaitAsync();
			try
			{
				if (!Directory.Exists(LogDirectory))
				{
					Directory.CreateDirectory(LogDirectory);
				}
				await File.AppendAllTextAsync(LogFileName, $"[{date?.ToString(DateTimeFormat.TimeStamp.ToStringValue())}]:\n{text}\n");
			}
			finally
			{
				FileQueue.Release();
			}
		}

		/// <summary>
		/// Log to a remote database
		/// </summary>
		/// <param name="text">Log content</param>
		/// <param name="date">Log date</param>
		public async Task LogRemoteAsync(string text, DateTime date)
		{
			if (DBHandler != null)
			{
				MySqlConnection connection = DBHandler.DBPool.Aquire();
				try
				{
					MySqlCommand cmd = new MySqlCommand(Program.PURR002200.ToStringValue(), connection) { CommandType = System.Data.CommandType.StoredProcedure };
					JObject metaData = new JObject();
					metaData.SetEnum(Key.LtySDesc, LogType.ToStringValue());
					metaData.SetEnum(Key.LogDate, date.ToFormatString(DateTimeFormat.TimeStamp));
					cmd.AddEnumParameter(DBHandler.ParameterType.MetaData, new MySqlParameter()
					{
						Direction = System.Data.ParameterDirection.Input,
						MySqlDbType = MySqlDbType.VarChar,
						Value = metaData.ToString()
					});
					cmd.AddEnumParameter(DBHandler.ParameterType.Body, new MySqlParameter()
					{
						Direction = System.Data.ParameterDirection.Input,
						MySqlDbType = MySqlDbType.Text,
						Value = text
					});
					await cmd.ExecuteNonQueryAsync();
				}
				finally
				{
					DBHandler.DBPool.Release(connection);
				}
			}
			else
			{
				throw new NoDatabaseAssignedException();
			}
		}

		#endregion

	}
}