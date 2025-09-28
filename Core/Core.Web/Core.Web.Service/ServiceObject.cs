//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using Purrleo.Core.WebApp;
using Purrleo.Core.Web.API.Models;
using Purrleo.Core.Web.Service.Config;
using Purrleo.Database.Models.InternalObjects;
using Purrleo.Extensions.Enum;
using Purrleo.Extensions.JObject;
using Purrleo.Files.Message;
using Purrleo.Modules.Authentication;
using Purrleo.Modules.Database;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MySqlConnector;
using Newtonsoft.Json.Linq;
using System.IO;
using System.Threading.Tasks;

namespace Purrleo.Core.Web.Service
{
    /// <summary>
    /// Base class for a purrleo Service.
    /// </summary>
    public abstract class ServiceObject : WebAppObject
	{

		#region constructors

		/// <summary>
		/// Initializes a new instance of the ServiceObject class.
		/// </summary>
		/// <param name="config">IServiceConfig implementation</param>
		public ServiceObject(ServiceConfig config) : base(config)
		{
			DBHandler = new DBHandler(config);
			Rfc2898Handler = new Rfc2898Handler(config.Rfc2898Salt, config.Rfc2898Iterations);
			ServiceConfig = config;
		}

		/// <summary>
		/// Initializes a new instance of the ServiceObject class.
		/// </summary>
		/// <param name="config">IServiceConfig implementation</param>
		/// <param name="args">Command line arguments</param>
		public ServiceObject(ServiceConfig config, string[] args) : base(config, args)
		{
			DBHandler = new DBHandler(config);
			Rfc2898Handler = new Rfc2898Handler(config.Rfc2898Salt, config.Rfc2898Iterations);
			ServiceConfig = config;
		}

		#endregion

		#region members

		/// <summary>
		/// The Service managed Database interface.
		/// </summary>
		protected DBHandler DBHandler { get; }

		/// <summary>
		/// Gets the Rfc2898Handler.
		/// </summary>	
		public Rfc2898Handler Rfc2898Handler { get; }

		/// <summary>
		/// Gets the ServiceConfig.
		/// </summary>
		private ServiceConfig ServiceConfig { get; }

		#endregion

		#region hosting methods

		/// <summary>
		/// Build the application.
		/// </summary>
		/// <param name="builder">WebApplicationBuilder</param>
		protected override WebApplication Build(WebApplicationBuilder builder, bool reverseProxy = true)
		{
			if (!reverseProxy)
			{
				builder.WebHost.ConfigureKestrel((context, serverOptions) =>
				{
					foreach (int port in ServiceConfig.ServicePorts)
					{
						serverOptions.ListenAnyIP(port);
					}
				});
			}
			builder.Services.AddControllers();
			WebApplication app = builder.Build();
			return app;
		}

		#endregion

		#region service methods

		/// <summary>
		/// Aquire a MySqlConnection from the service's <see cref="DBHandler">database-interface</see>.
		/// </summary>
		/// <returns>MySqlConnection</returns>
		public MySqlConnection AquireConnection()
		{
			return DBHandler.DBPool.Aquire();
		}

		/// <summary>
		/// From an <see cref="HttpRequest">HttpRequest</see> get the body as <see cref="FileHandler">PLM</see>.
		/// </summary>
		/// <param name="request">HttpRequest</param>
		/// <returns>Extracted PLM</returns>
		public static async Task<FileHandler> GetMessageAsync(HttpRequest request)
		{
			using (var stream = new MemoryStream())
			{
				await request.Body.CopyToAsync(stream);
				return new FileHandler(stream.ToArray());
			}
		}

		/// <summary>
		/// Release a connection to the service's <see cref="DBHandler">database-interface</see>.
		/// </summary>
		/// <param name="connection">MySqlConnection</param>
		public void ReleaseConnection(MySqlConnection connection)
		{
			DBHandler.DBPool.Release(connection);
		}

		/// <summary>
		/// Return a <see cref="FileHandler">PLM</see> containing the state result in the header and the json body.
		/// </summary>
		/// <param name="state">The APIState</param>
		/// <returns>PLM Filehandler</returns>
		public static FileHandler StateResult(APIState state)
		{
			JObject responseJson = new JObject();
			responseJson.SetEnum(APIKey.State, state.ToStringValue());
			FileHandler response = FileHandler.FromJson(responseJson);
			response[APIKey.State] = state.ToStringValue();
			return response;
		}

		/// <summary>
		/// Execute an api get procedure expecting only an output parameter.
		/// </summary>
		/// <param name="controller">Executing api controller</param>
		/// <param name="procedure">Procedure</param>
		public static async Task ExecuteGetProcedure(ServiceObject service, ServiceController controller, Program procedure)
		{
			string response = service.DBHandler.ExecuteGetProcedure(procedure);
			await controller.WritePLMResponseAsync(FileHandler.FromData(FileHandler.ContentType.JSON, response));
		}

		#endregion

	}
}