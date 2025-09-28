//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp;
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.Web.API;
using Purrleo.Core.Web.Service;
using Purrleo.Database.Models.InternalObjects;
using Purrleo.Database.Models.Profiles;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using Purrleo.Modules.Authentication;
using Purrleo.Modules.Mail;
using Purrleo.Web.API.Profile.Models;
using Purrleo.Web.API.Profile;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System;

namespace Purrleo.Web.Service.Profile
{
    /// <summary>
    /// Implements API ProfileService functionality.
    /// </summary>
    public sealed partial class ProfileServiceObject : ServiceObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="ProfileServiceObject"/> class.
		/// </summary>
		/// <param name="config">ProfileServiceConfig</param>
		public ProfileServiceObject(ProfileServiceConfig config) : base(config)
		{
			Domain = config.ServiceAddress;
			MailHandler = new MailHandler(DBHandler);
			// GenerationHandler = new GenerationHandler(config.GenerationCharacters, config.GenerationLength);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="ProfileServiceObject"/> class.
		/// </summary>
		/// <param name="config">ServiceConfig</param>
		/// <param name="args">Command line arguments</param>
		public ProfileServiceObject(ProfileServiceConfig config, string[] args) : base(config, args)
		{
			Domain = config.ServiceAddress;
			MailHandler = new MailHandler(DBHandler);
			// GenerationHandler = new GenerationHandler(config.GenerationCharacters, config.GenerationLength);
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Domain.
		/// </summary>
		public override string Domain { get; }

		/// <summary>
		/// Gets the GenerationHandler.
		/// </summary>
		public GenerationHandler GenerationHandler { get; }

		/// <summary>
		/// Gets the MailHandler.
		/// </summary>
		public MailHandler MailHandler { get; }

		#endregion

		#region app methods

		/// <summary>
		/// Internal logic for <see cref="WebAppObject.Initialize"/>.
		/// </summary>
		protected override void InitializeInternal()
		{
			Application.Service = this;
		}

		#endregion

		#region service methods

		/// <summary>
		/// Hash the password fields of a given json input.
		/// </summary>
		private static void HashInput(JObject input)
		{
			ProfileServiceObject service = Application.Service;
			string? password = input.GetEnum<string, APIKey>(APIKey.Password);
			if (password != null)
			{
				input.SetEnum(APIKey.Password, service.Rfc2898Handler.Hash(password));
			}
			string? proPassword = input.GetEnum<string, ProfileAPIObject.Key>(ProfileAPIObject.Key.ProPassword);
			if (proPassword != null)
			{
				input.SetEnum(ProfileAPIObject.Key.ProPassword, service.Rfc2898Handler.Hash(proPassword));
			}
		}

		/// <summary>
		/// Get the json api-request from a controller.
		/// </summary>
		/// <param name="controller">Controller</param>
		/// <returns>Request Json</returns>
		private static async Task<JObject> GetJsonInput(ProfileServiceController controller)
		{
			FileHandler request = await GetMessageAsync(controller.Request);
			JObject input = request.ToJson();
			HashInput(input);
			return input;
		}

		/// <summary>
		/// Execute an api procedure on the database.
		/// </summary>
		/// <param name="controller">Executing api controller</param>
		/// <param name="procedure">Procedure</param>
		public static async Task ExecuteJsonProcedure(ProfileServiceController controller, Program procedure)
		{
			try
			{
				JObject input = await GetJsonInput(controller);
				string response = Application.Service.DBHandler.ExecuteJsonProcedureC(procedure, input.ToString());
				await controller.WritePLMResponseAsync(FileHandler.FromData(FileHandler.ContentType.JSON, response));
			}
			catch (Exception ex)
			{
				_ = Application.Service.ErrorHandler.Log(ex);
				await controller.WritePLMResponseAsync(APIState.Error);
			}
		}
		
		/// <summary>
		/// Execute a api function on the database and send a corresponding mail.
		/// </summary>
		/// <param name="controller">Executing api controller</param>
		/// <param name="procedure">Procedure</param>
		/// <param name="mailType">Mail type key</param>
		public static async Task ExecuteJsonProcedure(ProfileServiceController controller, Program procedure, ProfileMailType mailType)
		{
			try
			{
				JObject input = await GetJsonInput(controller);
				JObject response = JObject.Parse(Application.Service.DBHandler.ExecuteJsonProcedureC(procedure, input.ToString()));
				if ((string?)response[APIKey.State] == APIState.Ok.ToStringValue())
				{
					int id = response.GetEnum<int, ProfileAPIObject.Key>(ProfileAPIObject.Key.ProId);
					_ = Application.Service.MailHandler.SendMailAsync(id, mailType.ToStringValue());
				}
				await controller.WritePLMResponseAsync(FileHandler.FromJson(response));
			}
			catch (Exception ex)
			{
				_ = Application.Service.ErrorHandler.Log(ex);
				await controller.WritePLMResponseAsync(APIState.Error);
			}
		}

		/// <summary>
		/// Execute a api function on the database and send a corresponding mail.
		/// </summary>
		/// <param name="controller">Executing api controller</param>
		/// <param name="procedure">Procedure</param>
		/// <param name="mailType">Mail type key</param>
		/// <param name="profileActionType">Profile action type</param>
		public static async Task ExecuteJsonProcedure(ProfileServiceController controller, Program procedure, ProfileMailType mailType, ProfileActionType profileActionType)
		{
			try
			{
				JObject input = await GetJsonInput(controller);
				JObject response = JObject.Parse(Application.Service.DBHandler.ExecuteJsonProcedureC(procedure, input.ToString()));
				if (APIObject.GetAPIState(response) == APIState.Ok)
				{
					int id = response.GetEnum<int, ProfileAPIObject.Key>(ProfileAPIObject.Key.ProId);
					string pfaActionKey = response.GetEnum<string, ProfileAPIObject.Key>(ProfileAPIObject.Key.PfaActionKey)!;
					await Application.Service.MailHandler.SendMailAsync(id, mailType.ToStringValue(), profileActionType, pfaActionKey);
				}
				await controller.WritePLMResponseAsync(FileHandler.FromJson(response));
			}
			catch (Exception ex)
			{
				_ = Application.Service.ErrorHandler.Log(ex);
				await controller.WritePLMResponseAsync(APIState.Error);
			}
		}

		#endregion

	}
}