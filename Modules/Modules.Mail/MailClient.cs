//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Modules.Database;
using MySqlConnector;
using System.Collections.Generic;
using System.IO;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using System;
using System.Diagnostics;

namespace Purrleo.Modules.Mail
{
	/// <summary>
	/// Implements SmtpClient wrapper functionality
	/// </summary>
	public sealed class MailClient
	{

		#region constructor

		/// <summary>
		/// Initializes a new instance of the MailClient class.
		/// </summary>
		/// <param name="key">Unique sender key</param>
		/// <param name="smtpAddress">Target smtp server</param>
		/// <param name="username">Client username (email)</param>
		/// <param name="password">Client password</param>
		/// <param name="port">Target port</param>
		public MailClient(string smtpAddress, string username, string password, int port)
		{
			Sender = username;
			Client = new SmtpClient(smtpAddress)
			{
				Port = port,
				Credentials = new NetworkCredential(username, password),
				EnableSsl = true
			};
		}

		#endregion

		#region members

		/// <summary>
		/// Sender mail address.
		/// </summary>
		public string Sender { get; }
		
		/// <summary>
		/// Wrapped SmtpClient
		/// </summary>
		public SmtpClient Client { get; }

		#endregion

		#region methods

		/// <summary>
		/// Read mail senders from the database and initialize a dictionary of MailClients.
		/// </summary>
		/// <param name="dbHandler"></param>
		/// <returns>Collection of keys mathced to initialized mailclients.</returns>
		public static Dictionary<string, MailClient> FromDatabase(DBHandler dbHandler)
		{
			Dictionary<string, MailClient> clients = new Dictionary<string, MailClient>();
			MySqlConnection connection = dbHandler.DBPool.Aquire();
			try
			{
				using (Stream? resourceStream = typeof(MailClient).Assembly.GetManifestResourceStream("Purrleo.Modules.Mail.Queries.SelectMailSenders.sql"))
				{
					if (resourceStream == null)
					{
						throw new NotImplementedException();
					}
					using (MySqlDataReader reader = dbHandler.ExecuteReaderQuery(resourceStream, connection))
					{
						while (reader.Read())
						{
							var client = new MailClient
							(
								reader.GetString("MseSmtpAddress"),
								reader.GetString("MseUsername"),
								reader.GetString("MsePassword"),
								reader.GetInt32("MseSmtpPort")
							);
							clients.Add(reader.GetString("MseKey"), client);
						}
					}
				}
			}
			finally
			{
				dbHandler.DBPool.Release(connection);
			}
			return clients;
		}

		/// <summary>
		/// Send a basic mail using the wrapped SmtpClient.
		/// </summary>
		/// <param name="receiver">Receiver mail address</param>
		/// <param name="subject">Mail subject</param>
		/// <param name="body">Mail body</param>
		/// <param name="html">Is the mail html</param>
		public void SendMail(string receiver, string subject, string body, bool html)
		{
			var message = new MailMessage(Sender, receiver, subject, body);
			message.IsBodyHtml = html;
			Client.Send(message);
		}

		/// <summary>
		/// Send a basic mail asynchronously using the wrapped SmtpClient.
		/// </summary>
		/// <param name="receiver">Receiver mail address</param>
		/// <param name="subject">Mail subject</param>
		/// <param name="body">Mail body</param>
		/// <param name="html">Is the mail html</param>
		public async Task SendMailAsync(string receiver, string subject, string body, bool html)
		{
			var message = new MailMessage(Sender, receiver, subject, body);
			message.IsBodyHtml = html;
			await Client.SendMailAsync(message);
		}

		#endregion

	}
}