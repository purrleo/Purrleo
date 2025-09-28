//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
namespace Purrleo.Tools.WF.DBBuilder.Models
{
	/// <summary>
	/// Implements Connection defenition functionality.
	/// </summary>
	public class Connection
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the Connection class.
		/// </summary>
		/// <param name="address">Address</param>
		/// <param name="username">Username</param>
		/// <param name="password">Password</param>
		/// <param name="schema">Schema</param>
		/// <param name="port">Port</param>
		/// <param name="reset">Reset the database when building?</param>
		public Connection(string address, string username, string password, string schema, int port, bool reset)
		{
			Address = address;
			Username = username;
			Password = password;
			Schema = schema;
			Port = port;
			Reset = reset;
		}

		#endregion

		#region members

		/// <summary>
		/// Address
		/// </summary>
		public string Address { get; }
		
		/// <summary>
		/// Username
		/// </summary>
		public string Username { get; }
		
		/// <summary>
		/// Password
		/// </summary>
		public string Password { get; }
		
		/// <summary>
		/// Schema
		/// </summary>
		public string Schema { get; }
		
		/// <summary>
		/// Port
		/// </summary>
		public int Port { get; }
		
		/// <summary>
		/// Reset the database when building?
		/// </summary>
		public bool Reset { get; }
		
		/// <summary>
		/// Is the connection valid?
		/// </summary>
		public bool Valid
		{
			get
			{
				return
					Address != null && Address.Length > 0 &&
					Username != null && Username.Length > 0 &&
					Password != null && Password.Length > 0 &&
					Schema != null && Schema.Length > 0;
			}
		}

		#endregion

	}
}
