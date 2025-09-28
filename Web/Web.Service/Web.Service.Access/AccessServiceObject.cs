//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp;
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.Web.Service;
using Purrleo.Database.Models.InternalObjects;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using Newtonsoft.Json.Linq;
using System.Threading.Tasks;
using System;

namespace Purrleo.Web.Service.Access
{
	/// <summary>
	/// Implements API AccessService functionality.
	/// </summary>
	public sealed partial class AccessServiceObject : ServiceObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the <see cref="AccessServiceObject"/> class.
		/// </summary>
		/// <param name="config">AccessServiceConfig</param>
		public AccessServiceObject(AccessServiceConfig config) : base(config)
		{
			Domain = config.ServiceAddress;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="AccessServiceObject"/> class.
		/// </summary>
		/// <param name="config">AccessServiceConfig</param>
		/// <param name="args">Command line arguments</param>
		public AccessServiceObject(AccessServiceConfig config, string[] args) : base(config, args)
		{
			Domain = config.ServiceAddress;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets the Domain.
		/// </summary>
		public override string Domain { get; }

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
		/// <param name="input">Input Json</param>
		private static void HashInput(JObject input)
		{
			string? password = input.GetEnum<string, APIKey>(APIKey.Password);
			if (password != null)
			{
				input.SetEnum(APIKey.Password, Application.Service.Rfc2898Handler.Hash(password));
			}
		}

		/// <summary>
		/// Get the json api-request from a controller.
		/// </summary>
		/// <param name="controller">Controller</param>
		/// <returns>Request Json</returns>
		public static async Task<JObject> GetJsonInput(AccessServiceController controller)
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
		public static async Task ExecuteJsonProcedure(AccessServiceController controller, Program procedure)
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

		#endregion

	}
}