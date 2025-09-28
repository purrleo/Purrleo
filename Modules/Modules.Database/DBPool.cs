//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using MySqlConnector;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Purrleo.Modules.Database
{
	/// <summary>
	/// Implements database connection pool management functionality.
	/// </summary>
	public sealed class DBPool
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="DBPool"/> class.
		/// </summary>
		/// <param name="access">The database access string</param>
		/// <param name="volume">The amount of connections to manage</param>
		public DBPool(string access, int volume)
		{
			for (int i0 = 0; i0 < volume; i0++)
			{
				var connection = new MySqlConnection(access);
				connection.Open();
				Pool.Add(connection);
			}
		}

		#endregion

		#region members

		/// <summary>
		/// Aquire lock object
		/// </summary>
		private object _queue = new object();
		
		/// <summary>
		/// Wait lock object
		/// </summary>
		private object _waiter = new object();
		
		/// <summary>
		/// The pool of connections
		/// </summary>
		private List<MySqlConnection> Pool = new List<MySqlConnection>();

		#endregion

		#region methods

		/// <summary>
		/// Acquire a connection from the pool.
		/// </summary>
		/// <returns>The database connection</returns>
		public MySqlConnection Aquire()
		{
			lock (_queue)
			{
				while (Pool.Count < 1)
				{
					Monitor.Wait(_waiter);
				}
				MySqlConnection connection = Pool.First();
				Pool.RemoveAt(0);
				return connection;
			}
		}
		
		/// <summary>
		/// Release a connection back to the pool.
		/// </summary>
		/// <param name="connection">The database connection</param>
		public void Release(MySqlConnection connection)
		{
			lock (_waiter)
			{
				Pool.Add(connection);
				Monitor.Pulse(_waiter);
			}
		}

		#endregion

	}
}
