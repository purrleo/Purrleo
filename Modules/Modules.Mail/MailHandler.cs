//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Database.Models.Profiles;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Modules.Database;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Program = Purrleo.Database.Models.InternalObjects.Program;

namespace Purrleo.Modules.Mail
{
	/// <summary>
	/// Implements mailing automation functionality.
	/// </summary>
    public sealed partial class MailHandler
	{

		#region cosntructors

		/// <summary>
		/// Initialize a new instance of the <see cref="MailHandler"/> class.
		/// </summary>
		/// <param name="databaseHandler">Managing DatabaseHandler</param>
		public MailHandler(DBHandler databaseHandler)
		{
			Clients = MailClient.FromDatabase(databaseHandler);
			DatabaseHandler = databaseHandler;
		}

		#endregion

		#region members

		/// <summary>
		/// Sender keys paired with SmtpClient instances.
		/// </summary>
		public Dictionary<string, MailClient> Clients { get; }
		
		/// <summary>
		/// Managing DatabaseHandler
		/// </summary>
		public DBHandler DatabaseHandler { get; }

		#endregion

		#region methods

		/// <summary>
		/// Send a mail from a database generated mail data-xml. (Purrleo.GenerateProfileMail)
		/// </summary>
		/// <param name="xml">Loaded xml mail-config</param>
		public void SendMail(XmlDocument xml)
		{
			string key = xml.SelectSingleNode("Data/Sender")!.InnerText;
			string receiver = xml.SelectSingleNode("Data/Receiver")!.InnerText;
			string subject = xml.SelectSingleNode("Data/Subject")!.InnerText;
			string body = xml.SelectSingleNode("Data/Body")!.InnerText;
			bool html = xml.SelectSingleNode("Data/Html")!.InnerText == "Y";
			Clients[key].SendMail(receiver, subject, body, html);
		}

		/// <summary>
		/// Send a mail from an occured profile event.
		/// </summary>
		/// <param name="proId">Profile Id</param>
		/// <param name="mailType">Mail type</param>
		public void SendMail(int proId, string mailType)
		{
			var request = new JObject();
			request.SetEnum(MailKey.ProId, proId);
			request.SetEnum(MailKey.MtyKey, mailType);
			var response = new XmlDocument();
			response.LoadXml(DatabaseHandler.ExecuteJsonProcedureC(Program.PURR002430, request.ToString()));
			SendMail(response);
		}

		/// <summary>
		/// Send a mail from an occured profile event.
		/// </summary>
		/// <param name="proId">Profile Id</param>
		/// <param name="mailType">Mail type</param>
		/// <param name="profileActionType">Profile action type</param>
		/// <param name="pfaActionKey">Profile action key</param>
		public void SendMail(int proId, string mailType, ProfileActionType profileActionType, string pfaActionKey)
		{
			var request = new JObject();
			request.SetEnum(MailKey.ProId, proId);
			request.SetEnum(MailKey.MtyKey, mailType);
			request.SetEnum(MailKey.PatSDesc, profileActionType.ToStringValue());
			request.SetEnum(MailKey.PfaActionKey, pfaActionKey);
			var response = new XmlDocument();
			response.LoadXml(DatabaseHandler.ExecuteJsonProcedureC(Program.PURR002430, request.ToString()));
			SendMail(response);
		}

		/// <summary>
		/// Send a mail from a database generated mail data-xml. (Purrleo.GenerateProfileMail)
		/// </summary>
		/// <param name="xml">Loaded xml mail-config</param>
		public async Task SendMailAsync(XmlDocument xml)
		{
			string key = xml.SelectSingleNode("Data/Sender")!.InnerText;
			string receiver = xml.SelectSingleNode("Data/Receiver")!.InnerText;
			string subject = xml.SelectSingleNode("Data/Subject")!.InnerText;
			string body = xml.SelectSingleNode("Data/Body")!.InnerText;
			bool html = xml.SelectSingleNode("Data/Html")!.InnerText == "Y";
			await Clients[key].SendMailAsync(receiver, subject, body, html);
		}

		/// <summary>
		/// Send a mail from an occured profile event.
		/// </summary>
		/// <param name="proId">Profile Id</param>
		/// <param name="mailType">Mail type</param>
		public async Task SendMailAsync(int proId, string mailType)
		{
			var request = new JObject();
			request.SetEnum(MailKey.ProId, proId);
			request.SetEnum(MailKey.MtyKey, mailType);
			var response = new XmlDocument();
			response.LoadXml(DatabaseHandler.ExecuteJsonProcedureC(Program.PURR002430, request.ToString()));
			await SendMailAsync(response);
		}

		/// <summary>
		/// Send a mail from an occured profile event.
		/// </summary>
		/// <param name="proId">Profile Id</param>
		/// <param name="mailType">Mail type</param>
		/// <param name="profileActionType">Profile action type</param>
		/// <param name="pfaActionKey">Profile action key</param>
		public async Task SendMailAsync(int proId, string mailType, ProfileActionType profileActionType, string pfaActionKey)
		{
			var request = new JObject();
			request.SetEnum(MailKey.ProId, proId);
			request.SetEnum(MailKey.MtyKey, mailType);
			request.SetEnum(MailKey.PatSDesc, profileActionType.ToStringValue());
			request.SetEnum(MailKey.PfaActionKey, pfaActionKey);
			var response = new XmlDocument();
			response.LoadXml(DatabaseHandler.ExecuteJsonProcedureC(Program.PURR002430, request.ToString()));
			await SendMailAsync(response);
		}

		#endregion

	}
}