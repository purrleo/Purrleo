//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.App;
using Purrleo.Tools.WF.DBBuilder.Models;
using MySqlConnector;
using System.IO;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace Purrleo.Tools.WF.DBBuilder
{
    /// <summary>
    /// Implements application functionality.
    /// </summary>
    public sealed class DBBuilderObject : AppObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Installer class.
		/// </summary>
		/// <param name="databaseConfig">ResourceProvider Implementation</param>
		public DBBuilderObject(DBBuilderConfig config) : base(config)
		{
			ScriptCollection = new ScriptCollection();
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the ScriptCollection.
		/// </summary>
		public ScriptCollection ScriptCollection { get; set; }
		
		/// <summary>
		/// Gets or sets the Connection.
		/// </summary>
		public Connection? Connection { get; set; }

		#endregion

		#region app methods

		/// <summary>
		/// Run the Windows Forms application.
		/// </summary>
		public void Run()
		{
			ApplicationConfiguration.Initialize();
			System.Windows.Forms.Application.EnableVisualStyles();
			System.Windows.Forms.Application.Run(new MainForm());
		}

		#endregion

		#region builder methods

		/// <summary>
		/// Execute all scripts on the database using the connection.
		/// </summary>
		/// <param name="log">Callback for logging</param>
		/// <param name="cancellationToken">Cancellation Token</param>
		public async Task Execute(Action<string> log, CancellationToken cancellationToken)
		{
			log("Starting Execution!");
			if (Connection == null)
			{
				throw new Exception("Connection not initialized!");
			}
			string access = $"Server={Connection.Address};Uid={Connection.Username};Pwd={Connection.Password};Database={Connection.Schema};Allow User Variables=True";
			try
			{
				using (MySqlConnection mySqlConnection = new MySqlConnection(access))
				{
					mySqlConnection.Open();
					if (Connection.Reset)
					{
						log($"\nReseting schema '{Connection.Schema}'");
						MySqlCommand cmd = new MySqlCommand($"drop schema {Connection.Schema}; create schema {Connection.Schema};", mySqlConnection);
						await cmd.ExecuteNonQueryAsync(cancellationToken);
					}
					foreach (Script script in ScriptCollection.Scripts)
					{
						log($"\nExecute Script '{script.Name}'");
						string query = File.ReadAllText(script.Path);
						MySqlCommand cmd = new MySqlCommand(query, mySqlConnection);
						await cmd.ExecuteNonQueryAsync(cancellationToken);
					}
					mySqlConnection.Close();
				}
			}
			catch (Exception ex)
			{
				log($"\n{ex.Message}");
				return;
			}
			log("\nFinished Execution!");
		}

		#endregion

	}
}
